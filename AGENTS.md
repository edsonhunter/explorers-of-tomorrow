# Explorers of Tomorrow — Architecture, Code Quality & Cadence Rules

This file is the **non-negotiable engineering constitution** for `Explorers of Tomorrow` (`Unity 6000.3.8f1`, URP 2D, DOTween, NUnit). Every agent and contributor MUST obey these rules on every change.

---

## 1. Clean Architecture & Assembly Boundaries

The codebase is partitioned into compile-time enforced `.asmdef` layers under `Assets/ExplorersOfTomorrow/`:

```text
Presentation  ──►  Application  ──►  Domain
Infrastructure ──► Application  ──►  Domain
CompositionRoot (Infrastructure.Bootstrap) wires Concrete Infrastructure + Application + Presentation
```

| Layer | Path & Assembly | `UnityEngine` Allowed? | Allowed References | Responsibility |
| :--- | :--- | :--- | :--- | :--- |
| **Domain** | `Scripts/Domain/` (`ExplorersOfTomorrow.Domain`) | **NO** (`noEngineReferences: true`) | None (`[]`) | Pure C# entities, value objects (`GridCoord`), `BoardGrid` ($O(1)$ lookup + BFS validation), domain invariants, `IReadOnly*` views. |
| **Application** | `Scripts/Application/` (`ExplorersOfTomorrow.Application`) | **NO** (`noEngineReferences: true`) | `Domain` only | Use-case services, narrow ports (`Application.Ports`), DTOs, `IArtifactRewardHandler` strategies, `IEditorCommand` undo/redo, localization contracts. |
| **Infrastructure** | `Scripts/Infrastructure/` (`ExplorersOfTomorrow.Infrastructure`) | Yes | `Domain`, `Application` | File JSON repositories (`Application.persistentDataPath`), `ScriptableObject` catalogs, `UnityAudioService`, `UnitySceneLoader`, `GameCompositionRoot`. |
| **Presentation** | `Scripts/Presentation/` (`ExplorersOfTomorrow.Presentation`) | Yes (+ uGUI, TMP, DOTween) | `Domain`, `Application` *(freeze & eliminate `Infrastructure` refs)* | Thin `MonoBehaviour` views, scene coordinators, pure C# `*ViewState` presenters, `IGameInput` adapters, `UiThemeSO` styling. |
| **Tests** | `Tests/EditMode/` & `Tests/PlayMode/` | Yes (NUnit + TestRunner) | Target assemblies under test | Deterministic unit, integration, asset/YAML integrity, and gameplay regression tests. |

### Dependency Guardrails
1. **Zero Engine Leak:** Never add `using UnityEngine;` or Unity types (`Vector2`, `Color`, `Sprite`, `MonoBehaviour`, `ScriptableObject`, `JsonUtility`, `PlayerPrefs`) inside `Domain` or `Application`.
2. **Stop `Presentation -> Infrastructure` Drift:** Presentation views (`*View`) must depend ONLY on `Application` interfaces/services and `Presentation` types. Only thin scene bootstrap/coordinator entry points may touch `GameCompositionRoot` until `Presentation.asmdef` drops its `Infrastructure` reference completely. Never call `GameCompositionRoot.Instance` inside view methods when dependencies can be passed via `Initialize(...)`.
3. **Ports Belong to Consumers:** Interfaces consumed by `Application` or `Presentation` belong in `Application/Ports/` (or `Presentation/` for visual-only ports), never in `Infrastructure/`.

---

## 2. SOLID, OOP & C# Craftsmanship Rules

- **Single Responsibility (SRP) & File Budgets:**
  - **One top-level public type per file**, with filename matching the type name exactly.
  - **Target <= 250 lines per class (hard ceiling: 300 lines for new classes).** Existing procedural mega-views (`FieldJournalView`, `MapListPanelView`, `CampShopView`, `SettingsModalView`, `MapEditorToolbarView`, `MapEditorCoordinator`, `GameplayCoordinator`) are frozen against growth: extract modular sub-views/presenters whenever touching them.
  - Separate **pure UI logic/formatting** (`*ViewState` plain C# classes testable in EditMode) from **Unity component wiring** (`*View : MonoBehaviour`).
- **Open/Closed (OCP):**
  - **No duplicated `switch` ladders** over `ArtifactType`, `TileType`, `UpgradeType`, or `SceneId` across multiple classes. Use `IArtifactRewardHandler` strategies, dictionary dispatchers, or data-driven `ScriptableObject` definitions.
- **Liskov Substitution (LSP):**
  - **Prefer composition over `MonoBehaviour` inheritance.** Never create base `MonoBehaviour` classes whose Unity callbacks (`Awake`, `Update`, `OnMouse*`) assume dependencies that subclasses omit (e.g., keep `GameplayTileView` and `MapEditorTileView` decoupled).
- **Interface Segregation (ISP):**
  - Expose narrow, role-specific interfaces (`IReadOnlyTile`, `IReadOnlyBoardGrid`, `IReadOnlyInventory`, `IReadOnlyJournalProgress`). Never expose mutable `List<T>` or unrestricted setters on domain state.
- **Dependency Inversion (DIP) & Determinism:**
  - Inject dependencies via constructors (in `Application`/`Infrastructure`) or explicit `Initialize(...)` methods (on `MonoBehaviour` views).
  - Never use `System.Random` or `UnityEngine.Random` directly in `Domain` or `Application`; always inject `IRandomProvider`.
- **Command-Query Separation (CQS) & Error Handling:**
  - Query methods/properties (`Get*`, `Can*`, `Is*`, `Evaluate`) must have **zero side effects** (never mutate UI transforms or state inside getters).
  - Use `Try*` return patterns or typed outcome structs/classes (`MoveOutcome`, `ExcavationOutcome`, `PurchaseUpgradeOutcome`, `MapValidationResult`) for expected gameplay validation. Reserve exceptions (`ArgumentNullException`, `ArgumentOutOfRangeException`, `InvalidOperationException` with clear messages) strictly for programming/invariant bugs.

---

## 3. Unity 6 (`6000.3.8f1`) Best Practices & "Never Again" Blacklist

### Mandatory Practices
- **Explicit Asset Wiring & Theme Consistency:** Wire `ScriptableObject`s and prefabs via `[SerializeField] private` fields. Use `UiThemeSO` and `UiStyleHelper` (9-slice borders, theme fonts, button transitions) rather than hardcoded per-view `Color` palettes.
- **DOTween Lifecycle Safety:** Every tween or `DOTween.Sequence()` on a `MonoBehaviour` or UI element **must** call `.SetLink(gameObject)` (or be killed in `OnDestroy()`). Before punch/shake tweens (`DOPunchScale`, `DOShakePosition`), kill active tweens and reset baseline transform scale/position so rapid input never corrupts transforms.
- **Event & Listener Hygiene:** Every `+=` C# event subscription and `button.onClick.AddListener(...)` on long-lived objects must have a matching `-=` / `RemoveListener(...)` in `OnDestroy()`.
- **Centralized Input & Modal Blocking:** Route gameplay and hotkey input through `IGameInput` / dedicated input adapters—do not scatter `UnityEngine.Input.GetKeyDown(...)` across UI views. Disable gameplay input whenever any modal/overlay (`RewardModalView`, `FieldJournalView`, `CampShopView`, `SettingsModalView`) is open or a scene transition is active.
- **Zero Per-Frame GC Allocations:** No LINQ (`First`, `Where`, `OrderBy`, `ToList`), string concatenation, `GetComponent`, or closures inside `Update()`, `FixedUpdate()`, or `LateUpdate()`. Use `$O(1)$` `BoardGrid` indexing (`Tile[,]`) or `Dictionary<GridCoord, T>`.
- **Localization First:** Never hardcode player-facing strings in views or coordinators. Register keys in `LocalizationKeys` with both **PT-BR** (complete diacritics) and **EN** translations via `ILocalizationService`.
- **Unity `.meta` & YAML Safety:** Every asset/script/folder under `Assets/` must keep its `.meta` GUID intact. Never move/rename/delete files under `Assets/` without moving/deleting their `.meta` counterpart, and verify serialized GUID references in `.unity`, `.prefab`, and `.asset` files.

### "Never Again" Blacklist (Banned Legacy Anti-Patterns)
- **BANNED:** `GameObject.Find`, `FindWithTag`, `FindObjectOfType` / `FindFirstObjectByType` as a service locator.
- **BANNED:** `Resources.Load` / `Resources/` folders for runtime wiring.
- **BANNED:** `PlayerPrefs` for maps, catalogs, inventory, or structured player progress (use versioned JSON files under `Application.persistentDataPath` via repository ports).
- **BANNED:** Legacy IMGUI (`OnGUI()`) in runtime scenes.
- **BANNED:** Float `Vector2` for integer grid coordinates in `Domain`/`Application` (always use `GridCoord` in pure C# and `GridCoordConverter` at the Unity world boundary).
- **BANNED:** `.OrderBy(_ => Random.Range(...))` (use Fisher–Yates shuffle with `IRandomProvider`).
- **BANNED:** Parenting `Camera.main` directly to scaled/animated gameplay transforms (use `CameraFollowRig`).

---

## 4. Mandatory 4-Agent Pipeline & Step-by-Step Cadence

All non-trivial feature work, bug fixes, and refactorings MUST execute **one atomic step at a time** using the `eot-step-pipeline` skill and the four specialized agents in `.agents/plugins/eot-engineering-pipeline/`:

1. **Architect (`eot-architect`):** Reviews project architecture & rules, decomposes the request into atomic steps, and produces the **Single-Step Blueprint** for the current step only.
2. **Senior C# & Unity Developer (`eot-unity-developer`):** Implements strictly the approved single step following SOLID, OOP, Unity 6 best practices, and unit test coverage.
3. **Code Reviewer (`eot-code-reviewer`):** Audits the diff against `AGENTS.md`, `.asmdef` layer rules, SOLID principles, Unity lifecycle safety, and product design. Blocks progression on any `BLOCKER` or `MAJOR` issue until fixed.
4. **Quality Assurance (`eot-qa-engineer`):** Runs `verify-architecture.ps1` and `run-unity-qa.ps1`, verifies domain invariants, object structure, asset GUID wiring, gameplay flows, and regression safety. Blocks progression on any test/validation failure.

### Strict Step Cadence & Owner Report Contract
**Never batch multiple roadmap steps into one turn without explicit Owner request.** After completing ONE step through all four pipeline gates, **STOP** and present this exact 6-part report to the Owner:

1. **What Changed:** Bullet list of created/modified/deleted files (with clickable links) and concise summary of changes.
2. **Why:** Architectural reasoning, SOLID principles applied, and how project rules were respected.
3. **Issues Found & Resolved:** Any legacy bugs, architectural violations, review findings, or QA edge cases caught and fixed during this step (or remaining known risks).
4. **Considerations for Owner:** Design/product trade-offs, Unity Editor/Inspector actions (if any), or decisions requiring Owner input.
5. **Suggested Commit Message:** Ready-to-use Conventional Commit (`feat(...)`, `fix(...)`, `refactor(...)`, `test(...)`, `chore(...)`).
6. **Next Step:** Clear description of the single next planned step, awaiting Owner confirmation before proceeding.

