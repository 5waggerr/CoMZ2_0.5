using System;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Edge Detection (Geometry)")]
public class EdgeDetectEffectNormals : PostEffectsBase
{
	// 0x31a834
	public EdgeDetectMode mode = EdgeDetectMode.SobelDepthThin;

	public float sensitivityDepth = 1f;

	public float sensitivityNormals = 1f;

	public float edgeExp = 1f;

	public float sampleDist = 1f;

	public float edgesOnly;

	public Color edgesOnlyBgColor = Color.white;

	public Shader edgeDetectShader;

	private Material edgeDetectMaterial;

	private EdgeDetectMode oldMode = EdgeDetectMode.SobelDepthThin;

	// 0x31a904
	public override bool CheckResources()
	{
		CheckSupport(true);
		edgeDetectMaterial = CheckShaderAndCreateMaterial(edgeDetectShader, edgeDetectMaterial);
		if (mode != oldMode)
		{
			SetCameraFlag();
		}
		oldMode = mode;
		if (!isSupported)
		{
			ReportAutoDisable();
		}
		return isSupported;
	}

	// 0x31a9a8
	public override void Start()
	{
		oldMode = mode;
	}

	// 0x31a9e0
	public virtual void SetCameraFlag()
	{
		if (mode < EdgeDetectMode.SobelDepth)
		{
			GetComponent<Camera>().depthTextureMode |= DepthTextureMode.DepthNormals;
		}
		else
		{
			GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth;
		}
	}

	// 0x31aa94
	public override void OnEnable()
	{
		SetCameraFlag();
	}

	// 0x31aad4
	[ImageEffectOpaque]
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!CheckResources())
		{
			Graphics.Blit(source, destination);
			return;
		}
		Vector2 vector = new Vector2(sensitivityDepth, sensitivityNormals);
		edgeDetectMaterial.SetVector("_Sensitivity", new Vector4(vector.x, vector.y, 1f, vector.y));
		edgeDetectMaterial.SetFloat("_BgFade", edgesOnly);
		edgeDetectMaterial.SetFloat("_SampleDistance", sampleDist);
		edgeDetectMaterial.SetVector("_BgColor", edgesOnlyBgColor);
		edgeDetectMaterial.SetFloat("_Exponent", edgeExp);
		Graphics.Blit(source, destination, edgeDetectMaterial, (int)mode);
	}

	// 0x31adcc
	public override void Main()
	{
	}
}
