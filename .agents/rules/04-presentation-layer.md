---
trigger: glob
globs: "**/Scripts/Presentation/**/*.cs"
---

# Presentation Layer Rules (`ExplorersOfTomorrow.Presentation`)

When creating or modifying files under `Assets/ExplorersOfTomorrow/Scripts/Presentation/`:

1. **Humble View + Pure `*ViewState` Pattern:**
   - Extract state transitions, filtering, label formatting, and button-enablement decisions into pure C# `*ViewState` classes (zero `MonoBehaviour` dependency, unit-tested in `Tests/EditMode/Presentation/`).
   - Keep `MonoBehaviour` `*View` and `*Coordinator` classes thin (<= 250 lines target; 300 lines max for new classes). Do **not** grow legacy procedural mega-views (`FieldJournalView`, `MapListPanelView`, `CampShopView`, `SettingsModalView`, `MapEditorToolbarView`); decompose into focused sub-views or prefabs when editing them.
2. **Stop `Infrastructure` Leakage:**
   - Views must accept `Application` interfaces/services via `Initialize(...)` and never call `GameCompositionRoot.Instance` directly.
   - Do not add new `using ExplorersOfTomorrow.Infrastructure.*;` imports to `*View` classes.
3. **UI Theme, Layout & Localization:**
   - Resolve visual styling from `UiThemeSO` and `UiStyleHelper` (`ApplySpriteOrFallback` respecting 9-slice borders, `ApplyFont`, `ConfigureButtonTransitions`) instead of duplicating static `Color` constants.
   - Route all user-visible text through `ILocalizationService` + `LocalizationKeys`, and refresh labels on `LanguageChanged` (unsubscribing in `OnDestroy()`).
4. **DOTween, Input & Lifecycle Safety:**
   - Chain `.SetLink(gameObject)` on every DOTween tween/sequence, and kill/reset transform scale before `DOPunchScale` / `DOShake*`.
   - Unsubscribe all C# events and `Button.onClick` listeners in `OnDestroy()`.
   - Gate gameplay/editor actions while transitions (`_isTransitioning`) or modals (`IsOpen`) are active. Prefer centralized input adapters (`IGameInput`) over polling `UnityEngine.Input.GetKeyDown` inside multiple views.
   - Never allocate LINQ iterators, strings, or `GetComponent` calls inside `Update()` / `LateUpdate()`.

