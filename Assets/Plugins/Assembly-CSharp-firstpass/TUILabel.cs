using UnityEngine;

[RequireComponent(typeof(TUIDrawSprite))]
[AddComponentMenu("TUI/Control/Label")]
[ExecuteInEditMode]
public class TUILabel : MonoBehaviour
{
	public enum TUIPivot
	{
		TopLeft = 0,
		Top = 1,
		TopRight = 2,
		Left = 3,
		Center = 4,
		Right = 5,
		BottomLeft = 6,
		Bottom = 7,
		BottomRight = 8
	}

	[SerializeField]
	protected TUIFont fontHD;

	// 0x2a85c
	[SerializeField]
	protected float scale = 1f;

	[SerializeField]
	protected TUIFont.Alignment alignment;

	[SerializeField]
	protected TUIPivot pivot;

	[SerializeField]
	protected string textID = string.Empty;

	[SerializeField]
	protected string text = string.Empty;

	[SerializeField]
	protected int maxLineWidth;

	[SerializeField]
	protected bool encoding = true;

	[SerializeField]
	protected bool multiline = true;

	[SerializeField]
	protected bool password;

	[SerializeField]
	protected bool showLastChar;

	[SerializeField]
	protected int lineWidth;

	public Color color = Color.white;

	public Color colorBK = Color.black;

	protected bool shouldBeProcessed = true;

	protected string processedText;

	protected string lastTextID = string.Empty;

	protected string lastText = string.Empty;

	protected int lastWidth;

	protected bool lastEncoding = true;

	protected bool lastMulti = true;

	protected bool lastPass;

	protected bool lastShow;

	protected TUIPivot lastPivot;

	protected TUIFont.Alignment lastAlignment;

	protected Color lastColor = Color.white;

	protected Color lastColorBK = Color.black;

	protected float lastScale = 1f;

	protected TUIFont currentFont;

	protected TUIDrawSprite drawSprite;

	protected Material material;

	protected TUIGeometry geometry = new TUIGeometry();

	protected TUIGeometry geometryTemp = new TUIGeometry();

	public float Scale
	{
		// 0x2aa40
		get
		{
			return scale;
		}
		// 0x2aa80
		set
		{
			if (scale != value)
			{
				scale = value;
			}
		}
	}

	public TUIPivot Pivot
	{
		// 0x2aae4
		get
		{
			return pivot;
		}
		// 0x2ab18
		set
		{
			pivot = value;
			HasChanged = true;
		}
	}

	public string TextID
	{
		// 0x2ab5c
		get
		{
			return textID;
		}
		// 0x2ab90
		set
		{
			textID = value;
			Text = TUITextManager.Instance().GetString(textID);
		}
	}

	public string Text
	{
		// 0x2abec
		get
		{
			return text;
		}
		// 0x2ac20
		set
		{
			if (value != null && text != value)
			{
				text = value;
				HasChanged = true;
			}
		}
	}

	public bool SupportEncoding
	{
		// 0x2ac78
		get
		{
			return encoding;
		}
		// 0x2acac
		set
		{
			if (encoding != value)
			{
				encoding = value;
				HasChanged = true;
				if (value)
				{
					password = false;
				}
			}
		}
	}

	public int LineWidth
	{
		// 0x2ad14
		get
		{
			return maxLineWidth;
		}
		// 0x2ad48
		set
		{
			if (maxLineWidth != value)
			{
				maxLineWidth = value;
				HasChanged = true;
			}
		}
	}

	public bool MultiLine
	{
		// 0x2ad9c
		get
		{
			return multiline;
		}
		// 0x2add0
		set
		{
			if (multiline != value)
			{
				multiline = value;
				HasChanged = true;
				if (value)
				{
					password = false;
				}
			}
		}
	}

	public bool Password
	{
		// 0x2ae38
		get
		{
			return password;
		}
		// 0x2ae6c
		set
		{
			if (password != value)
			{
				password = value;
				multiline = false;
				encoding = false;
				HasChanged = true;
			}
		}
	}

	public bool ShowLastPasswordChar
	{
		// 0x2aed0
		get
		{
			return showLastChar;
		}
		// 0x2af04
		set
		{
			if (showLastChar != value)
			{
				showLastChar = value;
				HasChanged = true;
			}
		}
	}

	public string ProcessedText
	{
		// 0x2af58
		get
		{
			if (shouldBeProcessed)
			{
				if (!string.IsNullOrEmpty(textID))
				{
					TextID = textID;
				}
				processedText = fontHD.WrapText(text, (float)(maxLineWidth * 2) / scale, multiline, encoding);
				shouldBeProcessed = false;
			}
			return processedText;
		}
	}

	public Bounds Bounds
	{
		// 0x2b010
		get
		{
			return geometry.Bounds;
		}
	}

	private bool HasChanged
	{
		// 0x2b070
		get
		{
			return shouldBeProcessed || (lastText != text && string.IsNullOrEmpty(textID)) || lastWidth != maxLineWidth || lastEncoding != encoding || lastMulti != multiline || lastPass != password || lastShow != showLastChar || lastPivot != pivot || lastAlignment != alignment || lastColor != color || lastColorBK != colorBK || lastTextID != textID || lastScale != scale;
		}
		// 0x2b290
		set
		{
			if (value)
			{
				shouldBeProcessed = true;
				return;
			}
			shouldBeProcessed = false;
			lastTextID = textID;
			lastText = text;
			lastWidth = maxLineWidth;
			lastEncoding = encoding;
			lastMulti = multiline;
			lastPass = password;
			lastShow = showLastChar;
			lastPivot = pivot;
			lastAlignment = alignment;
			lastColor = color;
			lastColorBK = colorBK;
			lastScale = scale;
		}
	}

	// 0x2b3c8
	public void SetFormatText(string textId, params object[] parms)
	{
		Text = TUITool.StringFormat(TUITextManager.Instance().GetString(textId), parms);
	}

	// 0x2b424
	private void Layout(TUIGeometry geometry)
	{
		geometry.RecalculateBounds();
		Bounds bounds = geometry.Bounds;
		Matrix4x4 identity = Matrix4x4.identity;
		Vector3 zero = Vector3.zero;
		switch (pivot)
		{
		case TUIPivot.TopLeft:
			zero.x = bounds.min.x * -1f;
			zero.y = bounds.max.y * -1f;
			break;
		case TUIPivot.Top:
			zero.x = bounds.center.x * -1f;
			zero.y = bounds.max.y * -1f;
			break;
		case TUIPivot.TopRight:
			zero.x = bounds.max.x * -1f;
			zero.y = bounds.max.y * -1f;
			break;
		case TUIPivot.Left:
			zero.x = bounds.min.x * -1f;
			zero.y = bounds.center.y * -1f;
			break;
		case TUIPivot.Center:
			zero.x = bounds.center.x * -1f;
			zero.y = bounds.center.y * -1f;
			break;
		case TUIPivot.Right:
			zero.x = bounds.max.x * -1f;
			zero.y = bounds.center.y * -1f;
			break;
		case TUIPivot.BottomLeft:
			zero.x = bounds.min.x * -1f;
			zero.y = bounds.min.y * -1f;
			break;
		case TUIPivot.Bottom:
			zero.x = bounds.center.x * -1f;
			zero.y = bounds.min.y * -1f;
			break;
		case TUIPivot.BottomRight:
			zero.x = bounds.max.x * -1f;
			zero.y = bounds.min.y * -1f;
			break;
		}
#if !UNITY_IOS || UNITY_EDITOR
		zero.z = -0.005f;
#endif
		identity.SetTRS(zero, Quaternion.identity, Vector3.one);
		geometry.TRS(identity);
	}

	// 0x2bb84
	private void MakePositionPerfect()
	{
		Vector3 position = transform.position;
		position.x = Mathf.RoundToInt(position.x);
		position.y = Mathf.RoundToInt(position.y);
		Vector3 size = geometry.Bounds.size;
		int num = Mathf.RoundToInt(size.x);
		int num2 = Mathf.RoundToInt(size.y);
		if (num % 2 == 1 && (pivot == TUIPivot.Top || pivot == TUIPivot.Center || pivot == TUIPivot.Bottom))
		{
			position.x += 0.5f;
		}
		if (num2 % 2 == 1 && (pivot == TUIPivot.Left || pivot == TUIPivot.Center || pivot == TUIPivot.Right))
		{
			position.y -= 0.5f;
		}
		transform.position = position;
	}

	// 0x2bdbc
	private void Draw()
	{
		geometry.Clear();
		fontHD.Print(ProcessedText, color, geometry.Vertices, geometry.Triangles, geometry.Uv, geometry.Colors, scale * 0.5f, encoding, alignment, lineWidth);
		Layout(geometry);
		drawSprite.Draw(geometry.Vertices, geometry.Triangles, geometry.Uv, geometry.Colors);
		drawSprite.SetColorBK(colorBK);
		drawSprite.SetClippingRect();
	}

	// 0x2bff8
	private void Start()
	{
		drawSprite = GetComponent<TUIDrawSprite>();
		material = fontHD.material;
		drawSprite.material = material;
	}

	// 0x2c058
	public Bounds CalculateBounds(string str)
	{
		geometryTemp.Clear();
		string text = fontHD.WrapText(str, (float)(maxLineWidth * 2) / scale, multiline, encoding);
		fontHD.Print(text, color, geometryTemp.Vertices, geometryTemp.Triangles, geometryTemp.Uv, geometryTemp.Colors, scale * 0.5f, encoding, alignment, lineWidth);
		Layout(geometryTemp);
		geometryTemp.RecalculateBounds();
		return geometryTemp.Bounds;
	}

	// 0x2c25c
	private void TryToDraw()
	{
		if (HasChanged)
		{
			shouldBeProcessed = true;
			Draw();
			HasChanged = false;
		}
	}

	// 0x2c2b4
	private void LateUpdate()
	{
		TryToDraw();
	}

	// 0x2c2e8
	public void OnDrawGizmos()
	{
		Vector3[] array = new Vector3[4]
		{
			transform.TransformPoint(new Vector3(geometry.Bounds.min.x, geometry.Bounds.max.y, 0f)),
			transform.TransformPoint(new Vector3(geometry.Bounds.max.x, geometry.Bounds.max.y, 0f)),
			transform.TransformPoint(new Vector3(geometry.Bounds.max.x, geometry.Bounds.min.y, 0f)),
			transform.TransformPoint(new Vector3(geometry.Bounds.min.x, geometry.Bounds.min.y, 0f))
		};
		Gizmos.color = Color.white;
		Gizmos.DrawLine(array[0], array[1]);
		Gizmos.DrawLine(array[1], array[2]);
		Gizmos.DrawLine(array[2], array[3]);
		Gizmos.DrawLine(array[3], array[0]);
		Gizmos.DrawLine(array[0], array[2]);
	}
}
