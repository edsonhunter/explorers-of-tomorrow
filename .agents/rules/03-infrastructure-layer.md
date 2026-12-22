---
trigger: glob
globs: "**/Scripts/Infrastructure/**/*.cs"
---

# Infrastructure Layer Rules (`ExplorersOfTomorrow.Infrastructure`)

When creating or modifying files under `Assets/ExplorersOfTomorrow/Scripts/Infrastructure/`:

1. **Adapter-Only Responsibility:** Infrastructure implements `Application.Ports` using Unity/OS APIs (`System.IO`, `ScriptableObject`, `AudioSource`, `SceneManager`, `JsonUtility`). Never place gameplay rules, reward math, or UI layout logic in Infrastructure.
2. **Persistence Safety (`Infrastructure/Persistence/`):**
   - Persist maps and player progress as **versioned JSON files** under `Application.persistentDataPath` via `IJsonSerializer` (never `PlayerPrefs` blobs).
   - Guard against corrupt/empty files, path traversal in map slugs/IDs, and schema evolution (`SchemaVersion`), preserving backward compatibility and safe defaults.
   - Built-in campaign maps (`CampaignMapCatalogSO` / `Data/Maps/*.json`) are read-only and must never be overwritten or deleted by custom map operations.
3. **Data-Driven Catalogs (`Infrastructure/Catalog/`):**
   - Author static catalog definitions and visual mappings via `ScriptableObject` assets (`ArtifactCatalogSO`, `ArtifactDefinitionSO`, `AudioBankSO`) wired through serialized references—never `Resources.Load`.
   - Maintain a deterministic fallback (`DefaultArtifactCatalog`, `NullAudioService`) so EditMode tests and standalone scene boots never crash with `NullReferenceException`.
4. **Composition Root Discipline (`GameCompositionRoot`):**
   - `GameCompositionRoot` is the **sole** place where concrete `Infrastructure` adapters and `Application` services are instantiated together.
   - Always support `CreateCustom(...)` and `ResetForTests()` for isolated integration testing without disk or singleton pollution.
   - Avoid mid-session instance replacement that discards active `BoardSession` or `MapEditor` state.

