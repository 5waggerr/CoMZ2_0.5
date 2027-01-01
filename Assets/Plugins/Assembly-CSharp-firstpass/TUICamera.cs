using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class TUICamera : MonoBehaviour
{
	public bool lock960x640;

	public Rect m_viewRect;

#if !UNITY_IOS || UNITY_EDITOR
	private int m_lastScreenWidth;

	private int m_lastScreenHeight;
#endif

	// 0x30d48
	public void Initialize(int layer, int depth)
	{
		base.transform.position = Vector3.zero;
		base.transform.rotation = Quaternion.identity;
		base.transform.localScale = Vector3.one;
		bool flag = TUI.IsRetina();
		bool flag2 = TUI.IsDoubleHD();
		Camera camera = GetComponent<Camera>();
		camera.transform.localPosition = new Vector3(1f / (float)((!flag) ? 2 : 4) / (float)((!flag2) ? 1 : 2), -1f / (float)((!flag) ? 2 : 4) / (float)((!flag2) ? 1 : 2), 0f);
		GetComponent<Camera>().nearClipPlane = -128f;
		GetComponent<Camera>().farClipPlane = 128f;
		GetComponent<Camera>().orthographic = true;
		GetComponent<Camera>().depth = depth;
		GetComponent<Camera>().cullingMask = 1 << layer;
		GetComponent<Camera>().clearFlags = CameraClearFlags.Depth;
		m_viewRect = new Rect(0f, 0f, Screen.width, Screen.height);
#if UNITY_IOS && !UNITY_EDITOR
		if (lock960x640)
		{
			if (Screen.width >= 960 && Screen.height >= 640)
			{
				m_viewRect = new Rect((float)(Screen.width - 960) / 2f, (float)(Screen.height - 640) / 2f, 960f, 640f);
			}
			else if (Screen.width >= 640 && Screen.height >= 960)
			{
				m_viewRect = new Rect((float)(Screen.width - 640) / 2f, (float)(Screen.height - 960) / 2f, 640f, 960f);
			}
		}
		GetComponent<Camera>().pixelRect = m_viewRect;
		GetComponent<Camera>().aspect = m_viewRect.width / m_viewRect.height;
		GetComponent<Camera>().orthographicSize = m_viewRect.height / (float)((!flag) ? 2 : 4) / (float)((!flag2) ? 1 : 2);
#else
		ApplyDesktopViewport(camera);
#endif
	}

#if !UNITY_IOS || UNITY_EDITOR
	private void ApplyDesktopViewport(Camera camera)
	{
		if (Screen.height <= 0 || camera == null)
		{
			return;
		}
		m_viewRect = new Rect(0f, 0f, Screen.width, Screen.height);
		float aspect = m_viewRect.width / m_viewRect.height;
		camera.pixelRect = m_viewRect;
		camera.aspect = aspect;
		camera.orthographicSize = (aspect < 1.5f) ? (240f / aspect) : 160f;
		m_lastScreenWidth = Screen.width;
		m_lastScreenHeight = Screen.height;
	}

	private void Update()
	{
		if (Screen.height > 0 && (Screen.width != m_lastScreenWidth || Screen.height != m_lastScreenHeight))
		{
			ApplyDesktopViewport(GetComponent<Camera>());
		}
	}
#endif
}
