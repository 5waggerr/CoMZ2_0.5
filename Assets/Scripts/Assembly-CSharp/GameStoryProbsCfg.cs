public class GameStoryProbsCfg : GameProbsCfg
{
	public int level;

	public int weight;

	public string image_name;

	// 0xde51c
	public GameStoryProbsCfg()
	{
		image_name = string.Empty;
		prob_name = string.Empty;
		prob_type = ProbType.GameStory;
	}
}
