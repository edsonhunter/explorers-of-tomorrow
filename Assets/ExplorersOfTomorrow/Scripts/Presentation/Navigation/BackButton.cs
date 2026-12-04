using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Infrastructure.Bootstrap;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Navigation
{
    /// <summary>
    /// Navigates back to a configured target scene when invoked by UI buttons.
    /// </summary>
    public class BackButton : MonoBehaviour
    {
        [SerializeField] private SceneId _targetScene = SceneId.MapSelection;

        private bool _isNavigating;

        public void Back()
        {
            if (_isNavigating)
            {
                return;
            }

            _isNavigating = true;
            GameCompositionRoot.Instance.Audio.PlaySfx(AudioCueIds.UiClick);
            GameCompositionRoot.Instance.SceneLoader.LoadScene(_targetScene);
        }
    }
}
