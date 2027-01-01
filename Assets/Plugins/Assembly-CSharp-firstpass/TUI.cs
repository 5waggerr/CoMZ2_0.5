using UnityEngine;

[ExecuteInEditMode]
public class TUI : TUIInputHandleModel
{
	// 0x3c384
	public bool drawGizmos = true;

	public int layer = 8;

	public int depth;

	public TextAsset textureXml;

	private TUICamera tuiCamera;

	private TUIControlManager tuiControlMgr;

	private TUITextureManager[] tuiTextureMgrs;

	public TUICamera Camera
	{
		// 0x3c3c8
		get
		{
			if (tuiCamera == null)
			{
				tuiCamera = GetModule<TUICamera>("TUICamera");
			}
			return tuiCamera;
		}
	}

	private TUIControlManager ControlManager
	{
		// 0x3c438
		get
		{
			if (tuiControlMgr == null)
			{
				tuiControlMgr = GetModule<TUIControlManager>("TUIControls");
			}
			return tuiControlMgr;
		}
	}

	private TUITextureManager[] TextureManagers
	{
		// 0x3c4a8
		get
		{
			if (tuiTextureMgrs == null)
			{
				tuiTextureMgrs = GetComponentsInChildren<TUITextureManager>();
			}
			return tuiTextureMgrs;
		}
	}

	// 0x3c500
	public void OnDrawGizmos()
	{
		if (drawGizmos)
		{
			Vector3[] array = new Vector3[4]
			{
				base.transform.TransformPoint(-240f, 160f, 0f),
				base.transform.TransformPoint(240f, 160f, 0f),
				base.transform.TransformPoint(240f, -160f, 0f),
				base.transform.TransformPoint(-240f, -160f, 0f)
			};
			Gizmos.color = Color.white;
			Gizmos.DrawLine(array[0], array[1]);
			Gizmos.DrawLine(array[1], array[2]);
			Gizmos.DrawLine(array[2], array[3]);
			Gizmos.DrawLine(array[3], array[0]);
			Gizmos.DrawLine(array[0], array[2]);
		}
	}

	// 0x3cb24
	public void OnDrawGizmosSelected()
	{
		if (drawGizmos)
		{
			Vector3[] array = new Vector3[4]
			{
				base.transform.TransformPoint(-240f, 160f, 0f),
				base.transform.TransformPoint(240f, 160f, 0f),
				base.transform.TransformPoint(240f, -160f, 0f),
				base.transform.TransformPoint(-240f, -160f, 0f)
			};
			Gizmos.color = Color.blue;
			Gizmos.DrawLine(array[0], array[1]);
			Gizmos.DrawLine(array[1], array[2]);
			Gizmos.DrawLine(array[2], array[3]);
			Gizmos.DrawLine(array[3], array[0]);
			Gizmos.DrawLine(array[0], array[2]);
		}
	}

	// 0x3d148
	private void Awake()
	{
		base.transform.position = Vector3.zero;
		base.transform.rotation = Quaternion.identity;
		base.transform.localScale = Vector3.one;
		Camera.Initialize(layer, depth);
		ControlManager.Initialize(layer);
		GetModule<TUITextureManager>("TUITexture").Initialize(textureXml);
	}

	// 0x3d28c
	public static bool IsRetina()
	{
		return (Screen.width >= 960 && Screen.height >= 640) || (Screen.width >= 640 && Screen.height >= 960);
	}

	// 0x3d2ec
	public static bool IsDoubleHD()
	{
		return (Screen.width >= 1920 && Screen.height >= 1280) || (Screen.width >= 1280 && Screen.height >= 1920);
	}

	// 0x3d34c
	public TUITextureInfo GetTextureInfo(string name, bool isRetina)
	{
		if (TextureManagers != null)
		{
			for (int i = 0; i < TextureManagers.Length; i++)
			{
				if (TextureManagers[i].transform.childCount != 0)
				{
					TUITextureInfo textureInfo = TextureManagers[i].GetTextureInfo(name, isRetina);
					if (textureInfo != null)
					{
						return textureInfo;
					}
				}
			}
		}
		return null;
	}

	// 0x3d444
	public TUITextureInfo GetTextureInfo(string name)
	{
		if (TextureManagers != null)
		{
			for (int i = 0; i < TextureManagers.Length; i++)
			{
				if (TextureManagers[i].transform.childCount != 0)
				{
					TUITextureInfo textureInfo = TextureManagers[i].GetTextureInfo(name);
					if (textureInfo != null)
					{
						return textureInfo;
					}
				}
			}
		}
		return null;
	}

	// 0x3d534
	public void SetHandler(TUIHandler handler)
	{
		ControlManager.SetHandler(handler);
	}

	// 0x3d578
	public override bool HandleInput(TUIInput input)
	{
		Vector3 position = new Vector3(input.position.x, input.position.y, tuiCamera.GetComponent<Camera>().nearClipPlane);
		Vector3 vector = tuiCamera.GetComponent<Camera>().ScreenToWorldPoint(position);
		input.position.x = vector.x;
		input.position.y = vector.y;
		return ControlManager.HandleInput(input);
	}

	// 0x3d74c
	private T GetModule<T>(string name) where T : MonoBehaviour
	{
		Transform transform = base.transform.Find(name);
		GameObject gameObject;
		if ((bool)transform)
		{
			gameObject = transform.gameObject;
		}
		else
		{
			gameObject = new GameObject(name);
			gameObject.transform.parent = base.transform;
		}
		T val = gameObject.GetComponent<T>();
		if (!(bool)val)
		{
			val = gameObject.AddComponent<T>();
		}
		return val;
	}
}
