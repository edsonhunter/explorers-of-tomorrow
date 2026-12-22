---
trigger: glob
globs: "**/Scripts/Application/**/*.cs"
---

# Application Layer Rules (`ExplorersOfTomorrow.Application`)

When creating or modifying files under `Assets/ExplorersOfTomorrow/Scripts/Application/`:

1. **Compile-Time Purity:** `ExplorersOfTomorrow.Application.asmdef` enforces `"noEngineReferences": true` and references **only** `ExplorersOfTomorrow.Domain`. Never reference `UnityEngine`, `Infrastructure`, or `Presentation`.
2. **Ports & Dependency Inversion (`Application/Ports/`):**
   - Define narrow, ISP-compliant interfaces for external capabilities (`IMapRepository`, `IArtifactCatalog`, `IPlayerProgressRepository`, `ISceneLoader`, `IAudioService`, `IGameInput`, `IRandomProvider`, `ILocalizationService`).
   - Prefer injecting narrow port interfaces into Application services rather than concrete neighbor services whenever adding or refactoring constructors.
3. **Open/Closed Strategies & Commands:**
   - New artifact reward behaviors MUST implement `IArtifactRewardHandler` and register in `ArtifactRewardDispatcher`—never add `switch (artifact.Type)` branches across services.
   - New map editor mutations MUST implement `IEditorCommand` (`Execute()` / `Undo()`) through `MapEditorSession`.
4. **Deterministic Outcomes & CQS:**
   - Return immutable outcome/view-model types (`MoveOutcome`, `ExcavationOutcome`, `RewardOutcome`, `PurchaseUpgradeOutcome`) rather than throwing exceptions for normal gameplay outcomes.
   - Inject `IRandomProvider` for all randomness (Fisher–Yates pool shuffling, reward rolls, spawn tie-breaking).
5. **Localization Completeness:** Every new `LocalizationKeys` constant MUST include both `LanguageCode.PortugueseBrazil` (with proper Portuguese accents/diacritics) and `LanguageCode.English` entries, verified by `LocalizationAndSettingsTests`.

