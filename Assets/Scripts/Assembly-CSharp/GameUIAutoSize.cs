using UnityEngine;

public class GameUIAutoSize : MonoBehaviour
{
#if !UNITY_IOS || UNITY_EDITOR
	private Vector3 m_baseScale;

	private int m_lastScreenWidth;

	private int m_lastScreenHeight;

	private bool m_initialized;
#endif

	// 0x114ce0
	private void Start()
	{
#if UNITY_IOS && !UNITY_EDITOR
		if (Mathf.Max(Screen.width, Screen.height) >= 960)
		{
			float num = Screen.width;
			float num2 = Screen.height;
			if (num == 2048f || num2 == 2048f)
			{
				num /= 2f;
				num2 /= 2f;
			}
			base.transform.localScale = new Vector3(base.transform.localScale.x * (num / 960f), base.transform.localScale.y * (num2 / 640f), base.transform.localScale.z);
		}
#else
		m_baseScale = base.transform.localScale;
		m_initialized = true;
		ApplyDesktopSize();
#endif
	}

#if !UNITY_IOS || UNITY_EDITOR
	private void ApplyDesktopSize()
	{
		if (!m_initialized || Screen.height <= 0)
		{
			return;
		}
		float aspect = (float)Screen.width / (float)Screen.height;
		float orthoSize = (aspect < 1.5f) ? (240f / aspect) : 160f;
		float num = orthoSize * aspect * 4f;
		float num2 = orthoSize * 4f;
		base.transform.localScale = new Vector3(m_baseScale.x * (num / 960f), m_baseScale.y * (num2 / 640f), m_baseScale.z);
		m_lastScreenWidth = Screen.width;
		m_lastScreenHeight = Screen.height;
	}

	private void Update()
	{
		if (Screen.height > 0 && (Screen.width != m_lastScreenWidth || Screen.height != m_lastScreenHeight))
		{
			ApplyDesktopSize();
		}
	}
#endif
}
