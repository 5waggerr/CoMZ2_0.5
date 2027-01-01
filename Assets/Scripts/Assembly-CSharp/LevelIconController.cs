using UnityEngine;

public class LevelIconController : MonoBehaviour
{
	private UIMisnData m_misnData;

	public Camera m_TUI_Camera;

	public Camera mainCamera;

	public Transform startPos;

	private Vector3 sP;

	private Vector3 sP1;

	private Vector3 eP;

	private Vector3 eP1;

	public GameObject m_goMesh;

	// 0x155194
	private float m_deltaDist = 3f;

	private int m_deltaBX;

	private int m_deltaBY;

	public MeshFilter meshFilter;

	public MeshRenderer meshRenderer;

	public UIMisnData MisnData
	{
		// 0x1551e0
		get
		{
			return m_misnData;
		}
		// 0x155214
		set
		{
			m_misnData = value;
		}
	}

	// 0x155250
	private void Start()
	{
		eP = transform.position;
	}

	// 0x1552b8
	private void Update()
	{
		Vector3 vector = mainCamera.WorldToScreenPoint(startPos.position);
		Vector3 vector2 = m_TUI_Camera.WorldToScreenPoint(eP);
		vector.z = vector2.z;
		Vector3 vector3 = vector - vector2;
		if (TUI.IsRetina())
		{
			vector3 *= 0.5f;
		}
		sP = eP + vector3;
		float f = Mathf.Abs(sP.y - eP.y) / Mathf.Abs(sP.x - eP.x);
		float f2 = Mathf.Atan(f);
		if (sP.x > eP.x && sP.y > eP.y)
		{
			m_deltaBX = 1;
			m_deltaBY = -1;
		}
		else if (sP.x > eP.x && sP.y < eP.y)
		{
			m_deltaBX = -1;
			m_deltaBY = -1;
		}
		else if (sP.x < eP.x && sP.y < eP.y)
		{
			m_deltaBX = -1;
			m_deltaBY = 1;
		}
		else if (sP.x < eP.x && sP.y > eP.y)
		{
			m_deltaBX = 1;
			m_deltaBY = 1;
		}
		eP1 = eP + new Vector3((float)m_deltaBX * Mathf.Sin(f2) * m_deltaDist, (float)m_deltaBY * Mathf.Cos(f2) * m_deltaDist, 0f);
		sP1 = sP + new Vector3((float)m_deltaBX * Mathf.Sin(f2) * m_deltaDist, (float)m_deltaBY * Mathf.Cos(f2) * m_deltaDist, 0f);
		if (meshFilter.sharedMesh == null)
		{
			meshFilter.sharedMesh = new Mesh();
		}
		else
		{
			meshFilter.sharedMesh.Clear();
		}
		Vector3[] vertices = new Vector3[4];
		Vector2[] uv = new Vector2[4];
		int num = 2;
		int[] triangles = new int[num * 3];
		vertices[0] = sP;
		vertices[1] = eP;
		vertices[2] = sP1;
		vertices[3] = eP1;
		uv[0] = new Vector2(0f, 0f);
		uv[1] = new Vector2(0f, 1f);
		uv[2] = new Vector2(1f, 0f);
		uv[3] = new Vector2(1f, 1f);
		triangles[0] = 0;
		triangles[1] = 1;
		triangles[2] = 2;
		triangles[3] = 3;
		triangles[4] = 2;
		triangles[5] = 1;
		meshFilter.sharedMesh.vertices = vertices;
		meshFilter.sharedMesh.uv = uv;
		meshFilter.sharedMesh.triangles = triangles;
	}

	public void OnDrawGizmos()
	{
	}
}
