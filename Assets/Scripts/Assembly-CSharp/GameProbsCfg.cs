public class GameProbsCfg
{
	public enum ProbType
	{
		None = 0,
		WeaponIntensifier = 1,
		WeaponFragment = 2,
		GameStory = 3
	}

	public ProbType prob_type;

	// 0xde4d4
	public string prob_name = string.Empty;
}
