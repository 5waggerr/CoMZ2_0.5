using System;
using UnityEngine;

[Serializable]
[AddComponentMenu("Image Effects/Bloom (4.0, HDR, Lens Flares)")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class Bloom : PostEffectsBase
{
	[Serializable]
	public enum LensFlareStyle
	{
		Ghosting = 0,
		Anamorphic = 1,
		Combined = 2
	}

	[Serializable]
	public enum TweakMode
	{
		Basic = 0,
		Complex = 1
	}

	[Serializable]
	public enum HDRBloomMode
	{
		Auto = 0,
		On = 1,
		Off = 2
	}

	[Serializable]
	public enum BloomScreenBlendMode
	{
		Screen = 0,
		Add = 1
	}

	[Serializable]
	public enum BloomQuality
	{
		Cheap = 0,
		High = 1
	}

	public TweakMode tweakMode;

	public BloomScreenBlendMode screenBlendMode = BloomScreenBlendMode.Add;

	public HDRBloomMode hdr;

	private bool doHdr;

	public float sepBlurSpread = 2.5f;

	public BloomQuality quality = BloomQuality.High;

	public float bloomIntensity = 0.5f;

	public float bloomThreshhold = 0.5f;

	public Color bloomThreshholdColor = Color.white;

	public int bloomBlurIterations = 2;

	public int hollywoodFlareBlurIterations = 2;

	public float flareRotation;

	public LensFlareStyle lensflareMode = LensFlareStyle.Anamorphic;

	public float hollyStretchWidth = 2.5f;

	public float lensflareIntensity;

	public float lensflareThreshhold = 0.3f;

	public float lensFlareSaturation = 0.75f;

	public Color flareColorA = new Color(0.4f, 0.4f, 0.8f, 0.75f);

	public Color flareColorB = new Color(0.4f, 0.8f, 0.8f, 0.75f);

	public Color flareColorC = new Color(0.8f, 0.4f, 0.8f, 0.75f);

	public Color flareColorD = new Color(0.8f, 0.4f, 0f, 0.75f);

	public float blurWidth = 1f;

	public Texture2D lensFlareVignetteMask;

	public Shader lensFlareShader;

	private Material lensFlareMaterial;

	public Shader screenBlendShader;

	private Material screenBlend;

	public Shader blurAndFlaresShader;

	private Material blurAndFlaresMaterial;

	public Shader brightPassFilterShader;

	private Material brightPassFilterMaterial;

	// 0x30ad54

	// 0x30b1ec
	public override bool CheckResources()
	{
		CheckSupport(false);
		screenBlend = CheckShaderAndCreateMaterial(screenBlendShader, screenBlend);
		lensFlareMaterial = CheckShaderAndCreateMaterial(lensFlareShader, lensFlareMaterial);
		blurAndFlaresMaterial = CheckShaderAndCreateMaterial(blurAndFlaresShader, blurAndFlaresMaterial);
		brightPassFilterMaterial = CheckShaderAndCreateMaterial(brightPassFilterShader, brightPassFilterMaterial);
		if (!isSupported)
		{
			ReportAutoDisable();
		}
		return isSupported;
	}

	// 0x30b2bc
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!CheckResources())
		{
			Graphics.Blit(source, destination);
			return;
		}
		doHdr = false;
		if (hdr == HDRBloomMode.Auto)
		{
			doHdr = source.format == RenderTextureFormat.ARGBHalf && GetComponent<Camera>().allowHDR;
		}
		else
		{
			doHdr = hdr == HDRBloomMode.On;
		}
		doHdr = doHdr && supportHDRTextures;
		BloomScreenBlendMode pass = screenBlendMode;
		if (doHdr)
		{
			pass = BloomScreenBlendMode.Add;
		}
		RenderTextureFormat format = ((!doHdr) ? RenderTextureFormat.Default : RenderTextureFormat.ARGBHalf);
		RenderTexture temporary = RenderTexture.GetTemporary(source.width / 2, source.height / 2, 0, format);
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0, format);
		RenderTexture temporary3 = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0, format);
		RenderTexture temporary4 = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0, format);
		float num = 1f * (float)source.width / (1f * (float)source.height);
		float num2 = 0.001953125f;
		if (quality < BloomQuality.High)
		{
			Graphics.Blit(source, temporary);
			Graphics.Blit(temporary, temporary2, screenBlend, 6);
		}
		else
		{
			Graphics.Blit(source, temporary, screenBlend, 2);
			Graphics.Blit(temporary, temporary3, screenBlend, 2);
			Graphics.Blit(temporary3, temporary2, screenBlend, 6);
		}
		BrightFilter(bloomThreshhold * bloomThreshholdColor, temporary2, temporary3);
		if (bloomBlurIterations < 1)
		{
			bloomBlurIterations = 1;
		}
		else if (bloomBlurIterations > 10)
		{
			bloomBlurIterations = 10;
		}
		for (int i = 0; i < bloomBlurIterations; i++)
		{
			float num3 = (1f + (float)i * 0.25f) * sepBlurSpread;
			blurAndFlaresMaterial.SetVector("_Offsets", new Vector4(0f, num3 * num2, 0f, 0f));
			Graphics.Blit(temporary3, temporary4, blurAndFlaresMaterial, 4);
			if (quality < BloomQuality.High)
			{
				blurAndFlaresMaterial.SetVector("_Offsets", new Vector4(num3 / num * num2, 0f, 0f, 0f));
				Graphics.Blit(temporary4, temporary3, blurAndFlaresMaterial, 4);
			}
			else
			{
				blurAndFlaresMaterial.SetVector("_Offsets", new Vector4(num3 / num * num2, 0f, 0f, 0f));
				Graphics.Blit(temporary4, temporary3, blurAndFlaresMaterial, 4);
				if (i == 0)
				{
					Graphics.Blit(temporary3, temporary2);
				}
				else
				{
					Graphics.Blit(temporary3, temporary2, screenBlend, 10);
				}
			}
		}
		if (quality > BloomQuality.Cheap)
		{
			Graphics.Blit(temporary2, temporary3, screenBlend, 6);
		}
		if (lensflareIntensity > 1.1754944e-38f)
		{
			if (lensflareMode == LensFlareStyle.Ghosting)
			{
				BrightFilter(lensflareThreshhold, temporary3, temporary4);
				if (quality > BloomQuality.Cheap)
				{
					blurAndFlaresMaterial.SetVector("_Offsets", new Vector4(0f, 1.5f / (1f * (float)temporary2.height), 0f, 0f));
					Graphics.Blit(temporary4, temporary2, blurAndFlaresMaterial, 4);
					blurAndFlaresMaterial.SetVector("_Offsets", new Vector4(1.5f / (1f * (float)temporary2.width), 0f, 0f, 0f));
					Graphics.Blit(temporary2, temporary4, blurAndFlaresMaterial, 4);
				}
				Vignette(0.975f, temporary4, temporary4);
				BlendFlares(temporary4, temporary3);
			}
			else
			{
				float num4 = 1f * Mathf.Cos(flareRotation);
				float num5 = 1f * Mathf.Sin(flareRotation);
				float num6 = hollyStretchWidth * 1f / num * num2;
				blurAndFlaresMaterial.SetVector("_Offsets", new Vector4(num4, num5, 0f, 0f));
				blurAndFlaresMaterial.SetVector("_Threshhold", new Vector4(lensflareThreshhold, 1f, 0f, 0f));
				blurAndFlaresMaterial.SetVector("_TintColor", new Vector4(flareColorA.r, flareColorA.g, flareColorA.b, flareColorA.a) * flareColorA.a * lensflareIntensity);
				blurAndFlaresMaterial.SetFloat("_Saturation", lensFlareSaturation);
				Graphics.Blit(temporary4, temporary2, blurAndFlaresMaterial, 2);
				Graphics.Blit(temporary2, temporary4, blurAndFlaresMaterial, 3);
				blurAndFlaresMaterial.SetVector("_Offsets", new Vector4(num4 * num6, num5 * num6, 0f, 0f));
				blurAndFlaresMaterial.SetFloat("_StretchWidth", hollyStretchWidth);
				Graphics.Blit(temporary4, temporary2, blurAndFlaresMaterial, 1);
				blurAndFlaresMaterial.SetFloat("_StretchWidth", hollyStretchWidth * 2f);
				Graphics.Blit(temporary2, temporary4, blurAndFlaresMaterial, 1);
				blurAndFlaresMaterial.SetFloat("_StretchWidth", hollyStretchWidth * 4f);
				Graphics.Blit(temporary4, temporary2, blurAndFlaresMaterial, 1);
				for (int i = 0; i < hollywoodFlareBlurIterations; i++)
				{
					num6 = hollyStretchWidth * 2f / num * num2;
					blurAndFlaresMaterial.SetVector("_Offsets", new Vector4(num6 * num4, num6 * num5, 0f, 0f));
					Graphics.Blit(temporary2, temporary4, blurAndFlaresMaterial, 4);
					blurAndFlaresMaterial.SetVector("_Offsets", new Vector4(num6 * num4, num6 * num5, 0f, 0f));
					Graphics.Blit(temporary4, temporary2, blurAndFlaresMaterial, 4);
				}
				if (lensflareMode == LensFlareStyle.Anamorphic)
				{
					AddTo(1f, temporary2, temporary3);
				}
				else
				{
					Vignette(1f, temporary2, temporary4);
					BlendFlares(temporary4, temporary2);
					AddTo(1f, temporary2, temporary3);
				}
			}
		}
		screenBlend.SetFloat("_Intensity", bloomIntensity);
		screenBlend.SetTexture("_ColorBuffer", source);
		if (quality < BloomQuality.High)
		{
			Graphics.Blit(temporary3, destination, screenBlend, (int)pass);
		}
		else
		{
			Graphics.Blit(temporary3, temporary);
			Graphics.Blit(temporary, destination, screenBlend, (int)pass);
		}
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
		RenderTexture.ReleaseTemporary(temporary3);
		RenderTexture.ReleaseTemporary(temporary4);
	}

	// 0x30c95c
	private void AddTo(float intensity_, RenderTexture from, RenderTexture to)
	{
		screenBlend.SetFloat("_Intensity", intensity_);
		Graphics.Blit(from, to, screenBlend, 9);
	}

	// 0x30c9e4
	private void BlendFlares(RenderTexture from, RenderTexture to)
	{
		lensFlareMaterial.SetVector("colorA", new Vector4(flareColorA.r, flareColorA.g, flareColorA.b, flareColorA.a) * lensflareIntensity);
		lensFlareMaterial.SetVector("colorB", new Vector4(flareColorB.r, flareColorB.g, flareColorB.b, flareColorB.a) * lensflareIntensity);
		lensFlareMaterial.SetVector("colorC", new Vector4(flareColorC.r, flareColorC.g, flareColorC.b, flareColorC.a) * lensflareIntensity);
		lensFlareMaterial.SetVector("colorD", new Vector4(flareColorD.r, flareColorD.g, flareColorD.b, flareColorD.a) * lensflareIntensity);
		Graphics.Blit(from, to, lensFlareMaterial);
	}

	// 0x30cea8
	private void BrightFilter(float thresh, RenderTexture from, RenderTexture to)
	{
		brightPassFilterMaterial.SetVector("_Threshhold", new Vector4(thresh, thresh, thresh, thresh));
		Graphics.Blit(from, to, brightPassFilterMaterial, 0);
	}

	// 0x30cfe0
	private void BrightFilter(Color threshColor, RenderTexture from, RenderTexture to)
	{
		brightPassFilterMaterial.SetVector("_Threshhold", threshColor);
		Graphics.Blit(from, to, brightPassFilterMaterial, 1);
	}

	// 0x30d0b8
	private void Vignette(float amount, RenderTexture from, RenderTexture to)
	{
		if ((bool)lensFlareVignetteMask)
		{
			screenBlend.SetTexture("_ColorBuffer", lensFlareVignetteMask);
			Graphics.Blit((!(from == to)) ? from : null, to, screenBlend, (!(from == to)) ? 3 : 7);
		}
		else if (from != to)
		{
			Graphics.Blit(from, to);
		}
	}

	// 0x30d1b8
	public override void Main()
	{
	}
}
