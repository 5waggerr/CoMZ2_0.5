using UnityEngine;

public class GameUIAutoLayout : MonoBehaviour
{
	public bool left;

	public bool right;

	public bool top;

	public bool bottom;

#if !UNITY_IOS || UNITY_EDITOR
	private Vector3 m_basePosition;

	private int m_lastScreenWidth;

	private int m_lastScreenHeight;

	private bool m_initialized;
#endif

	// 0x114834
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
			float x = 0f;
			float y = 0f;
			if (left)
			{
				x = base.transform.position.x - (num - 960f) / 4f;
			}
			if (right)
			{
				x = base.transform.position.x + (num - 960f) / 4f;
			}
			if (top)
			{
				y = base.transform.position.y + (num2 - 640f) / 4f;
			}
			if (bottom)
			{
				y = base.transform.position.y - (num2 - 640f) / 4f;
			}
			base.transform.position = new Vector3(x, y, base.transform.position.z);
		}
#else
		m_basePosition = base.transform.position;
		m_initialized = true;
		ApplyDesktopLayout();
#endif
	}

#if !UNITY_IOS || UNITY_EDITOR
	private void ApplyDesktopLayout()
	{
		if (!m_initialized || Screen.height <= 0)
		{
			return;
		}
		float aspect = (float)Screen.width / (float)Screen.height;
		float orthoSize = (aspect < 1.5f) ? (240f / aspect) : 160f;
		float num = orthoSize * aspect * 4f;
		float num2 = orthoSize * 4f;
		float x = m_basePosition.x;
		float y = m_basePosition.y;
		if (left)
		{
			x = m_basePosition.x - (num - 960f) / 4f;
		}
		if (right)
		{
			x = m_basePosition.x + (num - 960f) / 4f;
		}
		if (top)
		{
			y = m_basePosition.y + (num2 - 640f) / 4f;
		}
		if (bottom)
		{
			y = m_basePosition.y - (num2 - 640f) / 4f;
		}
		base.transform.position = new Vector3(x, y, m_basePosition.z);
		m_lastScreenWidth = Screen.width;
		m_lastScreenHeight = Screen.height;
	}
#endif

	// 0x114c80
	private void Update()
	{
#if !UNITY_IOS || UNITY_EDITOR
		if (Screen.height > 0 && (Screen.width != m_lastScreenWidth || Screen.height != m_lastScreenHeight))
		{
			ApplyDesktopLayout();
		}
#endif
	}
}
