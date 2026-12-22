---
trigger: glob
globs: "**/Scripts/Domain/**/*.cs"
---

# Domain Layer Rules (`ExplorersOfTomorrow.Domain`)

When creating or modifying files under `Assets/ExplorersOfTomorrow/Scripts/Domain/`:

1. **Zero Unity Dependency:** `ExplorersOfTomorrow.Domain.asmdef` enforces `"noEngineReferences": true` and `references: []`. Never import `UnityEngine`, `TMPro`, `DG.Tweening`, or serialization attributes tied to Unity.
2. **Pure Value & Entity Modeling:**
   - Represent board coordinates strictly with `GridCoord` (`int X, int Y`) and `GridDirection`.
   - Maintain `$O(1)$` coordinate lookup in `BoardGrid` (`Tile[,]`). Never introduce `$O(N)$` linear `List.First(...)` scans for grid queries.
   - Keep `ArtifactDefinition` immutable. Validate constructor arguments (`null`/whitespace IDs, negative depths/rewards) upfront.
3. **Encapsulation & Invariants:**
   - Expose read-only contracts (`IReadOnlyBoardGrid`, `IReadOnlyTile`, `IReadOnlyInventory`, `IReadOnlyJournalProgress`) to outer layers.
   - Never expose public mutable collections (`List<T>`, `HashSet<T>`, arrays); return `IReadOnlyCollection<T>` / `IReadOnlyList<T>` or query methods (`HasDiscovered(id)`).
   - State transitions (`Tile.Dig`, `PlayerState.TryBeginMove`, `PlayerState.TryBeginDig`, `PlayerInventory.TrySpendGems`) must preserve invariants (e.g., never allow negative gem spending, never leave `CanDig` stale when layers reach `0`, never allow actions while `Player.IsBusy`).
4. **Mandatory Unit Tests:** Every new or modified Domain class/method MUST have deterministic NUnit EditMode tests under `Assets/ExplorersOfTomorrow/Tests/EditMode/Domain/` covering happy paths, boundary coordinates `(0,0)` and `(Width-1, Height-1)`, and invalid transitions.

