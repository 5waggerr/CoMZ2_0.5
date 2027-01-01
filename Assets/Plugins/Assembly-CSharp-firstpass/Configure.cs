using System.Collections;

public class Configure
{
	private enum ValueType
	{
		Single = 0,
		Array = 1,
		Array2 = 2
	}

	private class Value
	{
		public string key;

		public ValueType type;

		public string val_single;

		// 0x68b8
		public ArrayList val_array = new ArrayList();

		public ArrayList val_array2 = new ArrayList();

		public string comment1;

		public string comment2;
	}

	private class Section
	{
		public string section;

		public string comment1;

		public string comment2;

		// 0x6954
		public ArrayList values = new ArrayList();
	}

	// 0x4810
	public ArrayList m_configure = new ArrayList();

	// 0x4874
	public bool Load(string data)
	{
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		ArrayList arrayList3 = new ArrayList();
		int length = data.Length;
		int num = 0;
		string text = string.Empty;
		while (true)
		{
			while (num < length && (data[num] == '\r' || data[num] == '\n'))
			{
				num++;
			}
			int num2 = num;
			if (num >= length)
			{
				break;
			}
			int num3;
			do
			{
				num3 = num2;
				num2 = num3 + 1;
			}
			while (num2 < length && data[num2] != '\r' && data[num2] != '\n');
			string text2 = data.Substring(num, num2 - num);
			string text3 = string.Empty;
			int num4 = text2.IndexOf('#');
			if (num4 != -1)
			{
				text3 = text2.Substring(num4 + 1);
				text2 = text2.Substring(0, num4);
			}
			string text4 = text2.Trim();
			num = num3 + 2;
			if (text4.Length < 1)
			{
				if (text3.Length > 0)
				{
					text = text3;
				}
			}
			else
			{
				arrayList.Add(text4);
				arrayList2.Add(text.Trim());
				arrayList3.Add(text3.Trim());
				text = string.Empty;
			}
		}
		string section = string.Empty;
		for (int i = 0; i < arrayList.Count; i++)
		{
			int index = i;
			string text5 = arrayList[i] as string;
			if (text5.Length > 2 && text5[0] == '[' && text5[text5.Length - 1] == ']')
			{
				section = text5.Substring(1, text5.Length - 2);
				AddSection(section, arrayList2[i] as string, arrayList3[i] as string);
				continue;
			}
			int num5 = text5.IndexOf('=');
			if (num5 == -1)
			{
				continue;
			}
			string key = text5.Substring(0, num5).Trim();
			string text6 = text5.Substring(num5 + 1).Trim();
			if (text6 == "(")
			{
				ArrayList arrayList4 = new ArrayList();
				while (true)
				{
					i++;
					if (i >= arrayList.Count)
					{
						break;
					}
					string text7 = arrayList[i] as string;
					if (text7[0] == ')')
					{
						break;
					}
					if (text7.Length < 3)
					{
						return false;
					}
					if (text7[0] != '(')
					{
						return false;
					}
					if (text7[text7.Length - 1] != ')')
					{
						return false;
					}
					arrayList4.Add(text7.Substring(1, text7.Length - 2));
				}
				AddValueArray2(section, key, arrayList4, arrayList2[index] as string, arrayList3[index] as string);
			}
			else if (text6.Length > 2 && text6[0] == '(' && text6[text6.Length - 1] == ')')
			{
				AddValueArray(section, key, text6.Substring(1, text6.Length - 2), arrayList2[i] as string, arrayList3[i] as string);
			}
			else
			{
				AddValueSingle(section, key, text6, arrayList2[i] as string, arrayList3[i] as string);
			}
		}
		return true;
	}

	// 0x5334
	public string Save()
	{
		string text = string.Empty;
		for (int i = 0; i < m_configure.Count; i++)
		{
			Section section = m_configure[i] as Section;
			if (section.comment1.Length > 0)
			{
				text += string.Format("#{0}\n", section.comment1);
			}
			text += string.Format("[{0}]", section.section);
			if (section.comment2.Length > 1)
			{
				text += string.Format("\t#{0}", section.comment2);
			}
			text += "\n";
			for (int j = 0; j < section.values.Count; j++)
			{
				Value value = section.values[j] as Value;
				if (value.comment1.Length > 0)
				{
					text += string.Format("#{0}\n", value.comment1);
				}
				if (value.type == ValueType.Single)
				{
					text += string.Format("{0} = {1}", value.key, value.val_single);
					if (value.comment2.Length > 1)
					{
						text += string.Format("\t#{0}", value.comment2);
					}
					text += "\n";
				}
				else if (value.type == ValueType.Array)
				{
					text += string.Format("{0} = (", value.key);
					for (int k = 0; k < value.val_array.Count; k++)
					{
						text = ((k != value.val_array.Count - 1) ? (text + value.val_array[k] + " ") : (text + value.val_array[k]));
					}
					text += ")";
					if (value.comment2.Length > 1)
					{
						text += string.Format("\t#{0}", value.comment2);
					}
					text += "\n";
				}
				else if (value.type == ValueType.Array2)
				{
					text += string.Format("{0} = (", value.key);
					if (value.comment2.Length > 1)
					{
						text += string.Format("\t#{0}", value.comment2);
					}
					text += "\n";
					for (int l = 0; l < value.val_array2.Count; l++)
					{
						text += "\t(";
						ArrayList arrayList = value.val_array2[l] as ArrayList;
						for (int m = 0; m < arrayList.Count; m++)
						{
							text = ((m != arrayList.Count - 1) ? (text + arrayList[m] + " ") : (text + arrayList[m]));
						}
						text += ")\n";
					}
					text += ")\n";
				}
			}
			text += "\n\n";
		}
		return text;
	}

	// 0x5a38
	public string GetSingle(string section, string key)
	{
		Value value = GetValue(section, key);
		if (value == null)
		{
			return null;
		}
		if (value.type != ValueType.Single)
		{
			return null;
		}
		return value.val_single;
	}

	// 0x5aa8
	public int CountArray(string section, string key)
	{
		Value value = GetValue(section, key);
		if (value == null)
		{
			return -1;
		}
		if (value.type != ValueType.Array)
		{
			return -1;
		}
		return value.val_array.Count;
	}

	// 0x5b28
	public string GetArray(string section, string key, int i)
	{
		Value value = GetValue(section, key);
		if (value == null)
		{
			return null;
		}
		if (value.type != ValueType.Array)
		{
			return null;
		}
		if (i < 0 || i >= value.val_array.Count)
		{
			return null;
		}
		return value.val_array[i] as string;
	}

	// 0x5c24
	public int CountArray2(string section, string key)
	{
		Value value = GetValue(section, key);
		if (value == null)
		{
			return -1;
		}
		if (value.type != ValueType.Array2)
		{
			return -1;
		}
		return value.val_array2.Count;
	}

	// 0x5ca4
	public int CountArray2(string section, string key, int i)
	{
		Value value = GetValue(section, key);
		if (value == null)
		{
			return -1;
		}
		if (value.type != ValueType.Array2)
		{
			return -1;
		}
		if (i < 0 || i >= value.val_array2.Count)
		{
			return -1;
		}
		ArrayList arrayList = value.val_array2[i] as ArrayList;
		return arrayList.Count;
	}

	// 0x5db0
	public string GetArray2(string section, string key, int i, int j)
	{
		Value value = GetValue(section, key);
		if (value == null)
		{
			return null;
		}
		if (value.type != ValueType.Array2)
		{
			return null;
		}
		if (i < 0 || i >= value.val_array2.Count)
		{
			return null;
		}
		ArrayList arrayList = value.val_array2[i] as ArrayList;
		if (j < 0 || j >= arrayList.Count)
		{
			return null;
		}
		return arrayList[j] as string;
	}

	// 0x5f38
	public bool SetSingle(string section, string key, string val)
	{
		Value value = GetValue(section, key);
		if (value == null)
		{
			return false;
		}
		if (value.type != ValueType.Single)
		{
			return false;
		}
		value.val_single = val;
		return true;
	}

	// 0x5fb4
	public bool SetArray(string section, string key, ArrayList val)
	{
		Value value = GetValue(section, key);
		if (value == null)
		{
			return false;
		}
		if (value.type != ValueType.Array)
		{
			return false;
		}
		value.val_array = val;
		return true;
	}

	// 0x6030
	public bool SetArray2(string section, string key, ArrayList val)
	{
		Value value = GetValue(section, key);
		if (value == null)
		{
			return false;
		}
		if (value.type != ValueType.Array2)
		{
			return false;
		}
		value.val_array2 = val;
		return true;
	}

	// 0x60ac
	private Section GetSection(string section)
	{
		for (int i = 0; i < m_configure.Count; i++)
		{
			Section section2 = m_configure[i] as Section;
			if (section2.section == section)
			{
				return section2;
			}
		}
		return null;
	}

	// 0x617c
	private Value GetValue(string section, string key)
	{
		Section section2 = GetSection(section);
		if (section2 == null)
		{
			return null;
		}
		for (int i = 0; i < section2.values.Count; i++)
		{
			Value value = section2.values[i] as Value;
			if (value.key == key)
			{
				return value;
			}
		}
		return null;
	}

	// 0x6288
	public bool AddSection(string section, string comment1, string comment2)
	{
		if (GetSection(section) != null)
		{
			return false;
		}
		Section section2 = new Section();
		section2.section = section;
		section2.comment1 = comment1;
		section2.comment2 = comment2;
		m_configure.Add(section2);
		return true;
	}

	// 0x6368
	public bool AddValueSingle(string section, string key, string value, string comment1, string comment2)
	{
		Section section2 = GetSection(section);
		if (section2 == null)
		{
			return false;
		}
		if (GetValue(section, key) != null)
		{
			return false;
		}
		Value value2 = new Value();
		value2.key = key;
		value2.type = ValueType.Single;
		value2.val_single = value;
		value2.comment1 = comment1;
		value2.comment2 = comment2;
		section2.values.Add(value2);
		return true;
	}

	// 0x645c
	public bool AddValueArray(string section, string key, string line, string comment1, string comment2)
	{
		Section section2 = GetSection(section);
		if (section2 == null)
		{
			return false;
		}
		if (GetValue(section, key) != null)
		{
			return false;
		}
		Value value = new Value();
		value.key = key;
		value.type = ValueType.Array;
		value.comment1 = comment1;
		value.comment2 = comment2;
		line = line.Replace('\t', ' ');
		while (true)
		{
			line = line.Trim();
			int num = line.IndexOf(' ');
			if (num == -1)
			{
				break;
			}
			string value2 = line.Substring(0, num);
			line = line.Substring(num + 1);
			value.val_array.Add(value2);
		}
		line = line.Trim();
		if (line.Length > 0)
		{
			value.val_array.Add(line);
		}
		section2.values.Add(value);
		return true;
	}

	// 0x6618
	public bool AddValueArray2(string section, string key, ArrayList lines, string comment1, string comment2)
	{
		Section section2 = GetSection(section);
		if (section2 == null)
		{
			return false;
		}
		if (GetValue(section, key) != null)
		{
			return false;
		}
		Value value = new Value();
		value.key = key;
		value.type = ValueType.Array2;
		value.comment1 = comment1;
		value.comment2 = comment2;
		for (int i = 0; i < lines.Count; i++)
		{
			ArrayList arrayList = new ArrayList();
			string text = lines[i] as string;
			text = text.Replace('\t', ' ');
			while (true)
			{
				text = text.Trim();
				int num = text.IndexOf(' ');
				if (num == -1)
				{
					break;
				}
				string value2 = text.Substring(0, num);
				text = text.Substring(num + 1);
				arrayList.Add(value2);
			}
			text = text.Trim();
			if (text.Length > 0)
			{
				arrayList.Add(text);
			}
			value.val_array2.Add(arrayList);
		}
		section2.values.Add(value);
		return true;
	}
}
