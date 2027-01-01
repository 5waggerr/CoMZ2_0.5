using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter))]
public class TUIDrawSprite : MonoBehaviour
{
	public enum Clipping
	{
		None = 0,
		HardClip = 1
	}

	public Material material;

	public Clipping clippingType;

	public TUIRect clippingRect;

	protected MeshFilter meshFilter;

	protected MeshRenderer meshRenderer;

	// 0x27a40
	private Bounds bounds;

	private bool isDirty = true;

	// 0x27a9c
	public Bounds Bounds
	{
		get
		{
			RecalculateBounds();
			return bounds;
		}
	}

	// 0x27af8
	public void Draw(List<Vector3> vertices, List<int> triangles, List<Vector2> uv)
	{
		Initialize();
		meshFilter.sharedMesh.Clear();
		meshFilter.sharedMesh.vertices = vertices.ToArray();
		meshFilter.sharedMesh.triangles = triangles.ToArray();
		meshFilter.sharedMesh.uv = uv.ToArray();
		isDirty = true;
	}

	// 0x27bf8
	public void Draw(List<Vector3> vertices, List<int> triangles, List<Vector2> uv, List<Color> colors)
	{
		Draw(vertices, triangles, uv);
		meshFilter.sharedMesh.colors = colors.ToArray();
	}

	// 0x27c80
	public void SetColorBK(Color color)
	{
		if (Application.isPlaying && null != meshRenderer)
		{
			meshRenderer.material.SetColor("_ColorB", color);
		}
	}

	// 0x27d38
	private void Initialize()
	{
		if (null == meshFilter)
		{
			meshFilter = GetComponent<MeshFilter>();
			meshFilter.sharedMesh = new Mesh();
		}
		if (null == meshRenderer)
		{
			meshRenderer = GetComponent<MeshRenderer>();
			if (null == meshRenderer.sharedMaterial || material != meshRenderer.sharedMaterial)
			{
				meshRenderer.sharedMaterial = material;
			}
		}
		SwitchShader();
	}

	// 0x27e60
	private void RecalculateBounds()
	{
		if (null != meshFilter && null != meshFilter.sharedMesh && isDirty)
		{
			meshFilter.sharedMesh.RecalculateBounds();
			bounds = meshFilter.sharedMesh.bounds;
			isDirty = false;
		}
	}

	// 0x27f28
	private void OnDestroy()
	{
		if (null != meshFilter && null != meshFilter.sharedMesh)
		{
			Object.DestroyImmediate(meshFilter.sharedMesh);
		}
	}

	// 0x27fa0
	private void Update()
	{
		SetClippingRect();
	}

	// 0x27fd4
	private Shader SwitchClipShader()
	{
		if (clippingType == Clipping.HardClip)
		{
			return Shader.Find("Unlit/Transparent Colored TwoTexture Vertex Color(HardClip)");
		}
		return Shader.Find("TUI/SpriteVC_2T");
	}

	// 0x2803c
	private void SwitchShader()
	{
		if (Application.isPlaying && null != meshRenderer.material)
		{
			meshRenderer.material.shader = SwitchClipShader();
		}
	}

	// 0x280c8
	public void SetClippingRect()
	{
		if (clippingType != Clipping.None && null != meshRenderer && null != clippingRect)
		{
			if (Application.isPlaying && null != meshRenderer.material)
			{
				meshRenderer.material.SetVector("_Rect", clippingRect.GetRectViewPort());
			}
			else
			{
				meshRenderer.sharedMaterial.SetVector("_Rect", clippingRect.GetRectViewPort());
			}
		}
	}
}
