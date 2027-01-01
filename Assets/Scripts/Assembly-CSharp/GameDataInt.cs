public class GameDataInt
{
	public string data = string.Empty;

	// 0xd82b8
	public GameDataInt(int val)
	{
		data = Encipher(val.ToString());
	}

	// 0xd8318
	private string Decrypt()
	{
		return Encipher(data);
	}

	// 0xd8350
	private string Encipher(string data_encipher)
	{
		int num = 71;
		char[] array = data_encipher.ToCharArray();
		char[] array2 = data_encipher.ToCharArray();
		char[] array3 = new char[2];
		array3[1] = '\0';
		for (int i = 0; i < array.Length; i++)
		{
			array3[0] = array[i];
			string s = new string(array3);
			int num2 = char.ConvertToUtf32(s, 0);
			num2 ^= num;
			array2[i] = char.ConvertFromUtf32(num2)[0];
		}
		return new string(array2);
	}

	// 0xd84a0
	public override string ToString()
	{
		return Decrypt();
	}

	// 0xd84d4
	public int GetIntVal()
	{
		return int.Parse(Decrypt());
	}

	// 0xd850c
	public static GameDataInt operator +(GameDataInt c1, int c2)
	{
		int val = int.Parse(c1.Decrypt()) + c2;
		return new GameDataInt(val);
	}

	// 0xd857c
	public static GameDataInt operator -(GameDataInt c1, int c2)
	{
		int val = int.Parse(c1.Decrypt()) - c2;
		return new GameDataInt(val);
	}

	// 0xd85ec
	public static bool operator >=(GameDataInt c1, int c2)
	{
		int num = int.Parse(c1.Decrypt());
		return num >= c2;
	}

	// 0xd8648
	public static bool operator <=(GameDataInt c1, int c2)
	{
		int num = int.Parse(c1.Decrypt());
		return num <= c2;
	}

	// 0xd86a4
	public static bool operator >(GameDataInt c1, int c2)
	{
		int num = int.Parse(c1.Decrypt());
		return num > c2;
	}

	// 0xd86f4
	public static bool operator <(GameDataInt c1, int c2)
	{
		int num = int.Parse(c1.Decrypt());
		return num < c2;
	}
}
