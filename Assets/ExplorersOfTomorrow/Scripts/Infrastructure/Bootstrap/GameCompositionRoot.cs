using System;
using ExplorersOfTomorrow.Application.MapEditor;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Rewards;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Infrastructure.Audio;
using ExplorersOfTomorrow.Infrastructure.Catalog;
using ExplorersOfTomorrow.Infrastructure.Navigation;
using ExplorersOfTomorrow.Infrastructure.Persistence;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Bootstrap
{
    /// <summary>
    /// Zero-dependency composition root wiring application services and Unity infrastructure adapters.
    /// </summary>
    public sealed class GameCompositionRoot
    {
        private static GameCompositionRoot _instance;

        private readonly ArtifactCatalogSO _configuredArtifactCatalogAsset;
        private readonly CampaignMapCatalogSO _configuredMapCatalogAsset;

        public IMapRepository MapRepository { get; }
        public IArtifactCatalog ArtifactCatalog { get; }
        public IArtifactVisualCatalog ArtifactVisuals { get; }
        public IPlayerProgressRepository ProgressRepository { get; }
        public PlayerProfileService PlayerProfile { get; }
        public JournalService Journal { get; }
        public MapSelectionService MapSelection { get; }
        public CampShopService CampShop { get; }
        public ArtifactRewardDispatcher RewardDispatcher { get; }
        public BoardSessionService BoardSession { get; }
        public MapEditorSession MapEditor { get; }
        public ISceneLoader SceneLoader { get; }
        public IAudioService Audio { get; }
        public IRandomProvider Random { get; }

        public string SelectedMapId { get; set; } = "site_01_camp";
        public bool LoadSelectedMapInEditorOnOpen { get; set; }

        private GameCompositionRoot(
            IMapRepository mapRepository,
            IArtifactCatalog artifactCatalog,
            IArtifactVisualCatalog artifactVisuals,
            IPlayerProgressRepository progressRepository,
            ISceneLoader sceneLoader,
            IAudioService audioService,
            IRandomProvider random,
            ArtifactCatalogSO configuredArtifactCatalogAsset = null,
            CampaignMapCatalogSO configuredMapCatalogAsset = null)
        {
            MapRepository = mapRepository ?? throw new ArgumentNullException(nameof(mapRepository));
            ArtifactCatalog = artifactCatalog ?? throw new ArgumentNullException(nameof(artifactCatalog));
            ArtifactVisuals = artifactVisuals ?? throw new ArgumentNullException(nameof(artifactVisuals));
            ProgressRepository = progressRepository ?? throw new ArgumentNullException(nameof(progressRepository));
            SceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            Audio = audioService ?? throw new ArgumentNullException(nameof(audioService));
            Random = random ?? throw new ArgumentNullException(nameof(random));
            _configuredArtifactCatalogAsset = configuredArtifactCatalogAsset;
            _configuredMapCatalogAsset = configuredMapCatalogAsset;

            PlayerProfile = new PlayerProfileService(ProgressRepository);
            PlayerProfile.Load();

            Journal = new JournalService(ArtifactCatalog, PlayerProfile);
            MapSelection = new MapSelectionService(MapRepository, PlayerProfile);
            CampShop = new CampShopService(PlayerProfile);
            RewardDispatcher = ArtifactRewardDispatcher.CreateDefault(Random);
            BoardSession = new BoardSessionService(ArtifactCatalog, RewardDispatcher, PlayerProfile, Random);
            MapEditor = new MapEditorSession();
        }

        public static GameCompositionRoot Instance => EnsureInitialized();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            _instance = null;
        }

        public static GameCompositionRoot Initialize(
            ArtifactCatalogSO catalogAsset,
            CampaignMapCatalogSO campaignMaps = null)
        {
            return EnsureInitialized(catalogAsset, campaignMaps);
        }

        public static GameCompositionRoot EnsureInitialized(
            ArtifactCatalogSO catalogAsset = null,
            CampaignMapCatalogSO campaignMaps = null)
        {
            if (_instance != null)
            {
                bool needsArtifactUpgrade = _instance._configuredArtifactCatalogAsset == null && catalogAsset != null;
                bool needsMapUpgrade = _instance._configuredMapCatalogAsset == null && campaignMaps != null;

                if (needsArtifactUpgrade || needsMapUpgrade)
                {
                    ArtifactCatalogSO targetArtifact = catalogAsset ?? _instance._configuredArtifactCatalogAsset;
                    CampaignMapCatalogSO targetMaps = campaignMaps ?? _instance._configuredMapCatalogAsset;
                    string previousSelectedMap = _instance.SelectedMapId;
                    bool previousEditFlag = _instance.LoadSelectedMapInEditorOnOpen;

                    _instance = CreateDefaultWithAssets(targetArtifact, targetMaps);
                    _instance.LoadSelectedMapInEditorOnOpen = previousEditFlag;
                    _instance.SelectedMapId = _instance.MapSelection.ResolveInitialSelectedMapId(previousSelectedMap);
                }

                return _instance;
            }

            _instance = CreateDefaultWithAssets(catalogAsset, campaignMaps);
            string resolvedInitialMap = _instance.MapSelection.ResolveInitialSelectedMapId(_instance.SelectedMapId);
            if (!string.IsNullOrEmpty(resolvedInitialMap))
            {
                _instance.SelectedMapId = resolvedInitialMap;
            }

            return _instance;
        }

        public static GameCompositionRoot CreateCustom(
            IMapRepository mapRepository,
            IArtifactCatalog artifactCatalog,
            IArtifactVisualCatalog artifactVisuals,
            IPlayerProgressRepository progressRepository,
            ISceneLoader sceneLoader,
            IAudioService audioService,
            IRandomProvider random)
        {
            return new GameCompositionRoot(
                mapRepository,
                artifactCatalog,
                artifactVisuals,
                progressRepository,
                sceneLoader,
                audioService,
                random);
        }

        public static void ResetForTests()
        {
            _instance = null;
        }

        private static GameCompositionRoot CreateDefaultWithAssets(
            ArtifactCatalogSO artifactCatalogAsset,
            CampaignMapCatalogSO campaignMapsAsset)
        {
            IArtifactCatalog catalog;
            IArtifactVisualCatalog visuals;

            if (artifactCatalogAsset != null)
            {
                var soCatalog = new ScriptableObjectArtifactCatalog(artifactCatalogAsset);
                catalog = soCatalog;
                visuals = soCatalog;
            }
            else
            {
                var defaultCatalog = new DefaultArtifactCatalog();
                catalog = defaultCatalog;
                visuals = defaultCatalog;
            }

            return new GameCompositionRoot(
                JsonFileMapRepository.CreateDefault(campaignMapsAsset),
                catalog,
                visuals,
                JsonPlayerProgressRepository.CreateDefault(),
                new UnitySceneLoader(),
                new NullAudioService(),
                new SystemRandomProvider(),
                artifactCatalogAsset,
                campaignMapsAsset);
        }
    }
}
