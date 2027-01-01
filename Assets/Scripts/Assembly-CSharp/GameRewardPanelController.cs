using System.Collections.Generic;
using UnityEngine;

public class GameRewardPanelController : UIPanelController
{
	public GameObject reward_item;

	public GameObject reward_scoller_root;

	public TUIScrollerEx reward_scoller;

	// 0x1100c0
	private void Start()
	{
	}

	// 0x1100ec
	private void Update()
	{
	}

	// 0x110118
	public void ResetGameReward(List<GameReward> reward_list)
	{
		float num = -90f;
		foreach (GameReward item in reward_list)
		{
			GameObject gameObject = Object.Instantiate(reward_item) as GameObject;
			gameObject.GetComponent<GameRewardItem>().SetReward(item.reward_frame, item.reward_count);
			gameObject.transform.parent = reward_scoller_root.transform;
			gameObject.transform.localPosition = new Vector3(num, -18f, -1f);
			num += 45f;
		}
	}
}
