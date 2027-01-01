using UnityEngine;

public class RenderToTextureSetting : MonoBehaviour
{
	private Camera m_camera;

	// 0x114f94
	public Vector2 TextureSize = new Vector2(256f, 256f);

	public RenderTexture rt;

	// 0x11504c
	private void Start()
	{
	}

	// 0x115078
	public void StartRender()
	{
		m_camera = base.gameObject.GetComponent<Camera>();
		if (m_camera == null)
		{
			Debug.LogError("No Camera!");
		}
		RenderTextureFormat format = RenderTextureFormat.ARGB1555;
		if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB1555))
		{
			format = RenderTextureFormat.Default;
		}
		rt = new RenderTexture(Mathf.FloorToInt(TextureSize.x), Mathf.FloorToInt(TextureSize.y), 24, format);
		m_camera.targetTexture = rt;
		m_camera.aspect = (float)rt.width / (float)rt.height;
	}
}
