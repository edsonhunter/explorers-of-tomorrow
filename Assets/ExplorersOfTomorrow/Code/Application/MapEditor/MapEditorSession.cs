using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Application.MapEditor
{
    /// <summary>
    /// Pure application session managing map authoring, undo/redo history, validation, and DTO export.
    /// </summary>
    public sealed class MapEditorSession
    {
        private readonly Stack<IEditorCommand> _undoStack = new Stack<IEditorCommand>();
        private readonly Stack<IEditorCommand> _redoStack = new Stack<IEditorCommand>();

        public BoardGrid Grid { get; private set; }
        public string MapId { get; set; } = "map";
        public string DisplayName { get; set; } = "Custom Map";
        public GridCoord? ExplicitSpawn { get; private set; }

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public void NewBlankMap(int width, int height, string mapId = "map", string displayName = "Custom Map")
        {
            Grid = new BoardGrid(width, height, TileType.Normal);
            MapId = string.IsNullOrWhiteSpace(mapId) ? "map" : mapId.Trim();
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? "Custom Map" : displayName.Trim();
            ExplicitSpawn = null;
            _undoStack.Clear();
            _redoStack.Clear();
        }

        public bool LoadMap(MapDataDto mapData, IArtifactCatalog catalog)
        {
            if (mapData == null || mapData.Width <= 0 || mapData.Height <= 0)
            {
                return false;
            }

            Grid = MapMapper.ToBoardGrid(mapData, catalog);
            MapId = string.IsNullOrWhiteSpace(mapData.MapId) ? "map" : mapData.MapId.Trim();
            DisplayName = string.IsNullOrWhiteSpace(mapData.DisplayName) ? MapId : mapData.DisplayName.Trim();
            ExplicitSpawn = mapData.HasExplicitSpawn
                ? new GridCoord(mapData.SpawnX, mapData.SpawnY)
                : (GridCoord?)null;

            _undoStack.Clear();
            _redoStack.Clear();
            return true;
        }

        public bool PaintTile(
            GridCoord coord,
            TileType newType,
            int digLayers = 1,
            ArtifactDefinition explicitArtifact = null)
        {
            if (Grid == null || !Grid.TryGetTile(coord, out Tile tile))
            {
                return false;
            }

            bool isDiggable = newType == TileType.Dig || newType == TileType.Prize;
            int normalizedLayers = isDiggable ? Math.Max(1, digLayers) : 1;
            ArtifactDefinition normalizedArtifact = isDiggable ? explicitArtifact : null;

            int currentLayers = tile.IsDiggableType ? Math.Max(1, tile.RemainingDigLayers) : 1;
            string currentArtifactId = tile.BuriedArtifact != null ? tile.BuriedArtifact.Id : string.Empty;
            string nextArtifactId = normalizedArtifact != null ? normalizedArtifact.Id : string.Empty;

            if (tile.Type == newType &&
                currentLayers == normalizedLayers &&
                string.Equals(currentArtifactId, nextArtifactId, StringComparison.Ordinal))
            {
                return false;
            }

            var command = new SetTileCommand(tile, newType, normalizedLayers, normalizedArtifact);
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear();
            return true;
        }

        public void SetExplicitSpawn(GridCoord? spawnCoord)
        {
            ExplicitSpawn = spawnCoord;
        }

        public bool Undo()
        {
            if (_undoStack.Count == 0)
            {
                return false;
            }

            IEditorCommand command = _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command);
            return true;
        }

        public bool Redo()
        {
            if (_redoStack.Count == 0)
            {
                return false;
            }

            IEditorCommand command = _redoStack.Pop();
            command.Execute();
            _undoStack.Push(command);
            return true;
        }

        public MapValidationResult Validate()
        {
            if (Grid == null)
            {
                return new MapValidationResult(new[]
                {
                    new MapValidationIssue(
                        MapValidationIssueType.NoWalkableTiles,
                        null,
                        "No map grid is currently loaded.")
                });
            }

            return Grid.Validate(ExplicitSpawn);
        }

        public MapDataDto ExportDto()
        {
            if (Grid == null)
            {
                throw new InvalidOperationException("Cannot export map before initializing a grid.");
            }

            return MapMapper.ToDto(Grid, MapId, DisplayName, ExplicitSpawn);
        }
    }
}

