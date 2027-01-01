using UnityEngine;

public class Devil_S_CameraAdjustForiPad : MonoBehaviour
{
	public bool bFullScreen;

	// 0xb3bfc
	private void Awake()
	{
		if (!bFullScreen)
		{
			Debug.LogWarning("Screen Size : " + Screen.width + " " + Screen.height);
			Camera camera = GetComponent<Camera>();
			float width = ((!(camera.pixelRect.width > 960f)) ? camera.pixelRect.width : 960f);
			float height = ((!(camera.pixelRect.height > 640f)) ? camera.pixelRect.height : 640f);
			if (Screen.width >= 1024 && Screen.height >= 768)
			{
				camera.pixelRect = new Rect(((float)Screen.width - width) * 0.5f, ((float)Screen.height - height) * 0.5f, width, height);
				Debug.LogWarning("ipad : " + camera.pixelRect);
			}
		}
	}
}
