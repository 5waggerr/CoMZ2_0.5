using System;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PostEffectsBase : MonoBehaviour
{
	// 0x31d844
	protected bool supportHDRTextures = true;

	protected bool supportDX11;

	protected bool isSupported = true;

	// 0x31d888
	public virtual Material CheckShaderAndCreateMaterial(Shader s, Material m2Create)
	{
		if (!s)
		{
			Debug.Log("Missing shader in " + ToString());
			enabled = false;
			return null;
		}
		if (s.isSupported && (bool)m2Create && m2Create.shader == s)
		{
			return m2Create;
		}
		if (!s.isSupported)
		{
			NotSupported();
			Debug.Log("The shader " + s.ToString() + " on effect " + ToString() + " is not supported on this platform!");
			return null;
		}
		m2Create = new Material(s);
		m2Create.hideFlags = HideFlags.DontSave;
		if ((bool)m2Create)
		{
			return m2Create;
		}
		return null;
	}

	// 0x31da64
	public virtual Material CreateMaterial(Shader s, Material m2Create)
	{
		if (!s)
		{
			Debug.Log("Missing shader in " + ToString());
			return null;
		}
		if ((bool)m2Create && m2Create.shader == s && s.isSupported)
		{
			return m2Create;
		}
		if (!s.isSupported)
		{
			return null;
		}
		m2Create = new Material(s);
		m2Create.hideFlags = HideFlags.DontSave;
		if ((bool)m2Create)
		{
			return m2Create;
		}
		return null;
	}

	// 0x31dba8
	public virtual void OnEnable()
	{
		isSupported = true;
	}

	// 0x31dbe0
	public virtual bool CheckSupport()
	{
		return CheckSupport(false);
	}

	// 0x31dc24
	public virtual bool CheckResources()
	{
		Debug.LogWarning("CheckResources () for " + ToString() + " should be overwritten.");
		return isSupported;
	}

	// 0x31dc9c
	public virtual void Start()
	{
		CheckResources();
	}

	// 0x31dcdc
	public virtual bool CheckSupport(bool needDepth)
	{
		isSupported = true;
		supportHDRTextures = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf);
		supportDX11 = SystemInfo.graphicsShaderLevel >= 50 && SystemInfo.supportsComputeShaders;
		if (!SystemInfo.supportsImageEffects || !SystemInfo.supportsRenderTextures)
		{
			NotSupported();
			return false;
		}
		if (needDepth && !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth))
		{
			NotSupported();
			return false;
		}
		if (needDepth)
		{
			GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth;
		}
		return true;
	}

	// 0x31de14
	public virtual bool CheckSupport(bool needDepth, bool needHdr)
	{
		if (!CheckSupport(needDepth))
		{
			return false;
		}
		if (needHdr && !supportHDRTextures)
		{
			NotSupported();
			return false;
		}
		return true;
	}

	// 0x31dea4
	public virtual bool Dx11Support()
	{
		return supportDX11;
	}

	// 0x31ded8
	public virtual void ReportAutoDisable()
	{
		Debug.LogWarning("The image effect " + ToString() + " has been disabled as it's not supported on the current platform.");
	}

	// 0x31df50
	public virtual bool CheckShader(Shader s)
	{
		Debug.Log("The shader " + s.ToString() + " on effect " + ToString() + " is not part of the Unity 3.2+ effects suite anymore. For best performance and quality, please ensure you are using the latest Standard Assets Image Effects (Pro only) package.");
		if (!s.isSupported)
		{
			NotSupported();
		}
		return false;
	}

	// 0x31e030
	public virtual void NotSupported()
	{
		enabled = false;
		isSupported = false;
	}

	// 0x31e074
	public virtual void DrawBorder(RenderTexture dest, Material material)
	{
		RenderTexture.active = dest;
		bool flag = true;
		GL.PushMatrix();
		GL.LoadOrtho();
		for (int i = 0; i < material.passCount; i++)
		{
			material.SetPass(i);
			float y;
			float y2;
			if (flag)
			{
				y = 1f;
				y2 = 0f;
			}
			else
			{
				y = 0f;
				y2 = 1f;
			}
			float x = 0f;
			float x2 = 0f + 1f / ((float)dest.width * 1f);
			float y3 = 0f;
			GL.Begin(7);
			GL.TexCoord2(0f, y);
			GL.Vertex3(x, y3, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x2, y3, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(x2, 1f, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(x, 1f, 0.1f);
			float x3 = 1f - 1f / ((float)dest.width * 1f);
			float y4 = 0f;
			GL.TexCoord2(0f, y);
			GL.Vertex3(x3, y4, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(1f, y4, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(1f, 1f, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(x3, 1f, 0.1f);
			float y5 = 0f + 1f / ((float)dest.height * 1f);
			GL.TexCoord2(0f, y);
			GL.Vertex3(0f, 0f, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(1f, 0f, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(1f, y5, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(0f, y5, 0.1f);
			float y6 = 1f - 1f / ((float)dest.height * 1f);
			GL.TexCoord2(0f, y);
			GL.Vertex3(0f, y6, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(1f, y6, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(1f, 1f, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(0f, 1f, 0.1f);
			GL.End();
		}
		GL.PopMatrix();
	}

	// 0x31ecc0
	public virtual void Main()
	{
	}
}
