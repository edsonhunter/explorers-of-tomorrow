using UnityEngine;
using UnityEngine.UI;

namespace Fanatee.Noodles.View.CanvasHelper
{
	public class CanvasMatch : MonoBehaviour
	{
		[SerializeField]
		private CanvasScaler _canvasScaler = null;

		private CanvasScaler CanvasScaler => _canvasScaler;

		private void Awake()
		{
			CheckAspectRatio();
		}

		public void CheckAspectRatio()
		{
			if (Screen.orientation == ScreenOrientation.Portrait ||
				Screen.orientation == ScreenOrientation.PortraitUpsideDown)
			{
				float aspect = (float) Screen.width / (float) Screen.height;
				// valor alterado para ser a media entre 1080:1920 e 1668:2388 (ipad pro 11)
				CanvasScaler.matchWidthOrHeight = aspect < 1.77f ? 1 : 0;
			}
		}

		private string GetHierarchyPath()
		{
			var result = gameObject.name;
			var parentTransform = transform.parent;
			while (parentTransform)
			{
				result = $"{parentTransform.name}/{result}";
				parentTransform = parentTransform.parent;
			}

			result = $"{gameObject.scene.name}/{result}";
			return result;
		}
	}
}
