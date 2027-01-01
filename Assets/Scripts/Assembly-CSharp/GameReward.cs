public class GameReward
{
	public enum GameRewardType
	{
		NONE = 0,
		CASH = 1,
		CRYSTAL = 2,
		VOUCHER = 3,
		AVATAR = 4,
		WEAPONFRAGMENT = 5
	}

	public GameRewardType reward_type;

	public string reward_frame = string.Empty;

	public int reward_count;

	// 0x110024
	public GameReward(GameRewardType type, string frame, int count)
	{
		reward_type = type;
		reward_frame = frame;
		reward_count = count;
	}
}
