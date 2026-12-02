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
            IRandomProvider random)
        {
            MapRepository = mapRepository ?? throw new ArgumentNullException(nameof(mapRepository));
            ArtifactCatalog = artifactCatalog ?? throw new ArgumentNullException(nameof(artifactCatalog));
            ArtifactVisuals = artifactVisuals ?? throw new ArgumentNullException(nameof(artifactVisuals));
            ProgressRepository = progressRepository ?? throw new ArgumentNullException(nameof(progressRepository));
            SceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            Audio = audioService ?? throw new ArgumentNullException(nameof(audioService));
            Random = random ?? throw new ArgumentNullException(nameof(random));

            PlayerProfile = new PlayerProfileService(ProgressRepository);
            PlayerProfile.Load();

            Journal = new JournalService(ArtifactCatalog, PlayerProfile);
            RewardDispatcher = ArtifactRewardDispatcher.CreateDefault(Random);
            BoardSession = new BoardSessionService(ArtifactCatalog, RewardDispatcher, PlayerProfile, Random);
            MapEditor = new MapEditorSession();
        }

        public static GameCompositionRoot Instance => EnsureInitialized();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void BootstrapBeforeSceneLoad()
        {
            EnsureInitialized();
        }

        public static GameCompositionRoot EnsureInitialized()
        {
            if (_instance != null)
            {
                return _instance;
            }

            IArtifactCatalog catalog;
            IArtifactVisualCatalog visuals;

            ArtifactCatalogSO catalogAsset = Resources.Load<ArtifactCatalogSO>("ArtifactCatalog");
            if (catalogAsset != null)
            {
                var soCatalog = new ScriptableObjectArtifactCatalog(catalogAsset);
                catalog = soCatalog;
                visuals = soCatalog;
            }
            else
            {
                var defaultCatalog = new DefaultArtifactCatalog();
                catalog = defaultCatalog;
                visuals = defaultCatalog;
            }

            _instance = new GameCompositionRoot(
                JsonFileMapRepository.CreateDefault(),
                catalog,
                visuals,
                JsonPlayerProgressRepository.CreateDefault(),
                new UnitySceneLoader(),
                new NullAudioService(),
                new SystemRandomProvider());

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
    }
}

