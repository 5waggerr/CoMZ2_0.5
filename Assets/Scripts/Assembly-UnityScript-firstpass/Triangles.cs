using System;
using UnityEngine;

[Serializable]
public class Triangles : MonoBehaviour
{
	[NonSerialized]
	public static Mesh[] meshes;

	[NonSerialized]
	public static int currentTris;

	// 0x324178
	public static bool HasMeshes()
	{
		if (meshes == null)
		{
			return false;
		}
		for (int i = 0; i < meshes.Length; i++)
		{
			if (null == meshes[i])
			{
				return false;
			}
		}
		return true;
	}

	// 0x324240
	public static void Cleanup()
	{
		if (meshes == null)
		{
			return;
		}
		for (int i = 0; i < meshes.Length; i++)
		{
			if (null != meshes[i])
			{
				UnityEngine.Object.DestroyImmediate(meshes[i]);
				meshes[i] = null;
			}
		}
		meshes = null;
	}

	// 0x324348
	public static Mesh[] GetMeshes(int totalWidth, int totalHeight)
	{
		if (HasMeshes() && currentTris == totalHeight * totalWidth)
		{
			return meshes;
		}
		int num = totalHeight * totalWidth;
		currentTris = num;
		int num2 = Mathf.CeilToInt(((float)num * 1f) / ((float)21666 * 1f));
		meshes = new Mesh[num2];
		int num3 = 0;
		for (int i = 0; i < num; i += 21666)
		{
			int triCount = Mathf.FloorToInt(Mathf.Clamp(num - i, 0, 21666));
			meshes[num3] = GetMesh(triCount, i, totalWidth, totalHeight);
			num3++;
		}
		return meshes;
	}

	// 0x324520
	public static Mesh GetMesh(int triCount, int triOffset, int totalWidth, int totalHeight)
	{
		Mesh mesh = new Mesh();
		mesh.hideFlags = HideFlags.DontSave;
		Vector3[] array = new Vector3[triCount * 3];
		Vector2[] array2 = new Vector2[triCount * 3];
		Vector2[] array3 = new Vector2[triCount * 3];
		int[] array4 = new int[triCount * 3];
		for (int i = 0; i < triCount; i++)
		{
			int num = i * 3;
			int num2 = triOffset + i;
			float num3 = Mathf.Floor(num2 % totalWidth) / (float)totalWidth;
			float num4 = Mathf.Floor(num2 / totalWidth) / (float)totalHeight;
			Vector3 vector = new Vector3(num3 * 2f - 1f, num4 * 2f - 1f, 1f);
			array[num] = vector;
			array[num + 1] = vector;
			array[num + 2] = vector;
			array2[num] = new Vector2(0f, 0f);
			array2[num + 1] = new Vector2(1f, 0f);
			array2[num + 2] = new Vector2(0f, 1f);
			array3[num] = new Vector2(num3, num4);
			array3[num + 1] = new Vector2(num3, num4);
			array3[num + 2] = new Vector2(num3, num4);
			array4[num] = num;
			array4[num + 1] = num + 1;
			array4[num + 2] = num + 2;
		}
		mesh.vertices = array;
		mesh.triangles = array4;
		mesh.uv = array2;
		mesh.uv2 = array3;
		return mesh;
	}

	// 0x324cd0
	public virtual void Main()
	{
	}
}
