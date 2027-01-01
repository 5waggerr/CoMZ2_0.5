using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshRenderer))]
[AddComponentMenu("TUI/Control/Mesh Sprite")]
[RequireComponent(typeof(MeshFilter))]
[ExecuteInEditMode]
public class TUIMeshSprite : TUINeedUpdateBase
{
	// 0x35838
	[SerializeField]
	protected bool onlyUseRetinaTexture = true;

	public string m_texture;

	public Color m_color = Color.white;

	public bool m_flipX;

	public bool m_flipY;

	private string baseShader = string.Empty;

	// 0x358e8
	private static string grayShader = "Triniti/TUI/TUIGrayStyle";

	[SerializeField]
	protected bool grayStyle;

	[SerializeField]
	protected bool useCustomize;

	[SerializeField]
	protected Texture customizeTexture;

	[SerializeField]
	protected Rect customizeRect;

	protected Material customizeMaterial;

	public GameObject m_hideClipObj;

	public GameObject m_showClipObj;

	public List<TUIRect> otherClips;

	private List<TUIRect> showClipRectList = new List<TUIRect>();

	protected MeshFilter meshFilter;

	protected MeshRenderer meshRender;

	public TUITextureInfo texInfo
	{
		// 0x35930
		get
		{
			TUI component = base.transform.root.gameObject.GetComponent<TUI>();
			if (null == component || m_texture == null)
			{
				return null;
			}
			if (onlyUseRetinaTexture)
			{
				return component.GetTextureInfo(m_texture, true);
			}
			return component.GetTextureInfo(m_texture);
		}
	}

	public string texture
	{
		// 0x359f4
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
		// 0x35a4c
		get
		{
			return m_color;
		}
		// 0x35ac8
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
		// 0x35b98
		get
		{
			return m_color.a;
		}
		// 0x35bdc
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
		// 0x35c4c
		get
		{
			return m_flipX;
		}
		// 0x35c80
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
		// 0x35cd4
		get
		{
			return m_flipY;
		}
		// 0x35d08
		set
		{
			if (m_flipY != value)
			{
				base.NeedUpdate = true;
				m_flipY = value;
			}
		}
	}

	public bool UseCustomize
	{
		// 0x35d5c
		get
		{
			return useCustomize;
		}
		// 0x35d90
		set
		{
			if (value != useCustomize)
			{
				useCustomize = value;
				base.NeedUpdate = true;
			}
		}
	}

	public bool GrayStyle
	{
		// 0x35de4
		get
		{
			return grayStyle;
		}
		// 0x35e18
		set
		{
			if (grayStyle != value)
			{
				grayStyle = value;
				SetGray(value);
			}
		}
	}

	public Texture CustomizeTexture
	{
		// 0x35e6c
		get
		{
			return customizeTexture;
		}
		// 0x35ea0
		set
		{
			if (value != customizeTexture)
			{
				customizeTexture = value;
				base.NeedUpdate = true;
			}
		}
	}

	public Rect CustomizeRect
	{
		// 0x35ef8
		get
		{
			return customizeRect;
		}
		// 0x35f74
		set
		{
			if (value != customizeRect)
			{
				customizeRect = value;
				base.NeedUpdate = true;
			}
		}
	}

	// 0x36044
	public void Start()
	{
		meshFilter = base.gameObject.GetComponent<MeshFilter>();
		meshRender = base.gameObject.GetComponent<MeshRenderer>();
		meshFilter.sharedMesh = new Mesh();
		meshFilter.sharedMesh.hideFlags = HideFlags.DontSave;
		meshRender.shadowCastingMode = ShadowCastingMode.Off;
		meshRender.receiveShadows = false;
		UpdateMesh();
	}

	// 0x36150
	private void OnDestroy()
	{
		if ((bool)meshFilter && (bool)meshFilter.sharedMesh)
		{
			Object.DestroyImmediate(meshFilter.sharedMesh);
		}
	}

	// 0x361bc
	private void LateUpdate()
	{
		UpdateMesh();
	}

	// 0x361fc
	public void ForceUpdate()
	{
		base.NeedUpdate = true;
		UpdateMesh();
	}

	// 0x36244
	protected virtual void UpdateMesh()
	{
		if (meshFilter == null || meshRender == null || !base.NeedUpdate)
		{
			return;
		}
		base.NeedUpdate = false;
		Material material;
		Rect rect;
		if (!useCustomize)
		{
			if (null == texInfo || null == texInfo.material || null == texInfo.material.mainTexture)
			{
				meshFilter.sharedMesh.Clear();
				return;
			}
			material = texInfo.material;
			rect = texInfo.rect;
		}
		else
		{
			if (null == customizeTexture)
			{
				meshFilter.sharedMesh.Clear();
				return;
			}
			if (null == customizeMaterial)
			{
				customizeMaterial = TUITool.CreateUITextureMaterial();
			}
			customizeMaterial.mainTexture = customizeTexture;
			material = customizeMaterial;
			rect = customizeRect;
		}
		if (Application.isPlaying)
		{
			if (null != meshRender.material)
			{
				Object.Destroy(meshRender.material);
			}
			meshRender.material = material;
		}
		else
		{
			meshRender.sharedMaterial = material;
		}
		baseShader = material.shader.name;
		SetGray(grayStyle);
		float num = (float)material.mainTexture.width * 1f;
		float num2 = (float)material.mainTexture.height * 1f;
		float num3 = rect.width;
		float num4 = rect.height;
		if (useCustomize || onlyUseRetinaTexture || TUI.IsRetina())
		{
			num3 /= 2f;
			num4 /= 2f;
		}
		Vector4 vector = new Vector4(rect.xMin / num, 1f - rect.yMin / num2, rect.xMax / num, 1f - rect.yMax / num2);
		if (m_flipX)
		{
			float x = vector.x;
			vector.x = vector.z;
			vector.z = x;
		}
		if (m_flipY)
		{
			float y = vector.y;
			vector.y = vector.w;
			vector.w = y;
		}
		float num5 = (vector.x + vector.z) * 0.5f;
		float num6 = (vector.z - vector.x) / num3;
		float num7 = (vector.y + vector.w) * 0.5f;
		float num8 = (vector.y - vector.w) / num4;
		Rect rect2 = new Rect(0f, 0f, 0f, 0f);
		rect2.xMin = num3 * -0.5f;
		rect2.xMax = num3 * 0.5f;
		rect2.yMin = num4 * -0.5f;
		rect2.yMax = num4 * 0.5f;
		showClipRectList.Clear();
		showClipRectList.AddRange(otherClips);
		if (null != m_showClipObj)
		{
			showClipRectList.Add(m_showClipObj.GetComponent<TUIRect>());
		}
		foreach (TUIRect showClipRect in showClipRectList)
		{
			if (null != showClipRect)
			{
				Rect rectLocal = showClipRect.GetRectLocal(base.transform);
				Rect rect3 = TUIRect.RectIntersect(rect2, rectLocal);
				if (rect3.width <= 0f || rect3.height <= 0f)
				{
					meshFilter.sharedMesh.Clear();
					return;
				}
				vector.x = num5 + num6 * rect3.xMin;
				vector.z = num5 + num6 * rect3.xMax;
				vector.w = num7 + num8 * rect3.yMin;
				vector.y = num7 + num8 * rect3.yMax;
				rect2 = rect3;
			}
		}
		if (null != m_hideClipObj)
		{
			TUIRect component = m_hideClipObj.GetComponent<TUIRect>();
			if (null != component)
			{
				Rect rectLocal2 = component.GetRectLocal(base.transform);
				Rect rect4 = TUIRect.RectIntersect(rect2, rectLocal2);
				if (rect4.width > 0f && rect4.height > 0f)
				{
					List<Vector3> list = new List<Vector3>();
					List<Vector2> list2 = new List<Vector2>();
					List<Color> list3 = new List<Color>();
					List<int> list4 = new List<int>();
					int num9 = 0;
					if (rect2.xMin < rectLocal2.xMin)
					{
						Rect rect5 = new Rect(rect2.xMin, rect2.yMin, rectLocal2.xMin - rect2.xMin, rect2.height);
						Vector4 zero = Vector4.zero;
						zero.x = num5 + num6 * rect5.xMin;
						zero.z = num5 + num6 * rect5.xMax;
						zero.w = num7 + num8 * rect5.yMin;
						zero.y = num7 + num8 * rect5.yMax;
						list.Add(new Vector3(rect5.xMin, rect5.yMax, 0f));
						list.Add(new Vector3(rect5.xMax, rect5.yMax, 0f));
						list.Add(new Vector3(rect5.xMax, rect5.yMin, 0f));
						list.Add(new Vector3(rect5.xMin, rect5.yMin, 0f));
						list2.Add(new Vector2(zero.x, zero.y));
						list2.Add(new Vector2(zero.z, zero.y));
						list2.Add(new Vector2(zero.z, zero.w));
						list2.Add(new Vector2(zero.x, zero.w));
						list3.Add(m_color);
						list3.Add(m_color);
						list3.Add(m_color);
						list3.Add(m_color);
						list4.Add(num9 * 4);
						list4.Add(num9 * 4 + 1);
						list4.Add(num9 * 4 + 2);
						list4.Add(num9 * 4);
						list4.Add(num9 * 4 + 2);
						list4.Add(num9 * 4 + 3);
						num9++;
					}
					if (rectLocal2.xMax < rect2.xMax)
					{
						Rect rect6 = new Rect(rectLocal2.xMax, rect2.yMin, rect2.xMax - rectLocal2.xMax, rect2.height);
						Vector4 zero2 = Vector4.zero;
						zero2.x = num5 + num6 * rect6.xMin;
						zero2.z = num5 + num6 * rect6.xMax;
						zero2.w = num7 + num8 * rect6.yMin;
						zero2.y = num7 + num8 * rect6.yMax;
						list.Add(new Vector3(rect6.xMin, rect6.yMax, 0f));
						list.Add(new Vector3(rect6.xMax, rect6.yMax, 0f));
						list.Add(new Vector3(rect6.xMax, rect6.yMin, 0f));
						list.Add(new Vector3(rect6.xMin, rect6.yMin, 0f));
						list2.Add(new Vector2(zero2.x, zero2.y));
						list2.Add(new Vector2(zero2.z, zero2.y));
						list2.Add(new Vector2(zero2.z, zero2.w));
						list2.Add(new Vector2(zero2.x, zero2.w));
						list3.Add(m_color);
						list3.Add(m_color);
						list3.Add(m_color);
						list3.Add(m_color);
						list4.Add(num9 * 4);
						list4.Add(num9 * 4 + 1);
						list4.Add(num9 * 4 + 2);
						list4.Add(num9 * 4);
						list4.Add(num9 * 4 + 2);
						list4.Add(num9 * 4 + 3);
						num9++;
					}
					if (rectLocal2.yMax < rect2.yMax)
					{
						Rect rect7 = new Rect(rect4.xMin, rectLocal2.yMax, rect4.width, rect2.yMax - rectLocal2.yMax);
						Vector4 zero3 = Vector4.zero;
						zero3.x = num5 + num6 * rect7.xMin;
						zero3.z = num5 + num6 * rect7.xMax;
						zero3.w = num7 + num8 * rect7.yMin;
						zero3.y = num7 + num8 * rect7.yMax;
						list.Add(new Vector3(rect7.xMin, rect7.yMax, 0f));
						list.Add(new Vector3(rect7.xMax, rect7.yMax, 0f));
						list.Add(new Vector3(rect7.xMax, rect7.yMin, 0f));
						list.Add(new Vector3(rect7.xMin, rect7.yMin, 0f));
						list2.Add(new Vector2(zero3.x, zero3.y));
						list2.Add(new Vector2(zero3.z, zero3.y));
						list2.Add(new Vector2(zero3.z, zero3.w));
						list2.Add(new Vector2(zero3.x, zero3.w));
						list3.Add(m_color);
						list3.Add(m_color);
						list3.Add(m_color);
						list3.Add(m_color);
						list4.Add(num9 * 4);
						list4.Add(num9 * 4 + 1);
						list4.Add(num9 * 4 + 2);
						list4.Add(num9 * 4);
						list4.Add(num9 * 4 + 2);
						list4.Add(num9 * 4 + 3);
						num9++;
					}
					if (rect2.yMin < rectLocal2.yMin)
					{
						Rect rect8 = new Rect(rect4.xMin, rect2.yMin, rect4.width, rectLocal2.yMin - rect2.yMin);
						Vector4 zero4 = Vector4.zero;
						zero4.x = num5 + num6 * rect8.xMin;
						zero4.z = num5 + num6 * rect8.xMax;
						zero4.w = num7 + num8 * rect8.yMin;
						zero4.y = num7 + num8 * rect8.yMax;
						list.Add(new Vector3(rect8.xMin, rect8.yMax, 0f));
						list.Add(new Vector3(rect8.xMax, rect8.yMax, 0f));
						list.Add(new Vector3(rect8.xMax, rect8.yMin, 0f));
						list.Add(new Vector3(rect8.xMin, rect8.yMin, 0f));
						list2.Add(new Vector2(zero4.x, zero4.y));
						list2.Add(new Vector2(zero4.z, zero4.y));
						list2.Add(new Vector2(zero4.z, zero4.w));
						list2.Add(new Vector2(zero4.x, zero4.w));
						list3.Add(m_color);
						list3.Add(m_color);
						list3.Add(m_color);
						list3.Add(m_color);
						list4.Add(num9 * 4);
						list4.Add(num9 * 4 + 1);
						list4.Add(num9 * 4 + 2);
						list4.Add(num9 * 4);
						list4.Add(num9 * 4 + 2);
						list4.Add(num9 * 4 + 3);
					}
					meshFilter.sharedMesh.Clear();
					meshFilter.sharedMesh.vertices = list.ToArray();
					meshFilter.sharedMesh.uv = list2.ToArray();
					meshFilter.sharedMesh.colors = list3.ToArray();
					meshFilter.sharedMesh.triangles = list4.ToArray();
					return;
				}
			}
		}
		Vector3 zero5 = Vector3.zero;
		meshFilter.sharedMesh.Clear();
		meshFilter.sharedMesh.vertices = new Vector3[4]
		{
			new Vector3(rect2.xMin, rect2.yMax, 0f) - zero5,
			new Vector3(rect2.xMax, rect2.yMax, 0f) - zero5,
			new Vector3(rect2.xMax, rect2.yMin, 0f) - zero5,
			new Vector3(rect2.xMin, rect2.yMin, 0f) - zero5
		};
		meshFilter.sharedMesh.uv = new Vector2[4]
		{
			new Vector2(vector.x, vector.y),
			new Vector2(vector.z, vector.y),
			new Vector2(vector.z, vector.w),
			new Vector2(vector.x, vector.w)
		};
		meshFilter.sharedMesh.colors = new Color[4] { m_color, m_color, m_color, m_color };
		meshFilter.sharedMesh.triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
	}

	// 0x3a0f8
	private void SetGray(bool gray)
	{
		if (null != meshRender && Application.isPlaying)
		{
			if (gray)
			{
				if (null != meshRender.material && !meshRender.material.shader.name.Equals(grayShader))
				{
					meshRender.material.shader = Shader.Find(grayShader);
				}
			}
			else if (null != meshRender.material && !meshRender.material.shader.name.Equals(baseShader))
			{
				meshRender.material.shader = Shader.Find(baseShader);
			}
		}
	}
}
