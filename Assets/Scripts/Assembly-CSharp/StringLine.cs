public class StringLine
{
	// 0xd81ec
	public string content = string.Empty;

	// 0xd8234
	public string AddString(string val)
	{
		if (content != string.Empty)
		{
			content = content + "\t" + val;
		}
		else
		{
			content = val;
		}
		return content;
	}
}
