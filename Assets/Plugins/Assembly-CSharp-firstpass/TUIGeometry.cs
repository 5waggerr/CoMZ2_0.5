using System.Collections.Generic;
using UnityEngine;

public class TUIGeometry
{
	// 0x2a040
	protected List<Vector3> vertices = new List<Vector3>();

	protected List<int> triangles = new List<int>();

	protected List<Vector2> uv = new List<Vector2>();

	protected List<Color> colors = new List<Color>();

	protected Bounds bounds;

	public Bounds Bounds
	{
		// 0x2a12c
		get
		{
			return bounds;
		}
	}

	public List<Vector3> Vertices
	{
		// 0x2a180
		get
		{
			return vertices;
		}
	}

	public List<int> Triangles
	{
		// 0x2a1b4
		get
		{
			return triangles;
		}
	}

	public List<Vector2> Uv
	{
		// 0x2a1e8
		get
		{
			return uv;
		}
	}

	public List<Color> Colors
	{
		// 0x2a21c
		get
		{
			return colors;
		}
	}

	// 0x2a250
	public void RecalculateBounds()
	{
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		if (vertices.Count > 0)
		{
			zero = vertices[0];
			zero2 = vertices[0];
			foreach (Vector3 vertex in vertices)
			{
				if (vertex.x < zero.x)
				{
					zero.x = vertex.x;
				}
				else if (vertex.x > zero2.x)
				{
					zero2.x = vertex.x;
				}
				if (vertex.y < zero.y)
				{
					zero.y = vertex.y;
				}
				else if (vertex.y > zero2.y)
				{
					zero2.y = vertex.y;
				}
				if (vertex.z < zero.z)
				{
					zero.z = vertex.z;
				}
				else if (vertex.z > zero2.z)
				{
					zero2.z = vertex.z;
				}
			}
		}
		bounds.SetMinMax(zero, zero2);
	}

	// 0x2a570
	public void ReadIn(List<Vector3> vertices, List<int> triangles, List<Vector2> uv, List<Color> colors)
	{
		this.vertices.AddRange(vertices);
		this.triangles.AddRange(triangles);
		this.uv.AddRange(uv);
		this.colors.AddRange(colors);
	}

	// 0x2a600
	public void ReReadIn(List<Vector3> vertices, List<int> triangles, List<Vector2> uv, List<Color> colors)
	{
		Clear();
		ReadIn(vertices, triangles, uv, colors);
	}

	// 0x2a664
	public void WriteOut(List<Vector3> vertices, List<int> triangles, List<Vector2> uv, List<Color> colors)
	{
		vertices.AddRange(this.vertices);
		triangles.AddRange(this.triangles);
		uv.AddRange(this.uv);
		colors.AddRange(this.colors);
	}

	// 0x2a6e8
	public void TRS(Matrix4x4 trs)
	{
		if (!trs.isIdentity)
		{
			for (int i = 0; i < vertices.Count; i++)
			{
				vertices[i] = trs.MultiplyPoint3x4(vertices[i]);
			}
			RecalculateBounds();
		}
	}

	// 0x2a7f0
	public void Clear()
	{
		vertices.Clear();
		triangles.Clear();
		uv.Clear();
		colors.Clear();
	}
}
