---
trigger: glob
globs: "**/Tests/**/*.cs, **/*.unity, **/*.prefab, **/*.asset"
---

# Testing, QA & Unity Asset Integrity Rules

When writing tests under `Assets/ExplorersOfTomorrow/Tests/` or modifying Unity YAML assets (`.unity`, `.prefab`, `.asset`):

1. **Deterministic Unit & Integration Tests:**
   - Never rely on wall-clock timing, real `Application.persistentDataPath`, unseeded `Random`, or static state left behind by previous tests.
   - Always reset static test hooks (`GameCompositionRoot.ResetForTests()`, `UiThemeRegistry.ResetForTests()`) in `[SetUp]` and `[TearDown]`, and write temporary persistence tests to isolated `Path.GetTempPath()` directories cleaned up in `[TearDown]`.
   - Use seeded `SystemRandomProvider(seed)` or deterministic `IRandomProvider` test doubles (`ApplicationTestDoubles`).
2. **Mandatory Edge-Case Matrix:**
   - **Grid & Coordinates:** Test `(0, 0)`, `(Width - 1, Height - 1)`, negative/out-of-bounds coordinates, `1x1` boards, impassable walls, and unreachable BFS islands.
   - **Excavation & Player State:** Test multi-layer digging (`RemainingDigLayers > 1`), digging empty vs. artifact tiles, busy-state rejection (`Player.IsBusy`), and map completion triggers (`RemainingBuriedArtifacts == 0`).
   - **Economy & Journal:** Test negative/zero gem guards, insufficient balance, max upgrade level caps, duplicate fossil discoveries vs. first-time Journal unlocks, and set completion (`4/4` bones).
   - **Persistence & Migration:** Test null/empty/corrupt JSON handling, schema versioning, and built-in campaign map immutability.
3. **Scene, Prefab & `ScriptableObject` YAML Guardrails:**
   - Verify all serialized `{fileID: ..., guid: ..., type: ...}` references resolve to existing `.meta` GUIDs (no dangling `{fileID: 0}` on required Inspector fields or persistent `m_OnClick` listeners).
   - Validate 9-slice `spriteBorder` settings on UI sprites referenced by `UiTheme.asset` (`UiThemeAssetValidationTests`).
   - Ensure all 5 build scenes (`Loader`, `Home`, `MapSelection`, `GamePlay`, `CreateMap`) can initialize cleanly standalone via `GameCompositionRoot.Initialize(...)`.

