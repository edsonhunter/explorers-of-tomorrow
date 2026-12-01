using System;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;

namespace ExplorersOfTomorrow.Application.MapEditor
{
    /// <summary>
    /// Reversible command that paints a tile's terrain type, dig layers, and optional artifact.
    /// </summary>
    public sealed class SetTileCommand : IEditorCommand
    {
        private readonly Tile _tile;
        private readonly TileType _newType;
        private readonly int _newDigLayers;
        private readonly ArtifactDefinition _newArtifact;

        private readonly TileType _previousType;
        private readonly int _previousDigLayers;
        private readonly ArtifactDefinition _previousArtifact;

        public SetTileCommand(
            Tile tile,
            TileType newType,
            int newDigLayers,
            ArtifactDefinition newArtifact)
        {
            _tile = tile ?? throw new ArgumentNullException(nameof(tile));
            _newType = newType;
            _newDigLayers = newDigLayers;
            _newArtifact = newArtifact;

            _previousType = tile.Type;
            _previousDigLayers = tile.IsDiggableType ? Math.Max(1, tile.RemainingDigLayers) : 1;
            _previousArtifact = tile.BuriedArtifact;
        }

        public void Execute()
        {
            Apply(_newType, _newDigLayers, _newArtifact);
        }

        public void Undo()
        {
            Apply(_previousType, _previousDigLayers, _previousArtifact);
        }

        private void Apply(TileType type, int digLayers, ArtifactDefinition artifact)
        {
            _tile.ClearArtifact();
            _tile.SetType(type, digLayers);

            if (artifact != null && _tile.IsDiggableType)
            {
                _tile.BuryArtifact(artifact);
            }
        }
    }
}

