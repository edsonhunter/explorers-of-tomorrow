using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Infrastructure.Audio;
using ExplorersOfTomorrow.Infrastructure.Bootstrap;
using ExplorersOfTomorrow.Infrastructure.Catalog;
using ExplorersOfTomorrow.Infrastructure.Persistence;
using ExplorersOfTomorrow.Presentation.Common;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Navigation
{
    /// <summary>
    /// Ensures the composition root is initialized in the Loader scene and navigates to the initial scene.
    /// </summary>
    public class LoaderBootstrap : MonoBehaviour
    {
        [SerializeField] private SceneId _initialScene = SceneId.Home;
        [SerializeField] private ArtifactCatalogSO _artifactCatalog = null;
        [SerializeField] private CampaignMapCatalogSO _campaignMaps = null;
        [SerializeField] private AudioBankSO _audioBank = null;
        [SerializeField] private UiThemeSO _uiTheme = null;

        private void Awake()
        {
            UiThemeRegistry.Register(_uiTheme);
            GameCompositionRoot.Initialize(_artifactCatalog, _campaignMaps, _audioBank);
        }

        private void Start()
        {
            GameCompositionRoot.Instance.SceneLoader.LoadScene(_initialScene);
        }
    }
}
