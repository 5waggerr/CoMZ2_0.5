using System.IO;
using UnityEngine;

public class Utils
{
	private static string m_SavePath;

	private static string m_DataPath;

	// 0x69e4
	static Utils()
	{
		m_SavePath = Application.persistentDataPath;
		m_DataPath = Application.dataPath;
		if (m_SavePath[m_SavePath.Length - 1] != '/')
		{
			m_SavePath += "/";
		}
		if (m_DataPath[m_DataPath.Length - 1] != '/')
		{
			m_DataPath += "/";
		}
	}

	// 0x6b70
	public static string SavePath()
	{
		return m_SavePath;
	}

	// 0x6bac
	public static string DataPath()
	{
		return m_DataPath;
	}

	// 0x6be8
	public static string LoadResourcesFileForText(string filename)
	{
		TextAsset textAsset = Resources.Load(filename, typeof(TextAsset)) as TextAsset;
		if (textAsset != null)
		{
			return textAsset.text;
		}
		return string.Empty;
	}

	// 0x6ca4
	public static void FileWriteString(string FileName, string WriteString)
	{
		try
		{
			FileStream fileStream = new FileStream(FileName, FileMode.Create, FileAccess.ReadWrite);
			StreamWriter streamWriter = new StreamWriter(fileStream);
			streamWriter.Write(WriteString);
			streamWriter.Flush();
			streamWriter.Close();
			fileStream.Close();
		}
		catch
		{
			Debug.Log("File write error:" + FileName);
		}
	}

	// 0x6dc0
	public static bool FileReadString(string FileName, ref string content)
	{
		if (!File.Exists(FileName))
		{
			Debug.LogError("file: " + FileName + " is not exist!");
			return false;
		}
		try
		{
			FileStream fileStream = new FileStream(FileName, FileMode.Open);
			StreamReader streamReader = new StreamReader(fileStream);
			content = streamReader.ReadToEnd();
			streamReader.Close();
			fileStream.Close();
		}
		catch
		{
			Debug.Log("Load" + FileName + " error");
		}
		return true;
	}
}
