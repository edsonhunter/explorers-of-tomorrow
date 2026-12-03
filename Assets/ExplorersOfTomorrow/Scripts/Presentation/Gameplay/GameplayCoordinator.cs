using System;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Infrastructure.Bootstrap;
using ExplorersOfTomorrow.Infrastructure.Catalog;
using ExplorersOfTomorrow.Infrastructure.Persistence;
using ExplorersOfTomorrow.Presentation.Common;
using ExplorersOfTomorrow.Presentation.Input;
using ExplorersOfTomorrow.Presentation.Journal;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Thin scene coordinator connecting <see cref="BoardSessionService"/> with gameplay views and <see cref="IGameInput"/>.
    /// </summary>
    public class GameplayCoordinator : MonoBehaviour
    {
        [SerializeField]
        private Transform _mapContainer = null;

        [SerializeField]
        private PlayerView _player = null;

        [SerializeField]
        private FallbackArtifactVisuals _artifactsController = null;

        [SerializeField]
        private JoystickController _joystickController = null;

        [SerializeField]
        private ActionButtonController _actionButtonController = null;

        [SerializeField]
        private RewardModalView _rewardModalController = null;

        [SerializeField]
        private GemsBalanceView _gemsBalanceController = null;

        [SerializeField]
        private GameplayTileView _tilePrefab = null;

        [SerializeField]
        private ArtifactCatalogSO _artifactCatalog = null;

        [SerializeField]
        private CampaignMapCatalogSO _campaignMaps = null;

        private readonly BoardView _boardView = new BoardView();
        private GameCompositionRoot _root;
        private BoardSessionService _session;
        private IGameInput _gameInput;
        private FieldJournalView _journalView;
        private ProximityDetectorView _proximityView;

        private void Start()
        {
            _root = GameCompositionRoot.Initialize(_artifactCatalog, _campaignMaps);
            _session = _root.BoardSession;

            UnityGameInputAdapter adapter = GetComponent<UnityGameInputAdapter>();
            if (adapter == null)
            {
                adapter = gameObject.AddComponent<UnityGameInputAdapter>();
            }

            adapter.Bind(_joystickController, _actionButtonController);
            _gameInput = adapter;
            _gameInput.IsEnabled = false;

            if (_rewardModalController != null)
            {
                _rewardModalController.Init();
                _rewardModalController.OpenStateChanged += OnModalOpenStateChanged;
            }

            _journalView = GetComponent<FieldJournalView>();
            if (_journalView == null)
            {
                _journalView = gameObject.AddComponent<FieldJournalView>();
            }

            _journalView.OpenStateChanged += OnModalOpenStateChanged;
            _journalView.Initialize(
                _root.Journal,
                _root.ArtifactVisuals,
                _artifactsController,
                FieldJournalView.JournalTriggerPlacement.TopCenter,
                () => _rewardModalController == null || !_rewardModalController.IsOpen);

            if (_gemsBalanceController != null)
            {
                _gemsBalanceController.SetBalance(_root.PlayerProfile.Player.Inventory.GemsBalance);
            }

            MapDataDto mapData = null;
            string mapIdToLoad = _root.SelectedMapId;
            if (string.IsNullOrWhiteSpace(mapIdToLoad) || !_root.MapRepository.TryLoadMap(mapIdToLoad, out mapData))
            {
                string resolvedId = _root.MapSelection.ResolveInitialSelectedMapId(mapIdToLoad);
                if (!string.IsNullOrWhiteSpace(resolvedId) && _root.MapRepository.TryLoadMap(resolvedId, out mapData))
                {
                    _root.SelectedMapId = resolvedId;
                }
            }

            if (mapData == null || !_session.StartSession(mapData))
            {
                ShowMissingMapWarning();
                return;
            }

            _boardView.Build(_session.Grid, _tilePrefab, _mapContainer);

            if (_player != null)
            {
                _player.SetMoveSpeedMultiplier(_session.GetPlayerMoveDurationMultiplier());
                _player.SnapTo(
                    _boardView.GetWorldPosition(_session.Player.Position),
                    _session.Player.Facing);
            }

            _proximityView = GetComponent<ProximityDetectorView>();
            if (_proximityView == null)
            {
                _proximityView = gameObject.AddComponent<ProximityDetectorView>();
            }

            _proximityView.Initialize();
            RefreshProximityHud();

            ConfigureCamera();

            _gameInput.MoveRequested += HandleMoveRequested;
            _gameInput.DigRequested += HandleDigRequested;
            RefreshInputEnabled();
        }

        private void OnDestroy()
        {
            if (_gameInput != null)
            {
                _gameInput.MoveRequested -= HandleMoveRequested;
                _gameInput.DigRequested -= HandleDigRequested;
            }

            if (_rewardModalController != null)
            {
                _rewardModalController.OpenStateChanged -= OnModalOpenStateChanged;
            }

            if (_journalView != null)
            {
                _journalView.OpenStateChanged -= OnModalOpenStateChanged;
            }
        }

        private void ConfigureCamera()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null || _player == null || _session == null || !_session.HasActiveSession)
            {
                return;
            }

            CameraFollowRig rig = mainCamera.GetComponent<CameraFollowRig>();
            if (rig == null)
            {
                rig = mainCamera.gameObject.AddComponent<CameraFollowRig>();
            }

            rig.SetTarget(_player.transform);
            rig.SetBounds(GridCoordConverter.ComputeBoardWorldBounds(_session.Grid.Width, _session.Grid.Height));
            rig.SnapToTarget();
        }

        private void OnModalOpenStateChanged(bool isOpen)
        {
            RefreshInputEnabled();
        }

        private void RefreshInputEnabled()
        {
            if (_gameInput == null)
            {
                return;
            }

            bool rewardOpen = _rewardModalController != null && _rewardModalController.IsOpen;
            bool journalOpen = _journalView != null && _journalView.IsOpen;
            bool hasSession = _session != null && _session.HasActiveSession;
            _gameInput.IsEnabled = hasSession && !rewardOpen && !journalOpen;
        }

        private void HandleMoveRequested(GridDirection direction)
        {
            if (_session == null || !_session.HasActiveSession)
            {
                return;
            }

            MoveOutcome outcome = _session.TryMove(direction);
            if (!outcome.Moved)
            {
                return;
            }

            RefreshProximityHud();

            Vector3 worldPos = _boardView.GetWorldPosition(outcome.TargetCoord);
            if (_player != null)
            {
                _player.PlayMove(worldPos, outcome.Direction, _session.CompletePlayerAction);
            }
            else
            {
                _session.CompletePlayerAction();
            }
        }

        private void HandleDigRequested()
        {
            if (_session == null || !_session.HasActiveSession)
            {
                return;
            }

            ExcavationOutcome outcome = _session.TryDigCurrentTile();
            if (!outcome.StartedDig)
            {
                return;
            }

            Sprite rewardSprite = ResolveRewardSprite(outcome.DigResult.UnearthedArtifact);

            if (_player != null)
            {
                _player.PlayDig(_session.CompletePlayerAction);
            }
            else
            {
                _session.CompletePlayerAction();
            }

            if (_boardView.TryGetTileView(outcome.TileCoord, out GameplayTileView tileView))
            {
                tileView.PlayDigFeedback(outcome.DigResult, rewardSprite, () => HandleDigReveal(outcome, rewardSprite));
            }
            else
            {
                HandleDigReveal(outcome, rewardSprite);
            }
        }

        private void HandleDigReveal(ExcavationOutcome outcome, Sprite rewardSprite)
        {
            if (_gemsBalanceController != null && _session != null && _session.Player != null)
            {
                _gemsBalanceController.SetBalance(_session.Player.Inventory.GemsBalance);
            }

            if (_journalView != null)
            {
                _journalView.Refresh();
            }

            RefreshProximityHud();

            Action onDiscoveryClosed = () =>
            {
                if (outcome.IsMapCompleted)
                {
                    ShowMapCompleteModal();
                }
            };

            if (outcome.Reward != null && outcome.Reward.ShouldShowDiscoveryModal && _rewardModalController != null)
            {
                _rewardModalController.ShowArtifactDiscovery(
                    outcome.Reward.Artifact,
                    rewardSprite,
                    outcome.Reward.IsNewJournalDiscovery,
                    onDiscoveryClosed);
                return;
            }

            onDiscoveryClosed();
        }

        private void ShowMissingMapWarning()
        {
            if (_rewardModalController == null)
            {
                _root.SceneLoader.LoadScene(SceneId.CreateMap);
                return;
            }

            _rewardModalController.ShowMessage(
                "Construa um mapa!",
                "Voc\u00ea precisa de um mapa v\u00e1lido para jogar! V\u00e1 para a cena de cria\u00e7\u00e3o de mapa.",
                null,
                () => _root.SceneLoader.LoadScene(SceneId.CreateMap));
        }

        private void ShowMapCompleteModal()
        {
            if (_rewardModalController == null)
            {
                _root.SceneLoader.LoadScene(SceneId.MapSelection);
                return;
            }

            _rewardModalController.ShowMessage(
                "Escava\u00e7\u00e3o Conclu\u00edda!",
                $"Voc\u00ea encontrou todos os {_session.TotalArtifacts} tesouros deste mapa!",
                null,
                () => _root.SceneLoader.LoadScene(SceneId.MapSelection));
        }

        private Sprite ResolveRewardSprite(ArtifactDefinition artifact)
        {
            if (artifact == null)
            {
                return null;
            }

            if (_root != null &&
                _root.ArtifactVisuals != null &&
                _root.ArtifactVisuals.TryGetSprite(artifact.Id, out Sprite sprite) &&
                sprite != null)
            {
                return sprite;
            }

            return _artifactsController != null ? _artifactsController.GetFallbackSprite(artifact) : null;
        }

        private void RefreshProximityHud()
        {
            if (_proximityView == null || _session == null || !_session.HasActiveSession)
            {
                return;
            }

            int remaining = _session.TotalArtifacts - _session.FoundArtifacts;
            _proximityView.UpdateReading(_session.GetProximityReading(), remaining);
        }
    }
}
