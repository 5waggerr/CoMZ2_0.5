using UnityEngine;

public class GameRewardItem : MonoBehaviour
{
	public TUIMeshSprite reward_frame;

	public TUILabel reward_count;

	// 0x10ff2c
	private void Start()
	{
	}

	// 0x10ff58
	private void Update()
	{
	}

	// 0x10ff84
	public void SetReward(string frame, int count)
	{
		reward_frame.texture = frame;
		if (count <= 1)
		{
			reward_count.Text = string.Empty;
		}
		else
		{
			reward_count.Text = count.ToString();
		}
	}
}
