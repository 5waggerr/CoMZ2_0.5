using UnityEngine;

[AddComponentMenu("Image Effects/Edge Detection (Color)")]
[ExecuteInEditMode]
public class EdgeDetectEffect : ImageEffectBase
{
	// 0x82d0
	public float threshold = 0.2f;

	// 0x831c
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat("_Treshold", threshold * threshold);
		Graphics.Blit(source, destination, base.material);
	}
}
