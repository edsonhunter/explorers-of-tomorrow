using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;

namespace ExplorersOfTomorrow.Presentation.MapEditor
{
    /// <summary>
    /// Tracks active brush selection (tile type, spawn tool, or explicit artifact) in the map editor.
    /// </summary>
    public sealed class MapEditorPaletteState
    {
        public TileType SelectedTileType { get; private set; } = TileType.Normal;
        public bool IsSpawnToolSelected { get; private set; }
        public ArtifactDefinition SelectedArtifact { get; private set; }

        public void SelectTileTool(TileType tileType)
        {
            if (tileType == TileType.None || !Enum.IsDefined(typeof(TileType), tileType))
            {
                throw new ArgumentException($"Unsupported editor tile tool '{tileType}'.", nameof(tileType));
            }

            SelectedTileType = tileType;
            IsSpawnToolSelected = false;
        }

        public void SelectSpawnTool()
        {
            IsSpawnToolSelected = true;
        }

        public void CycleArtifact(IReadOnlyList<ArtifactDefinition> catalog)
        {
            if (catalog == null || catalog.Count == 0)
            {
                SelectedArtifact = null;
                return;
            }

            if (SelectedArtifact == null)
            {
                SelectedArtifact = catalog[0];
                return;
            }

            int currentIndex = -1;
            for (int i = 0; i < catalog.Count; i++)
            {
                if (catalog[i] != null && string.Equals(catalog[i].Id, SelectedArtifact.Id, StringComparison.Ordinal))
                {
                    currentIndex = i;
                    break;
                }
            }

            int nextIndex = currentIndex + 1;
            SelectedArtifact = nextIndex >= 0 && nextIndex < catalog.Count ? catalog[nextIndex] : null;
        }

        public void ClearArtifactSelection()
        {
            SelectedArtifact = null;
        }

        public string GetSelectedArtifactLabel()
        {
            return SelectedArtifact == null
                ? "Artifact: Random"
                : $"Artifact: {SelectedArtifact.Name}";
        }
    }
}

