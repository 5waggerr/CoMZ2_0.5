using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]
public class TUIMeshSector : TUINeedUpdateBase
{
	public string m_texture;

	// 0x3261c
	public Color m_color = Color.white;

	public bool m_flipX;

	public bool m_flipY;

	public float m_beginAngle;

	public float m_rotateAngle;

	protected MeshFilter meshFilter;

	protected MeshRenderer meshRender;

	public TUITextureInfo texInfo
	{
		// 0x3267c
		get
		{
			TUI component = base.transform.root.gameObject.GetComponent<TUI>();
			if (null != component && m_texture != null)
			{
				return component.GetTextureInfo(m_texture);
			}
			return null;
		}
	}

	public string texture
	{
		// 0x3271c
		set
		{
			if (m_texture != value)
			{
				m_texture = value;
				base.NeedUpdate = true;
			}
		}
	}

	public Color color
	{
		// 0x32774
		get
		{
			return m_color;
		}
		// 0x327f0
		set
		{
			if (m_color != value)
			{
				base.NeedUpdate = true;
				m_color = value;
			}
		}
	}

	public float alpha
	{
		// 0x328c0
		get
		{
			return m_color.a;
		}
		// 0x32904
		set
		{
			if (m_color.a != value)
			{
				base.NeedUpdate = true;
				m_color.a = value;
			}
		}
	}

	public bool flipX
	{
		// 0x32974
		get
		{
			return m_flipX;
		}
		// 0x329a8
		set
		{
			if (m_flipX != value)
			{
				base.NeedUpdate = true;
				m_flipX = value;
			}
		}
	}

	public bool flipY
	{
		// 0x329fc
		get
		{
			return m_flipY;
		}
		// 0x32a30
		set
		{
			if (m_flipY != value)
			{
				base.NeedUpdate = true;
				m_flipY = value;
			}
		}
	}

	public float BeginAngle
	{
		// 0x32a84
		get
		{
			return m_beginAngle;
		}
		// 0x32ac4
		set
		{
			if (m_beginAngle != value)
			{
				base.NeedUpdate = true;
				m_beginAngle = value;
			}
		}
	}

	public float RotateAngle
	{
		// 0x32b2c
		get
		{
			return m_rotateAngle;
		}
		// 0x32b6c
		set
		{
			if (m_rotateAngle != value)
			{
				base.NeedUpdate = true;
				m_rotateAngle = value;
			}
		}
	}

	// 0x32bd4
	public void Start()
	{
		meshFilter = base.gameObject.GetComponent<MeshFilter>();
		meshRender = base.gameObject.GetComponent<MeshRenderer>();
		meshFilter.sharedMesh = new Mesh();
		meshFilter.sharedMesh.hideFlags = HideFlags.DontSave;
		meshRender.castShadows = false;
		meshRender.receiveShadows = false;
		UpdateMesh();
	}

	// 0x32ce0
	private void OnDestroy()
	{
		if ((bool)meshFilter && (bool)meshFilter.sharedMesh)
		{
			Object.DestroyImmediate(meshFilter.sharedMesh);
		}
	}

	// 0x32d4c
	private void LateUpdate()
	{
		UpdateMesh();
	}

	// 0x32d8c
	public void ForceUpdate()
	{
		base.NeedUpdate = true;
		UpdateMesh();
	}

	// 0x32dd4
	public virtual void UpdateMesh()
	{
		if (meshFilter == null || meshRender == null || !base.NeedUpdate)
		{
			return;
		}
		base.NeedUpdate = false;
		if (null == texInfo || null == texInfo.material || null == texInfo.material.mainTexture)
		{
			meshFilter.sharedMesh.Clear();
			return;
		}
		Material material = texInfo.material;
		Rect rect = texInfo.rect;
		meshRender.sharedMaterial = material;
		float num = (float)material.mainTexture.width * 1f;
		float num2 = (float)material.mainTexture.height * 1f;
		float num3 = rect.width;
		float num4 = rect.height;
		if (TUI.IsRetina())
		{
			num3 /= 2f;
			num4 /= 2f;
		}
		Vector4 zero = Vector4.zero;
		zero = new Vector4(rect.xMin / num, 1f - rect.yMin / num2, rect.xMax / num, 1f - rect.yMax / num2);
		if (m_flipX)
		{
			float x = zero.x;
			zero.x = zero.z;
			zero.z = x;
		}
		if (m_flipY)
		{
			float y = zero.y;
			zero.y = zero.w;
			zero.w = y;
		}
		while (m_beginAngle < 0f)
		{
			m_beginAngle += 360f;
		}
		while (m_beginAngle > 360f)
		{
			m_beginAngle -= 360f;
		}
		float num5 = m_beginAngle - m_rotateAngle;
		bool flag = true;
		if (m_rotateAngle == 0f)
		{
			flag = false;
		}
		while (num5 < 0f)
		{
			num5 += 360f;
		}
		while (num5 > 360f)
		{
			num5 -= 360f;
		}
		Vector3[] array = new Vector3[4]
		{
			new Vector3(num3 * -0.5f, num4 * 0.5f, 0f),
			new Vector3(num3 * 0.5f, num4 * 0.5f, 0f),
			new Vector3(num3 * 0.5f, num4 * -0.5f, 0f),
			new Vector3(num3 * -0.5f, num4 * -0.5f, 0f)
		};
		Vector2[] array2 = new Vector2[4]
		{
			new Vector2(zero.x, zero.y),
			new Vector2(zero.z, zero.y),
			new Vector2(zero.z, zero.w),
			new Vector2(zero.x, zero.w)
		};
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<Color> list3 = new List<Color>();
		List<int> list4 = new List<int>();
		float fAngleFactor = Mathf.Atan2(num4, num3) * 57.29578f;
		Vector3 point = Vector3.zero;
		Vector2 uv = Vector2.zero;
		int anglePoint = GetAnglePoint(m_beginAngle, fAngleFactor, num3, num4, zero, ref point, ref uv);
		Vector3 point2 = Vector3.zero;
		Vector2 uv2 = Vector2.zero;
		int anglePoint2 = GetAnglePoint(num5, fAngleFactor, num3, num4, zero, ref point2, ref uv2);
		list.Add(Vector3.zero);
		list2.Add(new Vector2((zero.x + zero.z) * 0.5f, (zero.y + zero.w) * 0.5f));
		list3.Add(m_color);
		list.Add(array[0]);
		list2.Add(array2[0]);
		list3.Add(m_color);
		list.Add(array[1]);
		list2.Add(array2[1]);
		list3.Add(m_color);
		list.Add(array[2]);
		list2.Add(array2[2]);
		list3.Add(m_color);
		list.Add(array[3]);
		list2.Add(array2[3]);
		list3.Add(m_color);
		list.Add(point);
		list2.Add(uv);
		list3.Add(m_color);
		list.Add(point2);
		list2.Add(uv2);
		list3.Add(m_color);
		if (anglePoint2 == 0)
		{
			if (anglePoint == 0)
			{
				if (flag && point2.y >= point.y)
				{
					list4.Add(0);
					list4.Add(5);
					list4.Add(6);
				}
				else
				{
					list4.Add(0);
					list4.Add(3);
					list4.Add(6);
					list4.Add(0);
					list4.Add(4);
					list4.Add(3);
					list4.Add(0);
					list4.Add(1);
					list4.Add(4);
					list4.Add(0);
					list4.Add(2);
					list4.Add(1);
					list4.Add(0);
					list4.Add(5);
					list4.Add(2);
				}
			}
			else if (anglePoint == 1)
			{
				list4.Add(0);
				list4.Add(3);
				list4.Add(6);
				list4.Add(0);
				list4.Add(4);
				list4.Add(3);
				list4.Add(0);
				list4.Add(1);
				list4.Add(4);
				list4.Add(0);
				list4.Add(5);
				list4.Add(1);
			}
			else if (anglePoint == 2)
			{
				list4.Add(0);
				list4.Add(3);
				list4.Add(6);
				list4.Add(0);
				list4.Add(4);
				list4.Add(3);
				list4.Add(0);
				list4.Add(5);
				list4.Add(4);
			}
			else if (anglePoint == 3)
			{
				list4.Add(0);
				list4.Add(3);
				list4.Add(6);
				list4.Add(0);
				list4.Add(5);
				list4.Add(3);
			}
		}
		else if (anglePoint2 == 1)
		{
			if (anglePoint == 0)
			{
				list4.Add(0);
				list4.Add(2);
				list4.Add(6);
				list4.Add(0);
				list4.Add(5);
				list4.Add(2);
			}
			else if (anglePoint == 1)
			{
				if (flag && point.x >= point2.x)
				{
					list4.Add(0);
					list4.Add(5);
					list4.Add(6);
				}
				else
				{
					list4.Add(0);
					list4.Add(2);
					list4.Add(6);
					list4.Add(0);
					list4.Add(3);
					list4.Add(2);
					list4.Add(0);
					list4.Add(4);
					list4.Add(3);
					list4.Add(0);
					list4.Add(1);
					list4.Add(4);
					list4.Add(0);
					list4.Add(1);
					list4.Add(5);
				}
			}
			else if (anglePoint == 2)
			{
				list4.Add(0);
				list4.Add(2);
				list4.Add(6);
				list4.Add(0);
				list4.Add(3);
				list4.Add(2);
				list4.Add(0);
				list4.Add(4);
				list4.Add(3);
				list4.Add(0);
				list4.Add(5);
				list4.Add(4);
			}
			else if (anglePoint == 3)
			{
				list4.Add(0);
				list4.Add(2);
				list4.Add(6);
				list4.Add(0);
				list4.Add(3);
				list4.Add(2);
				list4.Add(0);
				list4.Add(5);
				list4.Add(3);
			}
		}
		else if (anglePoint2 == 2)
		{
			if (anglePoint == 0)
			{
				list4.Add(0);
				list4.Add(1);
				list4.Add(6);
				list4.Add(0);
				list4.Add(2);
				list4.Add(1);
				list4.Add(0);
				list4.Add(5);
				list4.Add(2);
			}
			else if (anglePoint == 1)
			{
				list4.Add(0);
				list4.Add(1);
				list4.Add(6);
				list4.Add(0);
				list4.Add(5);
				list4.Add(1);
			}
			else if (anglePoint == 2)
			{
				if (flag && point.y >= point2.y)
				{
					list4.Add(0);
					list4.Add(5);
					list4.Add(6);
				}
				else
				{
					list4.Add(0);
					list4.Add(1);
					list4.Add(6);
					list4.Add(0);
					list4.Add(2);
					list4.Add(1);
					list4.Add(0);
					list4.Add(3);
					list4.Add(2);
					list4.Add(0);
					list4.Add(4);
					list4.Add(3);
					list4.Add(0);
					list4.Add(5);
					list4.Add(4);
				}
			}
			else if (anglePoint == 3)
			{
				list4.Add(0);
				list4.Add(1);
				list4.Add(6);
				list4.Add(0);
				list4.Add(2);
				list4.Add(1);
				list4.Add(0);
				list4.Add(3);
				list4.Add(2);
				list4.Add(0);
				list4.Add(5);
				list4.Add(3);
			}
		}
		else if (anglePoint2 == 3)
		{
			if (anglePoint == 0)
			{
				list4.Add(0);
				list4.Add(4);
				list4.Add(6);
				list4.Add(0);
				list4.Add(1);
				list4.Add(4);
				list4.Add(0);
				list4.Add(2);
				list4.Add(1);
				list4.Add(0);
				list4.Add(5);
				list4.Add(2);
			}
			else if (anglePoint == 1)
			{
				list4.Add(0);
				list4.Add(4);
				list4.Add(6);
				list4.Add(0);
				list4.Add(1);
				list4.Add(4);
				list4.Add(0);
				list4.Add(5);
				list4.Add(1);
			}
			else if (anglePoint == 2)
			{
				list4.Add(0);
				list4.Add(4);
				list4.Add(6);
				list4.Add(0);
				list4.Add(5);
				list4.Add(4);
			}
			else if (anglePoint == 3)
			{
				if (flag && point2.x >= point.x)
				{
					list4.Add(0);
					list4.Add(5);
					list4.Add(6);
				}
				else
				{
					list4.Add(0);
					list4.Add(4);
					list4.Add(6);
					list4.Add(0);
					list4.Add(1);
					list4.Add(4);
					list4.Add(0);
					list4.Add(2);
					list4.Add(1);
					list4.Add(0);
					list4.Add(3);
					list4.Add(2);
					list4.Add(0);
					list4.Add(5);
					list4.Add(3);
				}
			}
		}
		meshFilter.sharedMesh.Clear();
		meshFilter.sharedMesh.vertices = list.ToArray();
		meshFilter.sharedMesh.uv = list2.ToArray();
		meshFilter.sharedMesh.colors = list3.ToArray();
		meshFilter.sharedMesh.triangles = list4.ToArray();
	}

	// 0x351d4
	private int GetAnglePoint(float angle, float fAngleFactor, float controlWidth, float controlHeight, Vector4 texUV, ref Vector3 point, ref Vector2 uv)
	{
		float[] array = new float[4]
		{
			fAngleFactor,
			180f - fAngleFactor,
			fAngleFactor + 180f,
			360f - fAngleFactor
		};
		if (angle >= array[0] && angle < array[1])
		{
			point.y = controlHeight * 0.5f;
			point.x = point.y / Mathf.Tan(angle * 0.017453292f);
			uv.y = texUV.y;
			uv.x = Mathf.Lerp(texUV.x, texUV.z, (point.x + controlWidth * 0.5f) / controlWidth);
			return 1;
		}
		if (angle >= array[1] && angle < array[2])
		{
			point.x = (0f - controlWidth) * 0.5f;
			point.y = Mathf.Tan(angle * 0.017453292f) * point.x;
			uv.x = texUV.x;
			uv.y = Mathf.Lerp(texUV.w, texUV.y, (point.y + controlHeight * 0.5f) / controlHeight);
			return 2;
		}
		if (angle >= array[2] && angle < array[3])
		{
			point.y = (0f - controlHeight) * 0.5f;
			point.x = point.y / Mathf.Tan(angle * 0.017453292f);
			uv.y = texUV.w;
			uv.x = Mathf.Lerp(texUV.x, texUV.z, (point.x + controlWidth * 0.5f) / controlWidth);
			return 3;
		}
		point.x = controlWidth * 0.5f;
		point.y = Mathf.Tan(angle * 0.017453292f) * point.x;
		uv.x = texUV.z;
		uv.y = Mathf.Lerp(texUV.w, texUV.y, (point.y + controlHeight * 0.5f) / controlHeight);
		return 0;
	}
}
