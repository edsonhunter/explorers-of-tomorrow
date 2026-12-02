using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Infrastructure.Bootstrap;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Navigation
{
    /// <summary>
    /// Ensures the composition root is initialized in the Loader scene and navigates to the initial scene.
    /// </summary>
    public class LoaderBootstrap : MonoBehaviour
    {
        [SerializeField] private SceneId _initialScene = SceneId.Home;

        private void Start()
        {
            GameCompositionRoot.EnsureInitialized();
            GameCompositionRoot.Instance.SceneLoader.LoadScene(_initialScene);
        }
    }
}
