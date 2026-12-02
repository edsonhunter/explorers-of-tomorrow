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

        private readonly bool _hasConfiguredCatalog;

        public IMapRepository MapRepository { get; }
        public IArtifactCatalog ArtifactCatalog { get; }
        public IArtifactVisualCatalog ArtifactVisuals { get; }
        public IPlayerProgressRepository ProgressRepository { get; }
        public PlayerProfileService PlayerProfile { get; }
        public JournalService Journal { get; }
        public ArtifactRewardDispatcher RewardDispatcher { get; }
        public BoardSessionService BoardSession { get; }
        public MapEditorSession MapEditor { get; }
        public ISceneLoader SceneLoader { get; }
        public IAudioService Audio { get; }
        public IRandomProvider Random { get; }

        public string SelectedMapId { get; set; } = "map";

        private GameCompositionRoot(
            IMapRepository mapRepository,
            IArtifactCatalog artifactCatalog,
            IArtifactVisualCatalog artifactVisuals,
            IPlayerProgressRepository progressRepository,
            ISceneLoader sceneLoader,
            IAudioService audioService,
            IRandomProvider random,
            bool hasConfiguredCatalog = true)
        {
            MapRepository = mapRepository ?? throw new ArgumentNullException(nameof(mapRepository));
            ArtifactCatalog = artifactCatalog ?? throw new ArgumentNullException(nameof(artifactCatalog));
            ArtifactVisuals = artifactVisuals ?? throw new ArgumentNullException(nameof(artifactVisuals));
            ProgressRepository = progressRepository ?? throw new ArgumentNullException(nameof(progressRepository));
            SceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            Audio = audioService ?? throw new ArgumentNullException(nameof(audioService));
            Random = random ?? throw new ArgumentNullException(nameof(random));
            _hasConfiguredCatalog = hasConfiguredCatalog;

            PlayerProfile = new PlayerProfileService(ProgressRepository);
            PlayerProfile.Load();

            Journal = new JournalService(ArtifactCatalog, PlayerProfile);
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

        public static GameCompositionRoot Initialize(ArtifactCatalogSO catalogAsset)
        {
            return EnsureInitialized(catalogAsset);
        }

        public static GameCompositionRoot EnsureInitialized(ArtifactCatalogSO catalogAsset = null)
        {
            if (_instance != null)
            {
                if (!_instance._hasConfiguredCatalog && catalogAsset != null)
                {
                    string selectedMapId = _instance.SelectedMapId;
                    var configuredCatalog = new ScriptableObjectArtifactCatalog(catalogAsset);
                    _instance = CreateDefaultWithCatalog(configuredCatalog, configuredCatalog, hasConfiguredCatalog: true);
                    _instance.SelectedMapId = selectedMapId;
                }

                return _instance;
            }

            IArtifactCatalog catalog;
            IArtifactVisualCatalog visuals;
            bool hasConfiguredCatalog;

            if (catalogAsset != null)
            {
                var soCatalog = new ScriptableObjectArtifactCatalog(catalogAsset);
                catalog = soCatalog;
                visuals = soCatalog;
                hasConfiguredCatalog = true;
            }
            else
            {
                var defaultCatalog = new DefaultArtifactCatalog();
                catalog = defaultCatalog;
                visuals = defaultCatalog;
                hasConfiguredCatalog = false;
            }

            _instance = CreateDefaultWithCatalog(catalog, visuals, hasConfiguredCatalog);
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

        private static GameCompositionRoot CreateDefaultWithCatalog(
            IArtifactCatalog catalog,
            IArtifactVisualCatalog visuals,
            bool hasConfiguredCatalog)
        {
            return new GameCompositionRoot(
                JsonFileMapRepository.CreateDefault(),
                catalog,
                visuals,
                JsonPlayerProgressRepository.CreateDefault(),
                new UnitySceneLoader(),
                new NullAudioService(),
                new SystemRandomProvider(),
                hasConfiguredCatalog);
        }
    }
}
