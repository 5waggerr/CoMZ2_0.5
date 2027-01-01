using System;
using UnityEngine;

[Serializable]
public class BMFont
{
	public static class Reader
	{
		// 0x269c0
		public static void Load(BMFont font, string name, byte[] bytes)
		{
			font.mGlyphs = null;
			if (bytes == null)
			{
				return;
			}
			ByteReader byteReader = new ByteReader(bytes);
			char[] separator = new char[1] { ' ' };
			while (byteReader.canRead)
			{
				string text = byteReader.ReadLine();
				if (string.IsNullOrEmpty(text))
				{
					break;
				}
				string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
				if (array[0] == "char")
				{
					if (array.Length < 9)
					{
						Debug.LogError(string.Concat(new object[6] { "Unexpected number of entries for the 'char' field (", name, ", ", array.Length, "):\n", text }));
						break;
					}
					int index = GetInt(array[1]);
					BMGlyph glyph = font.GetGlyph(index, true);
					if (glyph != null)
					{
						glyph.x = GetInt(array[2]);
						glyph.y = GetInt(array[3]);
						glyph.width = GetInt(array[4]);
						glyph.height = GetInt(array[5]);
						glyph.offsetX = GetInt(array[6]);
						glyph.offsetY = GetInt(array[7]);
						glyph.advance = GetInt(array[8]);
					}
				}
				else if (array[0] == "kerning")
				{
					if (array.Length < 4)
					{
						Debug.LogError(string.Concat(new object[6] { "Unexpected number of entries for the 'kerning' field (", name, ", ", array.Length, "):\n", text }));
						break;
					}
					int previousChar = GetInt(array[1]);
					int index2 = GetInt(array[2]);
					int amount = GetInt(array[3]);
					BMGlyph glyph2 = font.GetGlyph(index2, true);
					if (glyph2 != null)
					{
						glyph2.SetKerning(previousChar, amount);
					}
				}
				else if (array[0] == "common")
				{
					if (array.Length < 6)
					{
						Debug.LogError(string.Concat(new object[6] { "Unexpected number of entries for the 'common' field (", name, ", ", array.Length, "):\n", text }));
						break;
					}
					font.mSize = GetInt(array[1]);
					font.mBase = GetInt(array[2]);
					font.mWidth = GetInt(array[3]);
					font.mHeight = GetInt(array[4]);
					if (GetInt(array[5]) != 1)
					{
						break;
					}
				}
				else if (array[0] == "page" && array.Length > 2)
				{
					font.mTextureName = GetString(array[2]).Replace("\"", string.Empty);
					font.mTextureName = font.mTextureName.Replace(".png", string.Empty);
					font.mTextureName = font.mTextureName.Replace(".tga", string.Empty);
				}
			}
		}

		// 0x271b4
		private static string GetString(string s)
		{
			int num = s.IndexOf('=');
			return (num == -1) ? string.Empty : s.Substring(num + 1);
		}

		// 0x2722c
		private static int GetInt(string s)
		{
			int result = 0;
			int.TryParse(GetString(s), out result);
			return result;
		}
	}

	[SerializeField]
	private BMGlyph[] mGlyphs;

	[SerializeField]
	private int mSize;

	[SerializeField]
	private int mBase;

	[SerializeField]
	private int mWidth;

	[SerializeField]
	private int mHeight;

	[SerializeField]
	private string mTextureName;

	public string TextureName
	{
		// 0x26448
		get
		{
			return mTextureName;
		}
		// 0x2647c
		set
		{
			mTextureName = value;
		}
	}

	public bool isValid
	{
		// 0x264b8
		get
		{
			return mGlyphs != null && mGlyphs.Length > 0;
		}
	}

	public int charSize
	{
		// 0x26518
		get
		{
			return mSize;
		}
		// 0x2654c
		set
		{
			mSize = value;
		}
	}

	public int baseOffset
	{
		// 0x26588
		get
		{
			return mBase;
		}
		// 0x265bc
		set
		{
			mBase = value;
		}
	}

	public int texWidth
	{
		// 0x265f8
		get
		{
			return mWidth;
		}
		// 0x2662c
		set
		{
			mWidth = value;
		}
	}

	public int texHeight
	{
		// 0x26668
		get
		{
			return mHeight;
		}
		// 0x2669c
		set
		{
			mHeight = value;
		}
	}

	public int glyphCount
	{
		// 0x266d8
		get
		{
			return (mGlyphs != null) ? mGlyphs.Length : 0;
		}
	}

	// 0x26728
	private int GetArraySize(int index)
	{
		if (index < 256)
		{
			return 256;
		}
		if (index < 65536)
		{
			return 65536;
		}
		if (index < 262144)
		{
			return 262144;
		}
		return 0;
	}

	// 0x2678c
	public BMGlyph GetGlyph(int index, bool createIfMissing)
	{
		if (mGlyphs == null)
		{
			if (!createIfMissing)
			{
				return null;
			}
			int arraySize = GetArraySize(index);
			if (arraySize == 0)
			{
				return null;
			}
			mGlyphs = new BMGlyph[arraySize];
		}
		if (index >= mGlyphs.Length)
		{
			if (!createIfMissing)
			{
				return null;
			}
			int arraySize2 = GetArraySize(index);
			if (arraySize2 == 0)
			{
				return null;
			}
			BMGlyph[] array = new BMGlyph[arraySize2];
			for (int i = 0; i < mGlyphs.Length; i++)
			{
				array[i] = mGlyphs[i];
			}
			mGlyphs = array;
		}
		BMGlyph bMGlyph = mGlyphs[index];
		if (bMGlyph == null && createIfMissing)
		{
			bMGlyph = new BMGlyph();
			mGlyphs[index] = bMGlyph;
		}
		return bMGlyph;
	}

	// 0x26948
	public BMGlyph GetGlyph(int index)
	{
		return GetGlyph(index, false);
	}

	// 0x26988
	public void Clear()
	{
		mGlyphs = null;
	}
}
