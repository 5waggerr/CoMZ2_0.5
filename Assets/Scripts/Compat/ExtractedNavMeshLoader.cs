using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class ExtractedNavMeshLoader
{
	private const int MagicNvm1 = 0x314D564E;

	private static NavMeshDataInstance s_navMeshInstance;

	private static NavMeshData s_navMeshData;

	private static readonly List<NavMeshLinkInstance> s_linkInstances = new List<NavMeshLinkInstance>();

	private static string s_loadedScene;

	private static bool s_hooked;

	public static void EnsureNavMeshLoaded()
	{
		if (!s_hooked)
		{
			SceneManager.sceneUnloaded += OnSceneUnloaded;
			s_hooked = true;
		}
		string sceneName = SceneManager.GetActiveScene().name;
		if (s_loadedScene == sceneName && s_navMeshInstance.valid)
		{
			return;
		}
		if (NavMesh.CalculateTriangulation().vertices.Length > 0)
		{
			return;
		}
		Clear();
		TextAsset asset = Resources.Load<TextAsset>("ExtractedNavMesh/" + sceneName);
		if (asset == null)
		{
			return;
		}
		byte[] bytes = asset.bytes;
		using (MemoryStream ms = new MemoryStream(bytes))
		using (BinaryReader br = new BinaryReader(ms))
		{
			int magic = br.ReadInt32();
			if (magic != MagicNvm1)
			{
				Debug.LogError("Invalid NavMesh data: " + sceneName);
				return;
			}
			Vector3 bmin = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
			Vector3 bmax = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
			float walkableHeight = br.ReadSingle();
			float walkableRadius = br.ReadSingle();
			float walkableClimb = br.ReadSingle();
			int vertCount = br.ReadInt32();
			Vector3[] verts = new Vector3[vertCount];
			for (int i = 0; i < vertCount; i++)
			{
				verts[i] = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
			}
			int triCount = br.ReadInt32();
			int[] tris = new int[triCount * 3];
			for (int j = 0; j < tris.Length; j++)
			{
				tris[j] = br.ReadInt32();
			}
			int linkCount = br.ReadInt32();
			Vector3[] linkStarts = new Vector3[linkCount];
			Vector3[] linkEnds = new Vector3[linkCount];
			for (int k = 0; k < linkCount; k++)
			{
				linkStarts[k] = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
				linkEnds[k] = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
			}
			Mesh mesh = new Mesh();
			mesh.name = "ExtractedNavMesh_" + sceneName;
			mesh.indexFormat = ((verts.Length > 65535) ? IndexFormat.UInt32 : IndexFormat.UInt16);
			mesh.vertices = verts;
			mesh.triangles = tris;
			mesh.RecalculateNormals();
			mesh.RecalculateBounds();

			List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>(1);
			NavMeshBuildSource src = new NavMeshBuildSource
			{
				shape = NavMeshBuildSourceShape.Mesh,
				sourceObject = mesh,
				transform = Matrix4x4.identity,
				area = 0
			};
			sources.Add(src);

			NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0);
			settings.agentRadius = 0.02f;
			settings.agentHeight = 0.5f;
			settings.agentSlope = 60f;
			settings.agentClimb = 0.5f;
			settings.overrideVoxelSize = true;
			settings.voxelSize = 0.1f;
			settings.overrideTileSize = true;
			settings.tileSize = 256;
			settings.minRegionArea = 0.1f;

			Bounds bounds = new Bounds((bmin + bmax) * 0.5f, (bmax - bmin) + Vector3.one * 5f);
			s_navMeshData = NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
			if (s_navMeshData != null)
			{
				s_navMeshInstance = NavMesh.AddNavMeshData(s_navMeshData);
				s_loadedScene = sceneName;
			}
			for (int l = 0; l < linkCount; l++)
			{
				NavMeshLinkData linkData = new NavMeshLinkData
				{
					startPosition = linkStarts[l],
					endPosition = linkEnds[l],
					width = 1f,
					costModifier = -1f,
					bidirectional = false,
					area = 0,
					agentTypeID = 0
				};
				s_linkInstances.Add(NavMesh.AddLink(linkData));
			}
			Object.Destroy(mesh);
		}
	}

	private static void OnSceneUnloaded(Scene scene)
	{
		Clear();
	}

	public static void Clear()
	{
		for (int i = 0; i < s_linkInstances.Count; i++)
		{
			if (s_linkInstances[i].valid)
			{
				s_linkInstances[i].Remove();
			}
		}
		s_linkInstances.Clear();
		if (s_navMeshInstance.valid)
		{
			s_navMeshInstance.Remove();
		}
		if (s_navMeshData != null)
		{
			Object.Destroy(s_navMeshData);
			s_navMeshData = null;
		}
		s_loadedScene = null;
	}
}
