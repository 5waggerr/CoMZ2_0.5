using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class TUICameraTexture : MonoBehaviour
{
	public Camera texture_camera;

	// 0x119e6c
	private void Start()
	{
	}

	// 0x119e98
	public void ResetCameraTexture()
	{
		StartCoroutine(SetCameraTexture());
	}

	// 0x119ee8, 0x17b9b0
	[DebuggerHidden]
	public IEnumerator SetCameraTexture()
	{
		TUIMeshSprite mesh_sprite = base.gameObject.GetComponent<TUIMeshSprite>();
		while (texture_camera == null)
		{
			yield return 1;
		}
		while (texture_camera.targetTexture == null)
		{
			yield return 1;
		}
		RenderTexture texture = FindTexture();
		mesh_sprite.CustomizeRect = new Rect(0f, 0f, texture.width, texture.height);
		mesh_sprite.CustomizeTexture = texture;
		mesh_sprite.ForceUpdate();
	}

	// 0x119f30
	public RenderTexture FindTexture()
	{
		if (texture_camera == null && texture_camera.targetTexture == null)
		{
			return null;
		}
		return texture_camera.targetTexture;
	}
}
