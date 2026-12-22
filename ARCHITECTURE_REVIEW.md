# Explorers of Tomorrow — Architecture Review, Bug Audit & Casual Launch Roadmap

> **Review Scope:** Read-only audit of the full Unity project (`Unity 6000.3.8f1`, URP `17.3.0`, DOTween, 37 custom C# scripts, 6 scenes, and project/prefab/data assets). All file paths, symbol names, and line references below were verified directly against the current repository.

---

## 1. Executive Summary & Project Snapshot

| Metric | Current State |
| :--- | :--- |
| **Unity Version** | `6000.3.8f1` (`ProjectSettings/ProjectVersion.txt`) |
| **Render Pipeline & Animation** | Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.3.0`), DOTween (`Assets/Plugins/Demigiant/DOTween`) |
| **Input System** | Legacy Input Manager (`activeInputHandler: 0` in `ProjectSettings/ProjectSettings.asset`) |
| **Custom C# Scripts** | 37 scripts across `Domain/`, `Model/`, `Service/`, `Controller/`, `Manager/`, `Utils/`, and `Assets/BackButton.cs` |
| **Scenes in Build Settings** | 5 (`Loader.unity`, `Home.unity`, `MapSelection.unity`, `GamePlay.unity`, `CreateMap.unity`) + 1 unused (`TileTest.unity`) |
| **Automated Tests** | 0 (`com.unity.test-framework` `1.6.0` installed, no `.asmdef` or test assemblies) |
| **Audio Assets** | 0 (no `AudioSource`, mixer, BGM, or SFX) |

### Strengths to Preserve
- **Good Domain Separation Instinct:** Pure C# entities and interfaces (`Artifact`, `Inventory`, `Player`, `Tile` + `IArtifact`, `IBaseTile`, `IInventory`, `IPlayer`, `ITile`) are separated from `MonoBehaviour` controllers.
- **Responsive Visual Polish Foundation:** Clean art direction, Y-based sorting (`TileZOrder`), and DOTween-driven UI/character animations (`Home`, `MapSelection`, `RewardModalController`, `PlayerController`, `TileController`).
- **Working Prototype Loop:** The core game-jam pipeline—paint tiles in `CreateMap`, serialize to JSON, load in `GamePlay`, walk around, and dig buried items—already executes end-to-end under the happy path.

### Core Architectural Gaps
1. **Core Game Pillar Missing:** The **Journal / Encyclopedia** does not exist in code or scenes, and `IInventory.ArtifactsCollected` is never initialized (`null`) or populated when digging fossils.
2. **Persistence Masquerading as File Storage:** Maps and artifact definitions are saved to `PlayerPrefs` via `JsonUtility` under hardcoded keys (`"map"`, `"artifacts"`), with `ArtifactService` overwriting `"artifacts"` on every launch and `_mapName` ignored.
3. **Tight Coupling & Scene Fragility:** `BoardController` relies on `GameObject.FindWithTag(...)`, direct static `SerializationUtil` calls, and `DontDestroyOnLoad` setup from `Loader.unity`—making scenes impossible to boot standalone and hard to test.
4. **God-Class Controllers & Switch Proliferation:** `BoardController` and `MapCreator` mix data loading, grid construction, input handling, UI orchestration, and scene navigation, while `switch (artifact.Type)` and `switch (Tile.Type)` are duplicated across multiple layers.
5. **Critical Gameplay & Boundary Bugs:** Off-by-one movement bounds lock out column `0` and row `0`; `> 5` prize tiles crash map loading; digging never clears `CanDig`; and `CreateMap` vs. `GamePlay` use mismatched world-coordinate origins.

---

## 2. SOLID Principles Review

| Principle | Current Health | Primary Offenders | Target Remedy |
| :--- | :--- | :--- | :--- |
| **S — Single Responsibility** | Low | `BoardController`, `MapCreator`, `RewardModalController`, `ArtifactService`, `JoystickController`, `ArtifactsController` | Split into focused domain models, repositories, input adapters, UI presenters, and flow coordinators |
| **O — Open/Closed** | Low | Duplicated `switch (artifact.Type)` & `switch (Tile.Type)`, hardcoded `ArtifactService`, static `SerializationUtil` | Data-driven `ScriptableObject` catalogs, `IArtifactRewardHandler` strategies, `IMapRepository` |
| **L — Liskov Substitution** | Low | `TileController : BaseTileController`, `ITile : IBaseTile` | Replace inheritance with composition (`MapEditorTileView` & `GameplayTileView` sharing `TileVisual`) |
| **I — Interface Segregation** | Medium-Low | `ITile`, `IPlayer`, `IArtifact`, `IInventory` | Split read-only query views from command/mutation contracts and separate catalog data from runtime state |
| **D — Dependency Inversion** | Low | `GameManager.Awake()`, `FindWithTag`, static `SerializationUtil`, `Domain` importing `UnityEngine`, `SceneManager.LoadScene` | Pure C# `Domain` (`GridCoord`), interface ports in `Application`, `CompositionRoot` wiring |

### 2.1 Single Responsibility Principle (SRP)
- **`BoardController`** (`Assets/Explores of Tomorrow/Scripts/Controller/Board/BoardController.cs`, L15–213): Simultaneously resolves scene singletons (`Awake`), loads map JSON, instantiates tile GameObjects, places random artifacts, spawns the player, polls/handles joystick input, enforces grid bounds, dispatches dig interactions, and opens reward modals or updates gem HUD.
  - *Refactor:* Split into `BoardLoader` / `MapSpawner`, `GridMovementController`, `ExcavationUseCase`, and `GameplayHudPresenter`.
- **`MapCreator`** (`Assets/Explores of Tomorrow/Scripts/Service/MapCreation/MapCreator.cs`, L13–140): Owns grid creation, JSON save/load, legacy IMGUI toolbar rendering (`OnGUI`), and Escape-key scene exit (`Update`).
  - *Refactor:* Separate `MapEditorSession` (grid mutations + Undo/Redo command stack), `IMapRepository` (persistence), and a uGUI/UI Toolkit `MapEditorView`.
- **`RewardModalController`** (`Assets/Explores of Tomorrow/Scripts/Controller/Board/RewardModalController.cs`, L10–91): Handles both artifact discovery presentation (`ShowModal`), missing-map error alerts (`ShowWarning`), DOTween animations, and scene loading (`SceneManager.LoadScene("CreateMap")` at L73).
  - *Refactor:* Keep `RewardModalView` purely visual with a callback/event; extract a reusable `DialogModalView` and delegate scene transitions to an `ISceneLoader` / flow controller.
- **`ArtifactService`** (`Assets/Explores of Tomorrow/Scripts/Service/Artifact/ArtifactService.cs`, L11–64): Hardcodes catalog content (`InitializeArtifacts`), writes to `PlayerPrefs`, reads back from `PlayerPrefs`, and maps DTOs to domain entities.
  - *Refactor:* Move static catalog data into `ScriptableObject` definitions (`ArtifactCatalogSO`) and separate read/write persistence into `IJournalRepository`.
- **`JoystickController`** (`Assets/Explores of Tomorrow/Scripts/Controller/Player/JoystickController.cs`, L53–68): `Direction()` violates Command-Query Separation (CQS) by mutating `InnerCircle.transform.localPosition` (visual UI state) inside a getter method that computes and returns the input vector.
  - *Refactor:* Update knob visuals in `Update()`/`OnDrag()` and keep `GetDirection()` side-effect free.
- **`ArtifactsController.cs`** (`Assets/Explores of Tomorrow/Scripts/Controller/Board/ArtifactsController.cs`, L8–58): Defines two unrelated types (`ArtifactsController` and `ArtifactController`) in one file and mixes sprite asset lookup with random artifact selection and list depletion.
  - *Refactor:* Separate `ArtifactVisualCatalogSO` (presentation) from `ArtifactPlacementService` (level population logic).

### 2.2 Open/Closed Principle (OCP)
- **Duplicated `switch (artifact.Type)` Statements:** Adding or activating `ArtifactType.Pottery` (already declared in `IArtifact.cs` L19) requires editing three separate classes and currently throws `ArgumentOutOfRangeException`:
  1. `ArtifactsController.PlaceArtifact()` (`ArtifactsController.cs`, L31–41)
  2. `TileController.Interact()` (`TileController.cs`, L76–87)
  3. `BoardController.Interact()` (`BoardController.cs`, L196–207)
- **Duplicated `switch (Tile.Type)` Statements:** Tile rules and visuals are hard-switched in both `Tile.SetType()` (`Tile.cs`, L43–62) and `BaseTileController.RefreshTile()` (`BaseTileController.cs`, L41–58).
- **Hardcoded Catalog & Static Storage:** `ArtifactService.InitializeArtifacts()` (L21–52) hardcodes all artifacts in C#, and `SerializationUtil` (`SerializationUtil.cs`, L5–16) hardcodes `PlayerPrefs` + `JsonUtility`.
- **Refactor:**
  - Define `ArtifactDefinitionSO` (metadata, icon, world prefab/sprite, category, reward strategy) and `TileDefinitionSO` (walkability, dig layers, editor tint, gameplay sprite).
  - Use a Strategy pattern (`IArtifactRewardHandler` / `Dictionary<ArtifactType, IArtifactRewardHandler>`) so new artifact types (e.g., `Pottery`, `Relic`, `FossilSetPiece`) plug in without modifying existing controllers.

### 2.3 Liskov Substitution Principle (LSP)
- **`TileController : BaseTileController`** (`TileController.cs` L12–30 vs. `BaseTileController.cs` L25–87):
  - `BaseTileController` requires `MapCreator` in `Init(int i, int j, TileType t, MapCreator mapCreator, bool editMode = true)` and dereferences `MapCreator.palletSelection` in `OnMouseEnter()` (L76) and `OnMouseDown()` (L85).
  - `TileController` defines a different `Init(int i, int j, TileType t, bool editMode = true)` without `MapCreator`, leaving `MapCreator == null`. Any call to `OnMouseDown`/`OnMouseEnter` if `EditMode` were true throws `NullReferenceException`, and `TileController` breaks the `BaseTileController` initialization contract.
  - Furthermore, `PrefabManager.BaseTile` (`PrefabManager.cs`, L11–12) is typed as `BaseTileController`, forcing `BoardController.cs` (L102–103) to instantiate `BaseTileController` and downcast via `.GetComponent<TileController>()`.
- **`ITile : IBaseTile`** (`ITile.cs`, L6–9): Redeclares `TileType Type { get; }` and `Vector2 GridPosition { get; }`, hiding the identical members inherited from `IBaseTile` and triggering compiler warning `CS0108`.
- **Refactor:** Favor **composition over inheritance**. Create separate `MapEditorTileView` and `GameplayTileView` MonoBehaviours that each compose a shared `TileSpriteView` / `GridTilePresenter` without inheriting incompatible editor mouse handlers.

### 2.4 Interface Segregation Principle (ISP)
- **`ITile`** (`Assets/Explores of Tomorrow/Scripts/Domain/Interfaces/ITile.cs`, L6–20): Combines read-only state (`Type`, `GridPosition`, `Impassible`, `CanDig`, `HasArtifact`), graph wiring (`Neighbors`, `AddNeighbor`), editor mutation (`SetType`), level generation (`AddArtifact`), and gameplay digging (`Dig`).
- **`IPlayer`** (`Assets/Explores of Tomorrow/Scripts/Domain/Interfaces/IPlayer.cs`, L5–16): Exposes movement-lock state (`IsMovingOrInteracting`, `FinishJob`), position teleporting (`SetPosition`), movement (`Move`), gem awarding (`AddGems`), and mutable `Inventory` to every consumer.
- **`IArtifact`** (`Assets/Explores of Tomorrow/Scripts/Domain/Interfaces/IArtifact.cs`, L3–12): Mixes immutable encyclopedia metadata (`Id`, `Type`, `Name`, `Description`) with per-map placement state (`Placed`, `PlaceArtifact()`).
- **`IInventory`** (`Assets/Explores of Tomorrow/Scripts/Domain/Interfaces/IInventory.cs`, L5–15): Exposes mutable `IList<IArtifact> ArtifactsCollected`, allowing external code to bypass domain validation or mutate lists directly.
- **Refactor:** Segregate into small, role-specific contracts: `IReadOnlyTile`, `IMapGrid`, `IArtifactDefinition` (catalog) vs. `BuriedArtifactInstance` (level state), `IReadOnlyInventory` + `IJournalService`, and separate movement/digging commands.

### 2.5 Dependency Inversion Principle (DIP)
- **Concrete Instantiation & Service Locator:**
  - `GameManager.Awake()` (`GameManager.cs`, L19–23) directly constructs `new ArtifactService()` and `new PlayerService()`.
  - `BoardController.Awake()` (`BoardController.cs`, L54–55) locates dependencies via `GameObject.FindWithTag("GameManager")` and `GameObject.FindWithTag("PrefabManager")`.
- **Static Concrete Persistence:** `BoardController`, `MapCreator`, and `ArtifactService` call static `SerializationUtil.Save/Load` directly, preventing mocking, schema migration, or switching from `PlayerPrefs` to JSON files.
- **Domain Coupled to Unity Engine:** `IBaseTile`, `ITile`, `IPlayer`, `Tile`, `Player`, and `Inventory` import `UnityEngine` (`Vector2`; `Inventory.cs` L4 even has `using UnityEngine.XR;`). Pure domain logic cannot be compiled or tested independently of Unity.
- **Hardcoded Scene & Camera Side Effects:** `GameManager`, `Home`, `MapSelection`, `MapCreator`, `RewardModalController`, and `BackButton` call `SceneManager.LoadScene(...)` directly; `PlayerController.Init()` (L63–64) directly reparents `Camera.main`.
- **Refactor:**
  - Strip `UnityEngine` from `Domain/` by introducing a pure C# `readonly struct GridCoord(int X, int Y)`.
  - Define `IMapRepository`, `IArtifactCatalog`, `IPlayerProgressRepository`, `ISceneLoader`, `IGameInput`, and `IAudioService` in `Application/`.
  - Wire concrete implementations in a `CompositionRoot` (plain C# + `MonoBehaviour` installer, or lightweight DI such as VContainer).

---

## 3. OOP, C# Code Standards & Unity Best Practices Audit

### 3.1 Encapsulation & Domain Integrity
- **Public Mutable Fields:**
  - `MapCreator.palletSelection` (`MapCreator.cs`, L34)
  - `ButtonController.Pressed` (`ButtonController.cs`, L8)
  - `CameraController.Speed` (`CameraController.cs`, L8)
  - `BaseTileController.GridPosition` (`BaseTileController.cs`, L23) and `PlayerController.GridPosition` (`PlayerController.cs`, L54)
- **Public Setters on Critical State:** `BaseTileController.Tile` (`BaseTileController.cs`, L19), `TileController.ArtifactController` (`TileController.cs`, L22), `PlayerController.Player` (`PlayerController.cs`, L51), and `ArtifactController` properties (`ArtifactsController.cs`, L50–51) allow any caller to overwrite domain state.
- **Exceptions for Expected Flow Control:** `Artifact.PlaceArtifact()`, `Inventory.AddBones()`, `Inventory.AddGems()`, `Inventory.SpentGems()`, and `Tile.AddArtifact()` throw `new InvalidOperationException()` with no message. Use `TrySpendGems(int amount)` returning `bool` for expected gameplay validation, and `ArgumentOutOfRangeException` / descriptive messages for true invariant violations.

### 3.2 Coordinate Representation & Algorithmic Complexity
- **Float `Vector2` for Integer Grid Coordinates:** `Tile.GridPosition` and `Player.GridPosition` use float `Vector2`, forcing `Mathf.Round` + `(int)` casts in `TileController.GenerateNeighbors()` (`TileController.cs`, L39, 47, 55, 63) and fragile float equality (`x == currentPlayerPos.x`) in `BoardController.cs` (L144, 154, 164, 174, 188). Use `GridCoord` (pure C# `int X, int Y`) in `Domain/` and `Vector2Int` at the Unity boundary.
- **$O(N^2)$ and $O(N)$ Linear Scans:** `List<TileController>.First(...)` and `List<BaseTileController>.First(...)` are called inside nested `for` loops in `BoardController.LoadMap()` (L104), `TileController.GenerateNeighbors()` (L39, 47, 55, 63), `MapCreator.LoadMapFromXML()` (L83), and `MapSaveLoad.CreateMapContainer()` (`MapJsonContainer.cs`, L36). Replacing `List<Tile>` with a 2D array `Tile[,]` or `Dictionary<GridCoord, Tile>` reduces map lookup, neighbor resolution, and movement checks from $O(N^2)$ / $O(N)$ to **$O(1)$**.

### 3.3 Naming, Namespaces & File Organization
- **Project-Wide Typo (`Explores` vs. `Explorers`):** Folder `Assets/Explores of Tomorrow/`, `ProjectSettings.asset` (`productName: Explores of Tomorrow`), and namespaces (`Explores_of_Tomorrow.*`) all spell "Explorers" as "Explores". Standardize to `ExplorersOfTomorrow.*`.
- **Inconsistent & Broken Namespaces:**
  - `.Scripts.` appears in only 4 files (`GameManager.cs`, `ArtifactModel.cs`, `GemsBalanceController.cs`, `RewardModalController.cs`).
  - `PlayerService.cs` is declared in `Explores_of_Tomorrow.Service.Artifact` (copy-paste mistake).
  - `BaseTileController.cs` is in `Explores_of_Tomorrow.Controller.MapCreation` while residing in `Scripts/Controller/Board/`.
  - `CanvasMatch.cs` carries a leftover external studio namespace (`Fanatee.Noodles.View.CanvasHelper`).
  - `BackButton.cs` (sitting directly in `Assets/` root), `SimpleChangeScene.cs`, `ArtifactsController.cs`, and `ArtifactController` have no namespace at all.
- **Multiple Public Types per File:** `ArtifactsController.cs` (2 classes), `ArtifactModel.cs` (3 types), `MapJsonContainer.cs` (3 types), `PlayerController.cs` (2 classes). Split into one top-level type per file matching the filename.
- **Redundant Pass-Through Properties & Inconsistent Naming:**
  - Many controllers declare `[SerializeField] private Foo _foo; private Foo Foo => _foo;` which adds boilerplate without encapsulation benefits; expose clean `[field: SerializeField]` or read-only properties only where needed.
  - Misleading names: `MapCreator.LoadMapFromXML()` and `SaveMapToXML()` actually serialize JSON into `PlayerPrefs`; `Inventory.SpentGems()` should be `TrySpendGems()`; `ITile.Impassible` should be `IsPassable` (or `IsImpassable`); `MapCreator.palletSelection` should be `_paletteSelection`.
  - Mixed Portuguese/English copy with typos (`Cranio`, `potencia`, `sustentas`, `equilibrio`, `Voce`, `criacao`).

### 3.4 Unity Engineering Best Practices
- **Add Assembly Definitions (`.asmdef`):** Separate `ExplorersOfTomorrow.Domain` (no UnityEngine reference), `ExplorersOfTomorrow.Application`, `ExplorersOfTomorrow.Infrastructure`, `ExplorersOfTomorrow.Presentation`, and `ExplorersOfTomorrow.Tests.EditMode` / `PlayMode` to enforce dependency direction at compile time and enable fast EditMode unit tests.
- **DOTween Lifecycle Safety:** `Home`, `MapSelection`, `PlayerController`, `TileController`, and `RewardModalController` create `DOTween.Sequence()` / `.DOFade()` without `.SetLink(gameObject)` or storing/killing tweens in `OnDestroy()`, risking callbacks firing on destroyed objects during scene transitions.
- **Upgrade Input & UI:** Replace Legacy `Input.GetMouseButton` / `Input.GetAxis` (`activeInputHandler: 0`) with the Unity Input System (`com.unity.inputsystem`) and replace `MapCreator.OnGUI()` with uGUI / UI Toolkit.
- **File-Based Versioned Persistence:** Replace `PlayerPrefs` JSON blobs with versioned JSON files under `Application.persistentDataPath` (with WebGL `Application.persistentDataPath` flush consideration) and bundled read-only campaign maps via `Resources` / `Addressables` / `StreamingAssets`.
- **Clean Up Dead Assets, Scripts & Dependencies:**
  - Unused legacy XML files: `Assets/StreamingAssets/artifacts.xml`, `map.xml`, `map0.xml`, and root `artifacts` file.
  - Dead scripts/scenes/prefabs: `CoroutineRunner.cs` (plus stale `_coroutineRunner` reference in `GameManager.prefab`), `SimpleChangeScene.cs`, `TileTest.unity`, unused `Player.prefab` instance inside `CreateMap.unity`, unused `Gema.prefab`, `TestePersona.prefab`.
  - Broken persistent `m_OnClick` target `{fileID: 0}` (`set_Id`) on `Button` in `Home.unity` (L466–470).
  - Outdated preview git package `"com.unity.2d.tilemap.extras": "https://github.com/Unity-Technologies/2d-extras.git#1.5.0-preview"` in `Packages/manifest.json` on Unity 6 (remove if unused or update to the verified Unity 6 registry package `com.unity.2d.tilemap.extras`).

---

## 4. Target Architecture & Refactoring Blueprint

### 4.1 Layered Clean Architecture Diagram

```mermaid
flowchart TD
    Root["CompositionRoot (Boot / Scene Installer)"]

    subgraph Presentation["Presentation (MonoBehaviours / uGUI)"]
        HomeUI["Home & MapSelection Views"]
        GameplayUI["HUD, RewardModal & Journal Views"]
        BoardView["BoardView & GameplayTileView"]
        PlayerView["PlayerView & CameraRig"]
        EditorView["MapEditorView & MapEditorTileView"]
        InputAdapter["UnityInputAdapter (Input System / Tap / Joystick)"]
    end

    subgraph Application["Application (Use Cases & Ports)"]
        GameFlow["IGameFlowService / ISceneLoader"]
        Excavation["ExcavationService & MovementService"]
        JournalSvc["IJournalService"]
        CatalogPort["IArtifactCatalog"]
        MapRepoPort["IMapRepository"]
        ProgressPort["IPlayerProgressRepository"]
        RewardStrat["IArtifactRewardHandler"]
        EditorCmd["MapEditorSession + ICommand (Undo/Redo)"]
        AudioPort["IAudioService"]
    end

    subgraph Domain["Domain (Pure C# - Zero UnityEngine)"]
        GridCoord["GridCoord (int X, int Y)"]
        BoardGrid["BoardGrid (O(1) Tile Lookup + BFS Validator)"]
        TileEntity["Tile (TerrainType, DigDepth, BuriedArtifact)"]
        PlayerEntity["PlayerProfile (Gems, Tools, DiscoveredIds)"]
        ArtifactDef["ArtifactDefinition (Immutable Metadata)"]
    end

    subgraph Infrastructure["Infrastructure (Unity Implementations)"]
        JsonMaps["JsonFileMapRepository (persistentDataPath + Bundled)"]
        JsonProgress["JsonPlayerProgressRepository"]
        SOCatalog["ScriptableObjectArtifactCatalog"]
        AudioMgr["UnityAudioService"]
        SceneMgr["UnitySceneLoader"]
    end

    Root --> Presentation
    Root --> Application
    Root --> Infrastructure

    Presentation --> Application
    Application --> Domain
    Infrastructure -. implements .-> Application
```

### 4.2 Recommended Refactoring Sequence (8 Low-Risk Steps)
1. **Stabilize & Isolate (Emergency Pass):** Fix `CRIT-01` through `CRIT-08` (bounds `>= 0`, guard empty maps/artifacts, decouple `TileController` from `BaseTileController` `OnMouse*` events, align coordinates).
2. **Standardize Namespaces, Folders & `.asmdef`:** Rename `Explores` -> `ExplorersOfTomorrow`, split multi-class files, move `BackButton.cs` out of `Assets/`, remove `UnityEngine` from `Domain/`, and add `.asmdef` boundaries.
3. **Pure C# `GridCoord` & `BoardGrid`:** Replace `Vector2` + `List.First(...)` linear scans with `GridCoord(int x, int y)` and `BoardGrid` ($O(1)$ indexing + BFS reachability validator).
4. **Extract `IMapRepository` & Versioned JSON Schema:** Replace `SerializationUtil` (`PlayerPrefs`) with `JsonFileMapRepository` supporting named custom maps, schema `version`, and bundled starter maps.
5. **Data-Driven `ScriptableObject` Catalog & Strategy Rewards:** Replace hardcoded `ArtifactService` + triple `switch (artifact.Type)` with `ArtifactCatalogSO` and `IArtifactRewardHandler` implementations.
6. **Implement `IJournalService` & `IPlayerProgressRepository`:** Track discovered artifact IDs, gem balance, and completed maps persistently across sessions.
7. **Decompose `BoardController` & Overhaul `MapCreator`:** Split `BoardController` into `BoardView`, `PlayerMovementPresenter`, and `ExcavationService`; rebuild `MapCreator` with uGUI, `ICommand` undo/redo, explicit/random artifact placement, and play-test handoff.
8. **Wire `CompositionRoot` & Add EditMode/PlayMode Tests:** Eliminate `GameManager` / `FindWithTag` / static singletons so `GamePlay` and `CreateMap` boot standalone in the Editor, and cover `BoardGrid`, `ExcavationService`, `JournalService`, and `MapRepository` with NUnit tests.

---

## 5. Bugs to Fix (Categorized by Severity)

### 5.1 Critical Bugs (Blocks Core Gameplay, Causes Crashes, or Loses Data)

| ID | Issue & Location | Root Cause & Impact | Recommended Fix |
| :--- | :--- | :--- | :--- |
| **CRIT-01** | **Journal Missing & `Inventory.ArtifactsCollected` Always `null`**<br>[Inventory.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Domain/Inventory.cs#L10), [BoardController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/BoardController.cs#L194-L208) | `Inventory.ArtifactsCollected` is a get-only auto-property never initialized in a constructor (`null` at runtime). `BoardController.Interact()` shows `RewardModalController` for bones, but **never adds the dug artifact** to `Inventory` or any Journal service. Collected fossils are immediately forgotten. | Initialize `ArtifactsCollected` (or replace with `HashSet<string>` of discovered IDs inside `IJournalService`), record discoveries on dig, persist them, and build the Journal UI. |
| **CRIT-02** | **Crash (`InvalidOperationException`) with >5 `Prize` Tiles or 0 `Dig`/`Prize` Tiles**<br>[BoardController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/BoardController.cs#L108-L121), [ArtifactsController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/ArtifactsController.cs#L25-L29), [ArtifactService.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/Artifact/ArtifactService.cs#L23-L51) | `ArtifactService` initializes only **5** artifacts total, and `ArtifactsController.PlaceArtifact()` removes each placed artifact from `Artifacts` and calls `.First()` with no count check. Any map with 6+ `Prize` tiles crashes `LoadMap()`. Conversely, a map with 0 `Dig`/`Prize` tiles crashes `randomTile.First()` at L121 when spawning the player. | Refill/sample from catalog when unique prizes run out (or enforce/show remaining counts in the editor), validate spawn tiles with fallback to `Normal` tiles, and validate maps before saving/playing. |
| **CRIT-03** | **Scene Boot Crash (`NullReferenceException`) & Duplicate `GameManager`**<br>[BoardController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/BoardController.cs#L54-L55), [GameManager.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Manager/GameManager.cs#L17-L31) | Opening `GamePlay.unity` directly in the Unity Editor crashes in `BoardController.Awake()` because `GameManager` and `PrefabManager` only exist in `Loader.unity` (`DontDestroyOnLoad`). Meanwhile, `GameManager` lacks a duplicate-instance guard, so returning to `Loader.unity` spawns a second `GameManager` and overwrites services. | Replace `FindWithTag` + `Loader`-only `GameManager` with a `CompositionRoot` / `[RuntimeInitializeOnLoadMethod]` bootstrapper (or scene-safe singleton check) so every scene boots cleanly on its own. |
| **CRIT-04** | **Off-by-One Movement Boundary Locks Out Column `0` & Row `0`**<br>[BoardController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/BoardController.cs#L151-L161) | Left movement checks `currentPlayerPos.x - 1 > 0` (L151) and Up movement checks `currentPlayerPos.y - 1 > 0` (L161) instead of `>= 0`. The player can **never move into `x == 0` or `y == 0`**, making any fossil buried along the top or left edge unreachable (if spawned at `x == 0` or `y == 0`, they can step out and never return). | Change both checks to `>= 0` (better yet, delegate bounds + passability checks to `BoardGrid.TryGetTile(GridCoord)`). |
| **CRIT-05** | **Map Editor Crash (`NullReferenceException`) on Load & Empty/Unsorted Map Bounds**<br>[MapCreator.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/MapCreation/MapCreator.cs#L71-L86), [MapJsonContainer.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/MapCreation/MapJsonContainer.cs#L32-L36) | Clicking `Load` in `CreateMap` before any map is saved makes `SerializationUtil.Load<MapJsonContainer>("map")` return `null`, throwing `NullReferenceException` at L73 (`container.sizeX`). Additionally, `MapSaveLoad.CreateMapContainer` assumes `map` is non-empty and sorted so `map.Last()` holds `(maxX, maxY)`. | Check `if (container == null)` in `MapCreator.LoadMapFromXML()` (show user feedback), and compute `sizeX`/`sizeY` explicitly from grid dimensions instead of `map.Last()`. |
| **CRIT-06** | **World-Coordinate Misalignment Between `CreateMap` and `GamePlay` + Hardcoded `Mundo_0`**<br>[MapCreator.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/MapCreation/MapCreator.cs#L55-L81), [BoardController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/BoardController.cs#L102), [CreateMap.unity](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scenes/CreateMap.unity#L404-L410), [GamePlay.unity](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scenes/GamePlay.unity#L529-L535) | `CreateMap` spawns tiles centered around `(0,0)` (`i - Floor(w/2), -j + Floor(h/2)`) while `GamePlay` spawns tiles at `(i, -j)` (`(0,0)` top-left). Both scenes also hardcode a static `Mundo_0.prefab` background at different hardcoded offsets (`(-3.5, 3.5)` vs. `(4.5, -4.5)`), so custom grid sizes (e.g., `16x16` default in `CreateMap.unity`) misalign with the static world props and boundary art. | Unify grid-to-world coordinate conversion in a shared `GridCoordConverter`, and generate/center terrain & boundary visuals dynamically based on `mapSize` (or author maps within supported biome bounds). |
| **CRIT-07** | **Broken Dig State: Infinite Empty-Tile Dig, Corrupted Player Scale & Unblocked Modal Input**<br>[Tile.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Domain/Tile.cs#L76-L84), [PlayerController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Player/PlayerController.cs#L85-L102), [RewardModalController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/RewardModalController.cs#L51-L76) | 1. `Tile.Dig()` only sets `HasArtifact = false`—it never sets `CanDig = false` or clears `Artifact = null`, and `Tile.Prefabs` only changes the sprite on a hit.<br>2. In `PlayerController.Interact()`, when `!tile.Tile.HasArtifact`, it returns `false` **without calling `Player.Dig()`**, so `IsMovingOrInteracting` stays `false`. Spamming the Dig button triggers overlapping `DOPunchScale` tweens, permanently inflating the player's scale (`1.2f` -> `1.44f` -> ...).<br>3. While `RewardModalController` is open, `BoardController` still accepts joystick movement and dig input. | Set `CanDig = false` (or decrement `RemainingLayers`) inside `Tile.Dig()`, lock input during every dig animation, kill/reset scale before `DOPunchScale`, and pause/disable gameplay input while modals are open. |
| **CRIT-08** | **Broken Persistence Architecture (`PlayerPrefs` Overwrites, Hardcoded `"map"`, Unsaved Progress)**<br>[ArtifactService.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/Artifact/ArtifactService.cs#L15-L52), [SerializationUtil.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Utils/SerializationUtil.cs#L7-L15), [MapCreator.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/MapCreation/MapCreator.cs#L27-L91) | `ArtifactService.StartService()` unconditionally overwrites `PlayerPrefs["artifacts"]` on every startup. `MapCreator` has `_mapName` serialized (`"map0"` in `CreateMap.unity`), yet both `MapCreator` and `BoardController` hardcode `"map"`. `SerializationUtil.Save()` never calls `PlayerPrefs.Save()`, and player gems/discovered fossils are never saved at all. | Move maps to named `.json` files in `Application.persistentDataPath/Maps/`, move catalog to `ScriptableObject`s, and add `JsonPlayerProgressRepository` saving gems, journal unlocks, and map completion. |

---

### 5.2 Major Bugs (Broken UX, Logic Errors, or Crashes Under Valid Play)

| ID | Issue & Location | Root Cause & Impact | Recommended Fix |
| :--- | :--- | :--- | :--- |
| **MAJ-01** | **`Tile.SetType()` Fails to Clear `CanDig` & `TileType.None` Is Walkable**<br>[Tile.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Domain/Tile.cs#L40-L63) | `SetType()` sets `CanDig = true` for `Dig`/`Prize` but never resets `CanDig = false` when changing back to `Normal`, `Wall`, or `None`. Also `default:` sets `Impassible = false`, making `TileType.None` walkable. | Reset all derived flags (`Impassible`, `CanDig`) explicitly in every `switch` branch and make `TileType.None` impassable. |
| **MAJ-02** | **Duplicate Artifact `Id = 0`, Unsafe Sprite Indexing & Unhandled `ArtifactType.Pottery`**<br>[ArtifactService.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/Artifact/ArtifactService.cs#L26-L50), [ArtifactsController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/ArtifactsController.cs#L31-L41), [BoardController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/BoardController.cs#L196-L207), [TileController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/TileController.cs#L76-L87) | Both `Femur` and `Gema` have `Id = 0`. `ArtifactsController` indexes `BoneSprites[artifact.Id]` directly without bounds checking, and all three `switch (artifact.Type)` blocks throw `ArgumentOutOfRangeException` on `ArtifactType.Pottery`, `None`, or `Unknown`. | Assign unique string/GUID IDs, reference sprites directly on `ArtifactDefinitionSO`, and replace switches with polymorphic `IArtifactRewardHandler`s. |
| **MAJ-03** | **Relic Dig Animation Shrinks Hidden `Bone` & Bone Dig Shows Generic Placeholder Only**<br>[TileController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/TileController.cs#L73-L91), [Tile.prefab](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Prefabs/Tile.prefab#L132) | When digging a `Relic`, `TileController.Interact()` skips scaling `Bone` up, fires `action` (so gems are collected with zero visual feedback), and still animates `Bone.transform.DOScale(0, 0.5f)`. For `Bone`, `Osso.prefab` stays `SetActive(true)` at scale `0` and never shows the actual discovered fossil sprite (`ArtifactController.ArtifactSprite`). | Assign `ArtifactController.ArtifactSprite` to a generic reward pop-out renderer, scale it up, show VFX/popup for gems, and call `SetActive(false)` on completion. |
| **MAJ-04** | **Virtual Joystick Coordinate Mismatch, Frozen Knob & Single-Mouse Touch Bug**<br>[JoystickController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Player/JoystickController.cs#L27-L68) | `PointA` is stored in local UI coordinates (`OuterCircle.localPosition`) while `PointB` uses raw screen pixels (`Input.mousePosition.x - 100`, L39) with `Camera.main.transform.position.z`—which breaks at any non-default resolution or Canvas Scaler factor. Also `BoardController.MovePlayer()` exits early on `IsMovingOrInteracting` (L131) before calling `JoystickController.Direction()`, freezing the visual knob while the player moves. | Implement `IPointerDownHandler`, `IDragHandler`, `IPointerUpHandler` using `RectTransformUtility.ScreenPointToLocalPointInRectangle`, and decouple knob visuals from movement polling. |
| **MAJ-05** | **`SpentGems` Negative-Amount Exploit & `CollectGems` Awards `0` Gems**<br>[Inventory.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Domain/Inventory.cs#L35-L43), [PlayerController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Player/PlayerController.cs#L104-L108) | `Inventory.SpentGems(int amount)` only checks `if (amount > GemsBalance)`—passing a negative number **adds** gems! Meanwhile `PlayerController.CollectGems()` constructs `new System.Random().Next(100)` per call (`0–99` inclusive, so digging a gem can award `0` gems). | Guard `amount <= 0` in `TrySpendGems()`, inject/reuse a single random generator (or read deterministic reward value from `ArtifactDefinitionSO`), and ensure gem rewards are `>= 1`. |
| **MAJ-06** | **`GenerateNeighbors()` Off-by-One Right Column Bug, $O(N^2)$ Cost & `Debug.Log` Spam**<br>[TileController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/TileController.cs#L32-L65) | Right-neighbor check uses `Tile.GridPosition.x < map.Last().GridPosition.x - 1` (L59) instead of `<= ... - 1` (like Down at L43), skipping the rightmost column's neighbors. It also runs $O(N^2)$ `First()` queries and logs 4 `Debug.Log` lines per tile for a `Neighbors` list that nothing ever reads. | Replace with `BoardGrid.GetNeighbors(GridCoord)` $O(1)$ lookup without startup `Debug.Log` spam. |
| **MAJ-07** | **Inverted Portrait Aspect Ratio Check in `CanvasMatch`**<br>[CanvasMatch.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Utils/CanvasMatch.cs#L18-L27) | In portrait orientation, `Screen.width / Screen.height` is always `< 1.0f`, so `aspect < 1.77f` is **always `true`** (it likely meant `height / width < 1.77f` or `aspect < 9f/16f`). Also only executes in `Awake()`, ignoring window resizes or orientation changes. | Fix the aspect ratio threshold (`(float)Screen.height / Screen.width < 1.77f`) or use `CanvasScaler.ScreenMatchMode.Expand` + safe-area fitter. |
| **MAJ-08** | **Unlinked DOTween Sequences, Unprotected Double-Clicks & Blank Image in `ShowWarning()`**<br>[Home.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Home/Home.cs#L43-L58), [MapSelection.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Home/MapSelection.cs#L31-L48), [RewardModalController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/RewardModalController.cs#L58-L89) | Rapidly clicking Play/Explore/CreateMap triggers overlapping `DOFade` tweens and duplicate `SceneManager.LoadScene` calls. Tweens lack `.SetLink(gameObject)`. In `RewardModalController.ShowWarning()`, `Image.sprite = null` renders an empty white rectangle. | Disable buttons / guard transition state on click, link/kill tweens on destroy, and hide `Image.gameObject` (or show a warning icon) in `ShowWarning()`. |
| **MAJ-09** | **Map Editor Usability & Mobile/Resolution Breakage (`OnGUI`, Click-Through, Camera Bug)**<br>[MapCreator.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/MapCreation/MapCreator.cs#L94-L138), [BaseTileController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/BaseTileController.cs#L70-L87), [CameraController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Utils/CameraController.cs#L8-L27) | `MapCreator.OnGUI()` uses hardcoded pixel rects (unreadable on high-DPI mobile screens), has no back button for touch devices (`KeyCode.Escape` only), and does not block `OnMouseDown`/`OnMouseEnter` on tiles underneath UI buttons. `CameraController` moves per-frame without `Time.deltaTime` and modifies `transform.position.z` on an **orthographic** camera (broken zoom). | Replace `OnGUI` with uGUI/UI Toolkit + `EventSystem.IsPointerOverGameObject()`, multiply camera pan by `Time.deltaTime`, and zoom via `Camera.orthographicSize`. |
| **MAJ-10** | **Biased & Allocating `.OrderBy(Random.Range)` Shuffling**<br>[ArtifactsController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/ArtifactsController.cs#L28), [BoardController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/BoardController.cs#L120) | Sorting a collection by an unstable random key (`OrderBy(_ => Random.Range(0, count - 1))`) is non-uniform, allocates LINQ iterators/sorting buffers, and breaks `IComparable` consistency rules. | Pick a single random index `Random.Range(0, list.Count)` or use Fisher–Yates shuffle. |
| **MAJ-11** | **Camera Parented to `Player` Inherits Dig Scale Punch & Lacks Clamping**<br>[PlayerController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Player/PlayerController.cs#L63-L64, L89) | `Camera.main.transform.SetParent(transform)` causes `transform.DOPunchScale(...)` during digging to scale the camera itself (skewing projection/child Z), and provides no map-edge camera clamping. | Use a dedicated `CameraFollowRig` (or Cinemachine `CinemachineCamera` + Confiner2D) tracking `Player.position` smoothly without parenting. |

---

### 5.3 Minor Bugs & Technical Debt

| ID | Issue & Location | Impact | Recommended Fix |
| :--- | :--- | :--- | :--- |
| **MIN-01** | **Typo (`Explores`), Fragmented Namespaces & Root-Level Script**<br>[BackButton.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/BackButton.cs), [CanvasMatch.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Utils/CanvasMatch.cs#L4), [PlayerService.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/Player/PlayerService.cs#L5) | Inconsistent namespaces (`.Scripts.`, `Fanatee.Noodles.*`, `Service.Artifact` on `PlayerService`, global namespace on `BackButton`, `SimpleChangeScene`, `ArtifactsController`). | Standardize folder & namespaces to `ExplorersOfTomorrow.*` and move `BackButton.cs` into `Scripts/Presentation/UI/`. |
| **MIN-02** | **Serialized `palletSelection: 0` (`TileType.None`) Overrides C# Default**<br>[CreateMap.unity](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scenes/CreateMap.unity#L239), [MapCreator.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/MapCreation/MapCreator.cs#L34) | Despite initializing `TileType.Normal` in code, `CreateMap.unity` serializes `palletSelection: 0` (`TileType.None`), so painting before clicking a palette button paints `None` tiles. | Make `_paletteSelection` private or initialize to `TileType.Normal` via an editor selection controller. |
| **MIN-03** | **Dead/Orphaned Files, Stale Prefabs & Scene Debris**<br>`Assets/StreamingAssets/*.xml`, root `artifacts`, `CoroutineRunner.cs`, `SimpleChangeScene.cs`, `TileTest.unity`, `Gema.prefab`, `TestePersona.prefab`, `GameManager.prefab`, `CreateMap.unity` | Unused legacy XML prototypes, an orphaned `Player` instance in `CreateMap.unity`, stale `_coroutineRunner` serialized field on `GameManager.prefab`, and unused test scene/prefabs clutter the project. | Remove obsolete XML/prototype files and clean up unused scene objects and stale prefab serialized fields. |
| **MIN-04** | **Unused Code Members & Imports**<br>[ActionButtonController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Player/ActionButtonController.cs#L8-L10), [BaseTileController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/BaseTileController.cs#L16), [Inventory.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Domain/Inventory.cs#L4), [PrefabManager.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/MapCreation/PrefabManager.cs#L14-L32) | Dead fields (`_actionButton`, `BaseTileController.Sprite`, `MapCreator.Player`), unused `PrefabManager` sprite/player fields, unused `using UnityEngine.XR;` / `System.Xml.Serialization`, and unused domain methods (`AddBones`, `PlaceArtifact`). | Delete dead code and unused `using` directives; enable IDE/Roslyn analyzer rules. |
| **MIN-05** | **Broken Persistent `m_OnClick` Listener (`{fileID: 0}`) & Missing `RemoveListener`**<br>[Home.unity](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scenes/Home.unity#L466-L470), [MapSelection.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Home/MapSelection.cs#L25-L27), [ActionButtonController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Player/ActionButtonController.cs#L22), [RewardModalController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/RewardModalController.cs#L46-L47) | `Home.unity`'s Play button has a dangling Inspector event targeting `{fileID: 0}` (`set_Id`) cleared at runtime by `RemoveAllListeners()`, while `MapSelection`, `ActionButtonController`, and `RewardModalController` never unsubscribe listeners in `OnDestroy()`. | Remove the broken Inspector persistent call in `Home.unity` and unsubscribe UI listeners in `OnDestroy()`. |
| **MIN-06** | **Compiler Warning `CS0108`: `ITile` Hides `IBaseTile` Members**<br>[ITile.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Domain/Interfaces/ITile.cs#L6-L9) | `ITile` redeclares `Type` and `GridPosition` already inherited from `IBaseTile`. | Remove duplicate declarations from `ITile` (or consolidate interfaces). |
| **MIN-07** | **`PlayerController.GridPosition` Debug Inspector Field Never Updates**<br>[PlayerController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Player/PlayerController.cs#L53-L83) | `GridPosition` is assigned in `Init()` (L62) and never updated in `Move()`. | Update in `Move()` or remove the redundant field in favor of reading `Player.GridPosition`. |
| **MIN-08** | **`TileZOrder` Truncation Around `0` & Delayed Player Sorting Update**<br>[TileZOrder.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Utils/TileZOrder.cs#L23), [PlayerController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Player/PlayerController.cs#L78-L82) | `-(int)(transform.position.y * 2)` truncates toward zero (e.g. `-0.4` and `+0.4` both yield `0`), and `UpdateZOrder()` only runs in `OnComplete()` after moving finishes, causing visual popping while walking vertically. | Use `Mathf.RoundToInt(-transform.position.y * 100f) + offset` and update continuously during movement (or `LateUpdate()` when moving). |
| **MIN-09** | **Hardcoded Magic Strings for Scenes, Tags & Storage Keys**<br>`"Home"`, `"MapSelection"`, `"GamePlay"`, `"CreateMap"`, `"GameManager"`, `"PrefabManager"`, `"map"`, `"artifacts"` | Typos silently fail at runtime and make scene renames brittle. | Centralize into `SceneIds` / `StorageKeys` constants or `ScriptableObject` scene references. |
| **MIN-10** | **`ProjectSettings` Jam Placeholders & Outdated Preview Git Package**<br>[ProjectSettings.asset](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/ProjectSettings/ProjectSettings.asset), [manifest.json](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Packages/manifest.json#L9) | `companyName: DefaultCompany`, `productName: Explores of Tomorrow`, `bundleVersion: 0.1`, empty `applicationIdentifier`, and `com.unity.2d.tilemap.extras` pinned to `#1.5.0-preview` on Unity 6. | Configure store metadata, bundle ID, icon/splash, and replace or remove the preview git dependency. |
| **MIN-11** | **Mixed Languages & Typos in Hardcoded Copy**<br>[ArtifactService.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Service/Artifact/ArtifactService.cs#L34-L45), [RewardModalController.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/Explores%20of%20Tomorrow/Scripts/Controller/Board/RewardModalController.cs#L83) | Home/MapSelection buttons are in English (`Play!`, `Explore`) while modals/curiosities are in Portuguese with missing accents/typos (`Cranio`, `potencia`, `sustentas`, `equilibrio`, `Voce`, `criacao`). | Extract all player-facing text into a localization table (PT-BR & EN). |
| **MIN-12** | **No `.asmdef` Files & Zero Automated Tests**<br>`Packages/manifest.json` (`com.unity.test-framework: 1.6.0`) | No compile-time layering enforcement and no regression protection for grid math, digging, inventory, or serialization. | Add `.asmdef` files and EditMode NUnit tests for `Domain` and `Application` services. |

---

## 6. Features to Add (Tiered for Casual Launch)

### Tier 1 — Core Pillars (MVP Required for First Release)
1. **Field Journal / Museum Encyclopedia:**
   - Dedicated accessible screen from `Home`, `MapSelection`, and `GamePlay` HUD.
   - Displays categories (`Bones`, `Pottery`, `Relics`), locked silhouettes (`???`) vs. unlocked sprites, scientific name, curiosity facts, discovery count, and **complete skeleton/set assembly progress** (e.g., T-Rex 4/4 bones -> unlocks full dinosaur illustration + bonus gems).
2. **True Multi-Map JSON File System:**
   - Named maps saved in `Application.persistentDataPath/Maps/<slug>.json` with metadata (`mapId`, `displayName`, `author`, `biomeId`, `schemaVersion`, `createdAt`, `updatedAt`).
   - Scrollable `MapSelection` list showing **Starter/Campaign Maps** alongside **Custom User Maps**, with Play, Edit, Duplicate, and Delete actions.
3. **Complete Excavation Level Loop:**
   - Gameplay HUD showing **Remaining Artifacts (`2 / 5 Found`)** and level name.
   - **Excavation Complete** summary modal (total artifacts found, new Journal entries unlocked, gems earned, Next Map / Replay / Back to Selection).
4. **Usable Map Editor Overhaul:**
   - Responsive uGUI / UI Toolkit palette (Tile types, **Specific Artifact Placement** vs. **Random Prize**, Player Spawn marker, Grid Size presets e.g. `8x8`–`20x20`, Biome selector).
   - **Undo / Redo** (`ICommand` stack), click-and-drag painting + flood fill, **Play-Test** directly from editor, and **BFS validation** (ensures player spawn exists, >= 1 artifact is placed, and all artifacts are reachable).
   - **Share / Import Map JSON** (copy/paste share string or file export/import for casual community sharing).

### Tier 2 — Casual Gameplay Depth & Game Feel
5. **Proximity / Sonar Detector ("Hot/Cold" Indicator):**
   - Instead of blind trial-and-error across dozens of `Dig` tiles, give the player a tactile proximity indicator (radar ring color/pulse frequency + subtle chime) when near a buried artifact.
6. **Gem Economy & Tool Upgrades:**
   - Make `GemsBalance` meaningful: spend gems in a **Camp Shop** to upgrade **Trowel** (faster dig / multi-layer break), **Detector** (wider sonar range), **Brush** (bonus gem chance), or **Compass** (hint ping).
7. **Multi-Layer Terrain Digging:**
   - Add surface layers (Topsoil -> Clay -> Cracked Stone) requiring 1–3 hits or upgraded tools, creating satisfying tactile pacing.
8. **Audio & Haptics System:**
   - `IAudioService` with `AudioMixer` (BGM + SFX channels + mute/volume toggles): cozy acoustic/adventure music, soft footsteps, dirt crunch, chime on gem find, fanfare on new Journal entry, and optional mobile haptic feedback.
9. **Unified Controls (Mobile + Desktop/Web):**
   - Add **Tap-to-Move & Tap-to-Dig** (A* grid pathfinding on `BoardGrid`) alongside the fixed virtual joystick, plus **WASD / Arrow keys + Space/Enter** for desktop/WebGL.
10. **Visual Juice & Feedback:**
    - Render the specific discovered fossil sprite rising from the tile, persistent crater decals on dug tiles, floating `+25 Gems` text popups, subtle camera micro-shake on rock hits, and smooth clamped camera follow.

### Tier 3 — Retention, Polish & Launch Readiness
11. **Curated Starter Campaign (3 Biomes / 15–20 Levels):**
    - *Jurassic Meadow*, *Sunken Desert*, *Frozen Tundra*—introducing new tile obstacles, multi-layer rocks, and fossil sets before unlocking the sandbox Map Editor.
12. **Museum / Trophy Camp Meta-Game:**
    - Visual camp/museum where completed fossil skeletons stand on pedestals as the player completes sets.
13. **30-Second Interactive FTUE (First-Time User Experience):**
    - First launch drops the player directly into a compact guided dig site ("Tap/Move -> Dig -> Check Journal") instead of an empty "build a map first" dead end.
14. **Localization (PT-BR & EN), Settings & Accessibility:**
    - Unity Localization tables, Pause/Settings modal (Audio, Controls, Language), notch-safe UI layout (`Screen.safeArea`), and icon/pattern markers on tiles for colorblind accessibility.

---

## 7. Step-by-Step Roadmap to a Ready-to-Launch Casual Game

### Phase 0 — Emergency Stabilization & Cleanup
- **Tasks:** Fix `CRIT-01`–`CRIT-08` (boundary `>= 0`, guard empty maps/artifacts, fix `Tile.Dig()` state, stop empty-tile `DOPunchScale` spam, unify editor/gameplay coordinate conversion). Remove dead XML/prototype files and broken `Home.unity` persistent listener.
- **Definition of Done:** Any map created in `CreateMap` (including `0`-prize edge cases, `>5` prizes, and edge-row/edge-column tiles) loads and plays in `GamePlay` without exceptions or coordinate drift.

### Phase 1 — Architectural Refactor & Test Foundation
- **Tasks:** Rename namespaces/folders to `ExplorersOfTomorrow.*`; create `.asmdef` files (`Domain`, `Application`, `Infrastructure`, `Presentation`, `Tests.EditMode`); introduce pure C# `GridCoord` and `BoardGrid`; extract `IMapRepository`, `IArtifactCatalog`, `IPlayerProgressRepository`, `ISceneLoader`; replace `GameManager`/`FindWithTag` with `CompositionRoot`.
- **Definition of Done:** Every scene boots standalone in the Editor; `Domain` has zero `UnityEngine` dependencies; EditMode unit tests pass for `BoardGrid`, `Tile`, `Inventory`, `ExcavationService`, and JSON serialization.

### Phase 2 — Core Game Loop & Field Journal MVP
- **Tasks:** Build `ArtifactCatalogSO` (expanding `Bone`, `Pottery`, `Relic` sets with clean localized copy); implement `JournalService` + `JournalView` (categories, silhouettes, set completion); implement level progress HUD (`X/Y Found`) and Excavation Complete modal; migrate persistence to versioned JSON files in `Application.persistentDataPath`.
- **Definition of Done:** Player can play a bundled map from `MapSelection`, dig fossils & gems, see new entries permanently unlocked in the Journal across app restarts, and complete the level cleanly.

### Phase 3 — Map Editor Overhaul & Campaign Content
- **Tasks:** Replace `MapCreator.OnGUI()` with responsive uGUI editor; add map naming, grid sizing, biome selection, Undo/Redo `ICommand`, explicit vs. random artifact placement, BFS reachability validation, Play-Test button, and JSON share/import; author 15–20 starter campaign maps across 2–3 biomes.
- **Definition of Done:** A new player has 15+ playable levels immediately on first launch and can create, validate, play-test, save, edit, and delete multiple named custom maps without touching `OnGUI` or `Escape`.

### Phase 4 — Casual Game Feel, Audio, Economy & Input
- **Tasks:** Migrate to Unity Input System; add Tap-to-Move A* pathfinding, fixed virtual joystick, and keyboard support; implement Proximity/Sonar detector mechanic and Gem Camp Shop (tool upgrades); integrate `AudioManager` (BGM + SFX) and tactile visual polish (floating gem popups, specific sprite pop-outs, smooth clamped camera follow).
- **Definition of Done:** Core loop feels responsive and rewarding with mouse, keyboard, and touch; gems earned from relics have a clear progression sink; audio/mute settings persist.

### Phase 5 — Production Hardening, QA & Launch
- **Tasks:** Configure `ProjectSettings` (`companyName`, `productName`, `applicationIdentifier`, versioning, icons, splash); add 30-second interactive FTUE, Pause/Settings menu, PT-BR & EN localization, safe-area UI anchoring; profile memory/draw calls/GC allocations on target devices (Android/iOS or WebGL); run full PlayMode regression & playthrough QA.
- **Definition of Done:** Zero critical/major bugs, target frame rate sustained (60 FPS on mid-tier mobile / smooth WebGL), clean store/WebGL build passes cold-start-to-level-5 smoke test.

