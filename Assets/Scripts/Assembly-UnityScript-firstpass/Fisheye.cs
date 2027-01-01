using System;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Fisheye")]
public class Fisheye : PostEffectsBase
{
	// 0x31adf8
	public float strengthX = 0.05f;

	public float strengthY = 0.05f;

	public Shader fishEyeShader;

	private Material fisheyeMaterial;

	// 0x31ae5c
	public override bool CheckResources()
	{
		CheckSupport(false);
		fisheyeMaterial = CheckShaderAndCreateMaterial(fishEyeShader, fisheyeMaterial);
		if (!isSupported)
		{
			ReportAutoDisable();
		}
		return isSupported;
	}

	// 0x31aed8
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!CheckResources())
		{
			Graphics.Blit(source, destination);
			return;
		}
		float num = 5f / 32f;
		float num2 = (float)((double)(float)source.width * 1.0 / ((double)(float)source.height * 1.0));
		fisheyeMaterial.SetVector("intensity", new Vector4(strengthX * num2 * num, strengthY * num, strengthX * num2 * num, strengthY * num));
		Graphics.Blit(source, destination, fisheyeMaterial);
	}

	// 0x31b100
	public override void Main()
	{
	}
}
