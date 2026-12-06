using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.MapEditor;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Infrastructure.Audio;
using ExplorersOfTomorrow.Infrastructure.Bootstrap;
using ExplorersOfTomorrow.Infrastructure.Catalog;
using ExplorersOfTomorrow.Infrastructure.Persistence;
using ExplorersOfTomorrow.Presentation.Common;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.MapEditor
{
    /// <summary>
    /// Coordinates the map authoring scene using <see cref="MapEditorSession"/>, <see cref="MapEditorToolbarView"/>, and <see cref="IMapRepository"/>.
    /// </summary>
    public class MapEditorCoordinator : MonoBehaviour
    {
        [SerializeField]
        private Vector2 mapSize = new Vector2(16, 16);

        [SerializeField]
        private Transform _mapTransform = null;

        [SerializeField]
        private string _mapName = "map";

        [SerializeField]
        private MapEditorTileView _tilePrefab = null;

        [SerializeField]
        private ArtifactCatalogSO _artifactCatalog = null;

        [SerializeField]
        private CampaignMapCatalogSO _campaignMaps = null;

        [SerializeField]
        private AudioBankSO _audioBank = null;

        [SerializeField]
        private UiThemeSO _uiTheme = null;

        private readonly Dictionary<GridCoord, MapEditorTileView> _tileViews =
            new Dictionary<GridCoord, MapEditorTileView>();

        private GameCompositionRoot _root;
        private MapEditorSession _session;
        private MapEditorPaletteState _palette;
        private MapEditorToolbarView _toolbar;

        private void Start()
        {
            _root = GameCompositionRoot.Initialize(_artifactCatalog, _campaignMaps, _audioBank);
            _session = _root.MapEditor;
            _palette = new MapEditorPaletteState();
            UiThemeSO theme = UiThemeRegistry.Resolve(_uiTheme);

            bool shouldLoadSelected = _root.LoadSelectedMapInEditorOnOpen;
            _root.LoadSelectedMapInEditorOnOpen = false;

            bool loadedExisting = false;
            if (shouldLoadSelected &&
                !string.IsNullOrWhiteSpace(_root.SelectedMapId) &&
                _root.MapRepository.TryLoadMap(_root.SelectedMapId, out MapDataDto existingMap) &&
                _session.LoadMap(existingMap, _root.ArtifactCatalog))
            {
                mapSize = new Vector2(_session.Grid.Width, _session.Grid.Height);
                loadedExisting = true;
            }
            else
            {
                string initialMapId = ResolveNewCustomMapId();
                int width = Mathf.Max(1, Mathf.RoundToInt(mapSize.x));
                int height = Mathf.Max(1, Mathf.RoundToInt(mapSize.y));
                _session.NewBlankMap(width, height, initialMapId, initialMapId);
            }

            _toolbar = GetComponent<MapEditorToolbarView>();
            if (_toolbar == null)
            {
                _toolbar = gameObject.AddComponent<MapEditorToolbarView>();
            }

            _toolbar.BuildToolbar(_session.MapId, theme);
            SubscribeToolbar();

            RebuildGridViews();
            RefreshToolbarState();
            _toolbar.SetStatus(loadedExisting
                ? $"Loaded '{_session.MapId}'"
                : $"Editing '{_session.MapId}' ({_session.Grid.Width}x{_session.Grid.Height})");
        }

        private string ResolveNewCustomMapId()
        {
            string candidate = !string.IsNullOrWhiteSpace(_root.SelectedMapId)
                ? _root.SelectedMapId.Trim()
                : string.Empty;

            if (string.IsNullOrEmpty(candidate) || IsBuiltInCampaignId(candidate))
            {
                return !string.IsNullOrWhiteSpace(_mapName) &&
                    !string.Equals(_mapName, "map", StringComparison.OrdinalIgnoreCase) &&
                    !IsBuiltInCampaignId(_mapName)
                    ? _mapName.Trim()
                    : "custom_map";
            }

            return candidate;
        }

        private bool IsBuiltInCampaignId(string mapId)
        {
            if (_root == null || _root.MapSelection == null || string.IsNullOrWhiteSpace(mapId))
            {
                return false;
            }

            IReadOnlyList<MapCatalogEntry> maps = _root.MapSelection.GetAvailableMaps();
            for (int i = 0; i < maps.Count; i++)
            {
                if (maps[i].IsBuiltIn &&
                    string.Equals(maps[i].MapId, mapId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void Update()
        {
            if (_toolbar != null && _toolbar.IsTypingMapName)
            {
                return;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                HandleBack();
                return;
            }

            bool ctrlHeld = UnityEngine.Input.GetKey(KeyCode.LeftControl) || UnityEngine.Input.GetKey(KeyCode.RightControl);
            if (ctrlHeld && UnityEngine.Input.GetKeyDown(KeyCode.Z))
            {
                HandleUndo();
            }
            else if (ctrlHeld && UnityEngine.Input.GetKeyDown(KeyCode.Y))
            {
                HandleRedo();
            }
        }

        private void OnDestroy()
        {
            UnsubscribeToolbar();
        }

        private void SubscribeToolbar()
        {
            if (_toolbar == null)
            {
                return;
            }

            _toolbar.TileToolSelected += HandleTileToolSelected;
            _toolbar.SpawnToolSelected += HandleSpawnToolSelected;
            _toolbar.CycleArtifactRequested += HandleCycleArtifact;
            _toolbar.UndoRequested += HandleUndo;
            _toolbar.RedoRequested += HandleRedo;
            _toolbar.ClearRequested += HandleClear;
            _toolbar.LoadRequested += HandleLoad;
            _toolbar.SaveRequested += HandleSaveOnly;
            _toolbar.PlayTestRequested += HandlePlayTest;
            _toolbar.BackRequested += HandleBack;
            _toolbar.MapNameChanged += HandleMapNameChanged;
        }

        private void UnsubscribeToolbar()
        {
            if (_toolbar == null)
            {
                return;
            }

            _toolbar.TileToolSelected -= HandleTileToolSelected;
            _toolbar.SpawnToolSelected -= HandleSpawnToolSelected;
            _toolbar.CycleArtifactRequested -= HandleCycleArtifact;
            _toolbar.UndoRequested -= HandleUndo;
            _toolbar.RedoRequested -= HandleRedo;
            _toolbar.ClearRequested -= HandleClear;
            _toolbar.LoadRequested -= HandleLoad;
            _toolbar.SaveRequested -= HandleSaveOnly;
            _toolbar.PlayTestRequested -= HandlePlayTest;
            _toolbar.BackRequested -= HandleBack;
            _toolbar.MapNameChanged -= HandleMapNameChanged;
        }

        private void HandleTileToolSelected(TileType tileType)
        {
            _palette.SelectTileTool(tileType);
            RefreshToolbarState();
        }

        private void HandleSpawnToolSelected()
        {
            _palette.SelectSpawnTool();
            RefreshToolbarState();
        }

        private void HandleCycleArtifact()
        {
            _palette.CycleArtifact(_root.ArtifactCatalog.GetAll());
            RefreshToolbarState();
        }

        private void HandleMapNameChanged(string newName)
        {
            string trimmed = string.IsNullOrWhiteSpace(newName) ? "map" : newName.Trim();
            _session.MapId = trimmed;
            _session.DisplayName = trimmed;
        }

        private void HandleTilePaint(GridCoord coord)
        {
            if (_session == null || _session.Grid == null)
            {
                return;
            }

            if (_palette.IsSpawnToolSelected)
            {
                if (!_session.Grid.CanMoveTo(coord))
                {
                    _toolbar?.SetStatus("Spawn must be placed on a walkable tile.", isError: true);
                    return;
                }

                GridCoord? previousSpawn = _session.ExplicitSpawn;
                _session.SetExplicitSpawn(coord);

                if (previousSpawn.HasValue)
                {
                    RefreshTileView(previousSpawn.Value);
                }

                RefreshTileView(coord);
                _toolbar?.SetStatus($"Spawn set to {coord}");
                return;
            }

            var artifact = _palette.SelectedTileType == TileType.Prize ? _palette.SelectedArtifact : null;
            if (!_session.PaintTile(coord, _palette.SelectedTileType, 1, artifact))
            {
                return;
            }

            if (_session.ExplicitSpawn.HasValue &&
                _session.ExplicitSpawn.Value == coord &&
                !_session.Grid.CanMoveTo(coord))
            {
                _session.SetExplicitSpawn(null);
            }

            RefreshTileView(coord);
            RefreshToolbarState();
        }

        private void HandleUndo()
        {
            if (_session != null && _session.Undo())
            {
                RefreshAllTileViews();
                RefreshToolbarState();
            }
        }

        private void HandleRedo()
        {
            if (_session != null && _session.Redo())
            {
                RefreshAllTileViews();
                RefreshToolbarState();
            }
        }

        private void HandleClear()
        {
            int width = Mathf.Max(1, Mathf.RoundToInt(mapSize.x));
            int height = Mathf.Max(1, Mathf.RoundToInt(mapSize.y));
            _session.NewBlankMap(width, height, _session.MapId, _session.DisplayName);
            RebuildGridViews();
            RefreshToolbarState();
            _toolbar?.SetStatus($"Cleared '{_session.MapId}'");
        }

        private void HandleLoad()
        {
            if (!_root.MapRepository.TryLoadMap(_session.MapId, out MapDataDto loaded) ||
                !_session.LoadMap(loaded, _root.ArtifactCatalog))
            {
                _toolbar?.SetStatus($"No saved map found for '{_session.MapId}'.", isError: true);
                return;
            }

            mapSize = new Vector2(_session.Grid.Width, _session.Grid.Height);
            _toolbar?.SetMapName(_session.MapId);
            RebuildGridViews();
            RefreshToolbarState();
            _toolbar?.SetStatus($"Loaded '{_session.MapId}'");
        }

        private void HandleSaveOnly()
        {
            TrySaveCurrentMap();
        }

        private void HandlePlayTest()
        {
            if (!TrySaveCurrentMap())
            {
                return;
            }

            _root.SelectedMapId = _session.MapId;
            _root.SceneLoader.LoadScene(SceneId.GamePlay);
        }

        private bool TrySaveCurrentMap()
        {
            MapValidationResult validation = _session.Validate();
            if (!validation.IsValid)
            {
                string message = validation.Issues.Count > 0
                    ? validation.Issues[0].Message
                    : "Map layout is invalid.";
                _toolbar?.SetStatus(message, isError: true);
                return false;
            }

            MapDataDto dto = _session.ExportDto();
            _root.MapRepository.SaveMap(dto);
            _session.MapId = dto.MapId;
            _root.SelectedMapId = dto.MapId;
            _toolbar?.SetMapName(dto.MapId);
            _toolbar?.SetStatus($"Saved '{dto.MapId}'!");
            return true;
        }

        private void HandleBack()
        {
            _root.SceneLoader.LoadScene(SceneId.MapSelection);
        }

        private void RebuildGridViews()
        {
            _tileViews.Clear();

            if (_mapTransform != null)
            {
                for (int i = _mapTransform.childCount - 1; i >= 0; i--)
                {
                    Destroy(_mapTransform.GetChild(i).gameObject);
                }
            }

            if (_session.Grid == null || _tilePrefab == null)
            {
                return;
            }

            int width = _session.Grid.Width;
            int height = _session.Grid.Height;

            foreach (IReadOnlyTile tile in _session.Grid.AllTiles)
            {
                Vector3 worldPos = GridCoordConverter.GridToWorld(tile.Position, width, height);
                MapEditorTileView view = Instantiate(_tilePrefab, worldPos, Quaternion.identity, _mapTransform);
                bool isSpawn = _session.ExplicitSpawn.HasValue && _session.ExplicitSpawn.Value == tile.Position;
                view.Init(tile, isSpawn, HandleTilePaint);
                _tileViews[tile.Position] = view;
            }
        }

        private void RefreshTileView(GridCoord coord)
        {
            if (_session.Grid != null &&
                _session.Grid.TryGetTile(coord, out Tile tile) &&
                _tileViews.TryGetValue(coord, out MapEditorTileView view))
            {
                bool isSpawn = _session.ExplicitSpawn.HasValue && _session.ExplicitSpawn.Value == coord;
                view.Refresh(tile, isSpawn);
            }
        }

        private void RefreshAllTileViews()
        {
            if (_session.Grid == null)
            {
                return;
            }

            foreach (IReadOnlyTile tile in _session.Grid.AllTiles)
            {
                RefreshTileView(tile.Position);
            }
        }

        private void RefreshToolbarState()
        {
            _toolbar?.RefreshState(_palette, _session != null && _session.CanUndo, _session != null && _session.CanRedo);
        }
    }
}
