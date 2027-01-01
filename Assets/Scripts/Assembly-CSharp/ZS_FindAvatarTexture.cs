using UnityEngine;

public class ZS_FindAvatarTexture : MonoBehaviour
{
	// 0x119fdc
	private void Start()
	{
		TUIMeshSprite component = base.gameObject.GetComponent<TUIMeshSprite>();
		RenderTexture renderTexture = FindTexture();
		component.CustomizeRect = new Rect(0f, 0f, renderTexture.width, renderTexture.height);
		component.CustomizeTexture = renderTexture;
		component.ForceUpdate();
	}

	// 0x11a17c
	public RenderTexture FindTexture()
	{
		Camera component = GameObject.Find("AvatarCamera").GetComponent<Camera>();
		if (component == null && component.targetTexture == null)
		{
			return null;
		}
		return component.targetTexture;
	}
}
