using UnityEngine;

public class CameraFade : MonoBehaviour
{
	// 0xa57bc
	protected int cameraFadeDepth = 999999;

	protected static GameObject cameraFade;

	protected static CameraFade fade;

	protected Color fadeInColor = new Color(0.5f, 0.5f, 0.5f, 0f);

	protected Color fadeOutColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	protected float m_time;

	protected bool isfadein;

	protected bool isfadeout;

	protected float lasttime;

	private Texture2D fadeTexture;

	private Color fadeColor;

	private Rect fadeRect;

	// 0xa59b0
	public void Init()
	{
		transform.position = new Vector3(0f, 0f, cameraFadeDepth);
		transform.localScale = Vector3.zero;
		fadeTexture = CameraTexture(Color.black);
		fadeColor = fadeInColor;
		fadeRect = new Rect(0f, 0f, Screen.width, Screen.height);
	}

	// 0xa5c88
	protected Texture2D CameraTexture(Color color)
	{
		Texture2D texture2D = new Texture2D(16, 16, TextureFormat.ARGB32, false);
		Color[] array = new Color[Screen.width * Screen.height];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = color;
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	// 0xa5db0
	public static void CameraFadeOut(float time)
	{
		Check();
		fade.FadeOut(time);
	}

	// 0xa5e14
	public static void CameraFadeIn(float time)
	{
		Check();
		fade.FadeIn(time);
	}

	// 0xa5e78
	public static void Clear()
	{
		if (cameraFade != null)
		{
			Object.Destroy(cameraFade);
			cameraFade = null;
			fade = null;
		}
	}

	// 0xa5f0c
	protected static void Check()
	{
		if (cameraFade == null)
		{
			cameraFade = new GameObject("CameraFade");
			fade = cameraFade.AddComponent<CameraFade>();
			fade.Init();
		}
	}

	// 0xa600c
	protected void FadeOut(float time)
	{
		m_time = time;
		isfadeout = true;
		isfadein = false;
		lasttime = 0f;
	}

	// 0xa6074
	protected void FadeIn(float time)
	{
		m_time = time;
		isfadein = true;
		isfadeout = false;
		lasttime = 0f;
	}

	// 0xa60dc
	private void Update()
	{
		if (isfadeout || isfadein)
		{
			lasttime += Time.deltaTime;
			if (isfadeout)
			{
				fadeColor = Color.Lerp(fadeInColor, fadeOutColor, Mathf.Clamp01(lasttime / m_time));
			}
			else if (isfadein)
			{
				fadeColor = Color.Lerp(fadeOutColor, fadeInColor, Mathf.Clamp01(lasttime / m_time));
			}
			if (lasttime >= m_time)
			{
				isfadein = false;
				isfadeout = false;
				lasttime = 0f;
				m_time = 0f;
			}
		}
	}

	private void OnGUI()
	{
		if (fadeTexture != null)
		{
			GUI.depth = -cameraFadeDepth;
			Color prev = GUI.color;
			GUI.color = fadeColor;
			GUI.DrawTexture(fadeRect, fadeTexture, ScaleMode.StretchToFill);
			GUI.color = prev;
		}
	}

	// 0xa63a4
	private void OnDestroy()
	{
		cameraFade = null;
		fade = null;
	}
}
