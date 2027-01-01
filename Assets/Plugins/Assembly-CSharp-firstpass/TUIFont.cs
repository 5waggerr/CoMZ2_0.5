using System.Collections.Generic;
using System.Text;
using UnityEngine;

[AddComponentMenu("TUI/Control/Font")]
[ExecuteInEditMode]
public class TUIFont : MonoBehaviour
{
	public enum Alignment
	{
		Left = 0,
		Center = 1,
		Right = 2
	}

	public TextAsset fontTxt;

	public Material material;

	public int mSpacingX;

	public int mSpacingY;

	public bool m_reload;

	// 0x2823c
	[SerializeField]
	protected Rect mUVRect = new Rect(0f, 0f, 1f, 1f);

	[SerializeField]
	protected BMFont mFont = new BMFont();

	protected List<Color> mColors = new List<Color>();

	public bool test;

	public BMFont bmFont
	{
		// 0x28390
		get
		{
			return mFont;
		}
	}

	public int texWidth
	{
		// 0x283c4
		get
		{
			return (mFont != null) ? mFont.texWidth : 1;
		}
	}

	public int texHeight
	{
		// 0x2841c
		get
		{
			return (mFont != null) ? mFont.texHeight : 1;
		}
	}

	public Texture2D texture
	{
		// 0x28474
		get
		{
			return (!(null == material)) ? (material.mainTexture as Texture2D) : null;
		}
	}

	public int horizontalSpacing
	{
		// 0x28508
		get
		{
			return mSpacingX;
		}
		// 0x2853c
		set
		{
			if (mSpacingX != value)
			{
				mSpacingX = value;
			}
		}
	}

	public int verticalSpacing
	{
		// 0x2858c
		get
		{
			return mSpacingY;
		}
		// 0x285c0
		set
		{
			if (mSpacingY != value)
			{
				mSpacingY = value;
			}
		}
	}

	public int size
	{
		// 0x28610
		get
		{
			return mFont.charSize;
		}
	}

	// 0x28650
	public void Print(string text, Color color, List<Vector3> verts, List<int> triangles, List<Vector2> uvs, List<Color> cols, bool encoding, Alignment alignment, int lineWidth)
	{
		Print(text, color, verts, triangles, uvs, cols, 1f, encoding, alignment, lineWidth);
	}

	// 0x28744
	public void Print(string text, Color color, List<Vector3> verts, List<int> triangles, List<Vector2> uvs, List<Color> cols, float scale, bool encoding, Alignment alignment, int lineWidth)
	{
		if (alignment == Alignment.Left)
		{
			lineWidth = 0;
		}
		else if (lineWidth < 1)
		{
			lineWidth = Mathf.RoundToInt(CalculatePrintedSize(text, scale, encoding).x);
		}
		else
		{
			lineWidth = Mathf.RoundToInt((float)lineWidth / scale);
		}
		if (mFont == null || text == null || !mFont.isValid)
		{
			return;
		}
		mColors.Clear();
		mColors.Add(color);
		Vector2 vector = Vector2.one * scale;
		int count = verts.Count;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = mFont.charSize + mSpacingY;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Vector2 zero3 = Vector2.zero;
		Vector2 zero4 = Vector2.zero;
		float num6 = mUVRect.width / (float)mFont.texWidth;
		float num7 = mUVRect.height / (float)mFont.texHeight;
		int i = 0;
		for (int length = text.Length; i < length; i++)
		{
			char c = text[i];
			if (c == '\n')
			{
				if (num2 > num)
				{
					num = num2;
				}
				if (alignment != Alignment.Left)
				{
					Align(verts, count, alignment, (int)((float)num2 * scale), lineWidth);
					count = verts.Count;
				}
				num2 = 0;
				num3 += num5;
				num4 = 0;
				continue;
			}
			if (c < ' ')
			{
				num4 = 0;
				continue;
			}
			if (encoding && c == '{')
			{
				int num8 = TUITool.ParseSymbol(text, i, mColors);
				if (num8 > 0)
				{
					color = mColors[mColors.Count - 1];
					i += num8 - 1;
					continue;
				}
			}
			BMGlyph glyph = mFont.GetGlyph(c);
			if (glyph != null)
			{
				if (num4 != 0)
				{
					num2 += glyph.GetKerning(num4);
				}
				zero.x = vector.x * (float)(num2 + glyph.offsetX);
				zero.y = (0f - vector.y) * (float)(num3 + glyph.offsetY);
				zero2.x = zero.x + vector.x * (float)glyph.width;
				zero2.y = zero.y - vector.y * (float)glyph.height;
				zero3.x = mUVRect.xMin + num6 * (float)glyph.x;
				zero3.y = mUVRect.yMax - num7 * (float)glyph.y;
				zero4.x = zero3.x + num6 * (float)glyph.width;
				zero4.y = zero3.y - num7 * (float)glyph.height;
				triangles.Add(verts.Count);
				triangles.Add(verts.Count + 1);
				triangles.Add(verts.Count + 2);
				triangles.Add(verts.Count + 2);
				triangles.Add(verts.Count + 3);
				triangles.Add(verts.Count);
				verts.Add(new Vector3(zero2.x, zero.y));
				verts.Add(new Vector3(zero2.x, zero2.y));
				verts.Add(new Vector3(zero.x, zero2.y));
				verts.Add(new Vector3(zero.x, zero.y));
				uvs.Add(new Vector2(zero4.x, zero3.y));
				uvs.Add(new Vector2(zero4.x, zero4.y));
				uvs.Add(new Vector2(zero3.x, zero4.y));
				uvs.Add(new Vector2(zero3.x, zero3.y));
				cols.Add(color);
				cols.Add(color);
				cols.Add(color);
				cols.Add(color);
				num2 += mSpacingX + glyph.advance;
				num4 = c;
			}
		}
		if (alignment != Alignment.Left && count < verts.Count)
		{
			Align(verts, count, alignment, (int)((float)num2 * scale), lineWidth);
		}
	}

	// 0x294b0
	public string WrapText(string text, float maxWidth, bool multiline, bool encoding)
	{
		if (encoding)
		{
			text = TUITool.StripSymbols(text, false);
		}
		int num = Mathf.RoundToInt(maxWidth);
		if (num < 1)
		{
			return text;
		}
		StringBuilder s = new StringBuilder();
		int length = text.Length;
		int num2 = num;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		bool flag = true;
		while (num5 < length)
		{
			char c = text[num5];
			if (c == '\n')
			{
				if (!multiline)
				{
					break;
				}
				num2 = num;
				if (num4 < num5)
				{
					s.Append(text.Substring(num4, num5 - num4 + 1));
				}
				else
				{
					s.Append(c);
				}
				flag = true;
				num4 = num5 + 1;
				num3 = 0;
			}
			else
			{
				if (c == ' ' && num3 != 32 && num4 < num5)
				{
					s.Append(text.Substring(num4, num5 - num4 + 1));
					flag = false;
					num4 = num5 + 1;
					num3 = c;
				}
				if (encoding && c == '{' && num5 + "{color}".Length - 1 < length)
				{
					if (text.Substring(num5, "{color}".Length).Equals("{color}"))
					{
						num5 += "{color}".Length;
						continue;
					}
					if (num5 + "{color:".Length + 8 < length && text.Substring(num5, "{color:".Length).Equals("{color:") && text[num5 + "{color:".Length + 8] == '}')
					{
						num5 += "{color:".Length + 9;
						continue;
					}
				}
				BMGlyph glyph = mFont.GetGlyph(c);
				if (glyph != null)
				{
					int num6 = mSpacingX + ((num3 == 0) ? glyph.advance : (glyph.advance + glyph.GetKerning(num3)));
					num2 -= num6;
					if (num2 < 0)
					{
						if (!flag && multiline)
						{
							flag = true;
							num5 = num4 - 1;
							num3 = 0;
							num2 = num;
							if (!multiline)
							{
								break;
							}
							EndLine(ref s);
						}
						else
						{
							s.Append(text.Substring(num4, Mathf.Max(0, num5 - num4)));
							if (!multiline)
							{
								num4 = num5;
								break;
							}
							EndLine(ref s);
							flag = true;
							if (c == ' ')
							{
								num4 = num5 + 1;
							}
							else
							{
								num4 = num5;
							}
							num2 = num;
							num3 = 0;
						}
					}
					else
					{
						num3 = c;
					}
				}
			}
			num5++;
		}
		if (num4 < num5)
		{
			s.Append(text.Substring(num4, num5 - num4));
		}
		return s.ToString();
	}

	// 0x29a20
	public Vector2 CalculatePrintedSize(string text, float scale, bool encoding)
	{
		Vector2 zero = Vector2.zero;
		if (mFont != null && mFont.isValid && !string.IsNullOrEmpty(text))
		{
			if (encoding)
			{
				text = TUITool.StripSymbols(text, true);
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int previousChar = 0;
			int num4 = mFont.charSize + mSpacingY;
			int i = 0;
			for (int length = text.Length; i < length; i++)
			{
				char c = text[i];
				if (c == '\n')
				{
					if (num2 > num)
					{
						num = num2;
					}
					num2 = 0;
					num3 += num4;
					previousChar = 0;
				}
				else if (c < ' ')
				{
					previousChar = 0;
				}
				else
				{
					BMGlyph glyph = mFont.GetGlyph(c);
					if (glyph != null)
					{
						num2 += mSpacingX + ((previousChar == 0) ? glyph.advance : (glyph.advance + glyph.GetKerning(previousChar)));
						previousChar = c;
					}
				}
			}
			zero.x = (float)((num2 <= num) ? num : num2) / scale;
			zero.y = (float)(num3 + num4) / scale;
		}
		return zero;
	}

	// 0x29d3c
	protected static void EndLine(ref StringBuilder s)
	{
		int num = s.Length - 1;
		if (num > 0 && s[num] == ' ')
		{
			s[num] = '\n';
		}
		else
		{
			s.Append('\n');
		}
	}

	// 0x29dd0
	protected void Align(List<Vector3> verts, int indexOffset, Alignment alignment, int x, int lineWidth)
	{
		if (alignment != Alignment.Left && mFont.charSize > 0)
		{
			float num = ((alignment != Alignment.Right) ? ((float)(lineWidth - x) * 0.5f) : ((float)(lineWidth - x)));
			if (num < 0f)
			{
				num = 0f;
			}
			for (int i = indexOffset; i < verts.Count; i++)
			{
				Vector3 value = verts[i];
				value.x += num;
				verts[i] = value;
			}
		}
	}

	// 0x29f84
	public void LoadBMFont()
	{
		if (null != fontTxt)
		{
			BMFont.Reader.Load(mFont, name, fontTxt.bytes);
		}
	}

	// 0x29ff8
	private void Update()
	{
		if (m_reload)
		{
			LoadBMFont();
			m_reload = false;
		}
	}
}
