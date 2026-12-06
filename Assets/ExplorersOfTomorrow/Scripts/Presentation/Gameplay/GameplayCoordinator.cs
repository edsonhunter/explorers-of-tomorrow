using System;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Infrastructure.Audio;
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

        [SerializeField]
        private AudioBankSO _audioBank = null;

        [SerializeField]
        private UiThemeSO _uiTheme = null;

        private readonly BoardView _boardView = new BoardView();
        private GameCompositionRoot _root;
        private BoardSessionService _session;
        private IGameInput _gameInput;
        private FieldJournalView _journalView;
        private ProximityDetectorView _proximityView;

        private void Start()
        {
            _root = GameCompositionRoot.Initialize(_artifactCatalog, _campaignMaps, _audioBank);
            _root.Audio.PlayMusic(AudioCueIds.MusicGameplay);
            _session = _root.BoardSession;
            UiThemeSO theme = UiThemeRegistry.Resolve(_uiTheme);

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
                () => _rewardModalController == null || !_rewardModalController.IsOpen,
                _root.Localization,
                _root.Audio,
                theme);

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

            _proximityView.Initialize(_root.Localization, theme);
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

            _root.Audio.PlaySfx(AudioCueIds.Step);
            ProximityReading reading = _session.GetProximityReading();
            if (reading.Heat == ProximityHeat.Hot || reading.Heat == ProximityHeat.OnTarget)
            {
                _root.Audio.PlaySfx(AudioCueIds.SonarPing);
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

            _root.Audio.PlaySfx(AudioCueIds.Dig);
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

            if (outcome.DigResult.FoundArtifact && outcome.Reward != null)
            {
                string foundCue = outcome.Reward.Artifact.Type == ArtifactType.Relic
                    ? AudioCueIds.GemFound
                    : AudioCueIds.ArtifactFound;
                _root.Audio.PlaySfx(foundCue);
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
                    onDiscoveryClosed,
                    _root.Localization);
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

            ILocalizationService loc = _root.Localization;
            _rewardModalController.ShowMessage(
                loc.Get(LocalizationKeys.ModalMissingMapTitle),
                loc.Get(LocalizationKeys.ModalMissingMapBody),
                null,
                () => _root.SceneLoader.LoadScene(SceneId.CreateMap));
        }

        private void ShowMapCompleteModal()
        {
            _root.Audio.PlaySfx(AudioCueIds.MapComplete);
            if (_rewardModalController == null)
            {
                _root.SceneLoader.LoadScene(SceneId.MapSelection);
                return;
            }

            ILocalizationService loc = _root.Localization;
            _rewardModalController.ShowMessage(
                loc.Get(LocalizationKeys.ModalMapCompleteTitle),
                loc.Format(LocalizationKeys.ModalMapCompleteBodyFormat, _session.TotalArtifacts),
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
