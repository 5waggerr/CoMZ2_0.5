using System.Collections;
using System.IO;
using System.Xml;
using UnityEngine;

public class FileControl
{
	protected Hashtable hashtable;

	// 0xa7790
	public void Add(string key, object value)
	{
		if (hashtable == null)
		{
			hashtable = new Hashtable();
		}
		if (hashtable.ContainsKey(key))
		{
			hashtable[key] = value;
		}
		else
		{
			hashtable.Add(key, value);
		}
	}

	// 0xa7850
	public object Get(string key)
	{
		return hashtable[key];
	}

	// 0xa789c
	protected void Remove(string key)
	{
		if (hashtable != null && hashtable.ContainsKey(key))
		{
			hashtable.Remove(key);
		}
	}

	// 0xa7910
	public void Save(string path)
	{
		string path2 = path.Substring(0, path.LastIndexOf("/"));
		if (!Directory.Exists(path2))
		{
			Directory.CreateDirectory(path2);
		}
		Stream stream = File.Open(path, FileMode.Create);
		BinaryWriter binaryWriter = new BinaryWriter(stream);
		binaryWriter.Write(ToXml(hashtable).OuterXml);
		binaryWriter.Close();
		stream.Close();
		Debug.Log(path + "-Save Success!");
	}

	// 0xa7a38
	public void Load(string path)
	{
		Stream stream = File.Open(path, FileMode.Open);
		BinaryReader binaryReader = new BinaryReader(stream);
		string xml = binaryReader.ReadString();
		binaryReader.Close();
		stream.Close();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		hashtable = ToHashTable(xmlDocument);
		Debug.Log(path + "-Load Success!");
	}

	// 0xa7b48
	private static Hashtable ToHashTable(XmlDocument xmlDoc)
	{
		Hashtable hashtable = new Hashtable();
		foreach (XmlNode childNode in xmlDoc.DocumentElement.ChildNodes)
		{
			hashtable.Add(childNode.Name, childNode.InnerText);
		}
		return hashtable;
	}

	// 0xa7e2c
	private static XmlDocument ToXml(Hashtable hashtable)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Config");
		xmlDocument.AppendChild(xmlElement);
		foreach (string key in hashtable.Keys)
		{
			XmlElement xmlElement2 = xmlDocument.CreateElement(key);
			xmlElement2.InnerText = hashtable[key].ToString();
			xmlElement.AppendChild(xmlElement2);
		}
		return xmlDocument;
	}

	// 0xa8188
	public static string ColorToString(Color color)
	{
		return color.r + ":" + color.g + ":" + color.b + ":" + color.a;
	}

	// 0xa82e4
	public static Color StringToColor(string str)
	{
		string[] array = str.Split(':');
		float r = float.Parse(array[0]);
		float g = float.Parse(array[1]);
		float b = float.Parse(array[2]);
		float a = float.Parse(array[3]);
		return new Color(r, g, b, a);
	}

	// 0xa8498
	public static string Vector3ToString(Vector3 vec)
	{
		return vec.x + ":" + vec.y + ":" + vec.z;
	}

	// 0xa85a4
	public static Vector3 StringToVector3(string str)
	{
		string[] array = str.Split(':');
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		return new Vector3(x, y, z);
	}
}
