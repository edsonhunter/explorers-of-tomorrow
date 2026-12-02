using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Common
{
    /// <summary>
    /// Adjusts CanvasScaler matchWidthOrHeight for tall versus tablet portrait aspect ratios.
    /// </summary>
    public class CanvasMatch : MonoBehaviour
    {
        [SerializeField] private CanvasScaler _canvasScaler = null;

        private CanvasScaler CanvasScaler => _canvasScaler;

        private void Awake()
        {
            CheckAspectRatio();
        }

        public void CheckAspectRatio()
        {
            if (CanvasScaler == null || Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            if (Screen.orientation == ScreenOrientation.Portrait ||
                Screen.orientation == ScreenOrientation.PortraitUpsideDown)
            {
                float aspect = (float)Screen.height / (float)Screen.width;
                // valor alterado para ser a media entre 1080:1920 e 1668:2388 (ipad pro 11)
                CanvasScaler.matchWidthOrHeight = aspect < 1.77f ? 1f : 0f;
            }
        }
    }
}
