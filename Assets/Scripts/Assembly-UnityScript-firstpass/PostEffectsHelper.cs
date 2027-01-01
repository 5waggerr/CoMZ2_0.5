using System;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PostEffectsHelper : MonoBehaviour
{
	// 0x31ed20
	public virtual void Start()
	{
	}

	// 0x31ed4c
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Debug.Log("OnRenderImage in Helper called ...");
	}

	// 0x31ed94
	public static void DrawLowLevelPlaneAlignedWithCamera(float dist, RenderTexture source, RenderTexture dest, Material material, Camera cameraForProjectionMatrix)
	{
		bool flag = true;
		RenderTexture.active = dest;
		material.SetTexture("_MainTex", source);
		GL.PushMatrix();
		GL.LoadIdentity();
		GL.LoadProjectionMatrix(cameraForProjectionMatrix.projectionMatrix);
		float f = cameraForProjectionMatrix.fieldOfView * 0.5f * 0.017453292f;
		float num = Mathf.Cos(f) / Mathf.Sin(f);
		float aspect = cameraForProjectionMatrix.aspect;
		float x = aspect / (0f - num);
		float x2 = aspect / num;
		float y = 1f / (0f - num);
		float y2 = 1f / num;
		float num2 = 1f;
		x *= dist * num2;
		x2 *= dist * num2;
		y *= dist * num2;
		y2 *= dist * num2;
		float z = 0f - dist;
		for (int i = 0; i < material.passCount; i++)
		{
			material.SetPass(i);
			GL.Begin(7);
			float y3;
			float y4;
			if (flag)
			{
				y3 = 1f;
				y4 = 0f;
			}
			else
			{
				y3 = 0f;
				y4 = 1f;
			}
			GL.TexCoord2(0f, y3);
			GL.Vertex3(x, y, z);
			GL.TexCoord2(1f, y3);
			GL.Vertex3(x2, y, z);
			GL.TexCoord2(1f, y4);
			GL.Vertex3(x2, y2, z);
			GL.TexCoord2(0f, y4);
			GL.Vertex3(x, y2, z);
			GL.End();
		}
		GL.PopMatrix();
	}

	// 0x31f354
	public static void DrawBorder(RenderTexture dest, Material material)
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

	// 0x31ff9c
	public static void DrawLowLevelQuad(float x1, float x2, float y1, float y2, RenderTexture source, RenderTexture dest, Material material)
	{
		RenderTexture.active = dest;
		material.SetTexture("_MainTex", source);
		bool flag = true;
		GL.PushMatrix();
		GL.LoadOrtho();
		for (int i = 0; i < material.passCount; i++)
		{
			material.SetPass(i);
			GL.Begin(7);
			float y;
			float y3;
			if (flag)
			{
				y = 1f;
				y3 = 0f;
			}
			else
			{
				y = 0f;
				y3 = 1f;
			}
			GL.TexCoord2(0f, y);
			GL.Vertex3(x1, y1, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x2, y1, 0.1f);
			GL.TexCoord2(1f, y3);
			GL.Vertex3(x2, y2, 0.1f);
			GL.TexCoord2(0f, y3);
			GL.Vertex3(x1, y2, 0.1f);
			GL.End();
		}
		GL.PopMatrix();
	}

	// 0x3202fc
	public virtual void Main()
	{
	}
}
