using System.Collections.Generic;
using CoMZ2;
using UnityEngine;

public class QuestInfo
{
	// 0x10c69c
	public int index = -1;

	public string scene_name = string.Empty;

	public MissionType mission_type;

	public string mission_tag = string.Empty;

	public bool is_side_quest = true;

	public AvatarType avatar = AvatarType.None;

	public string reward_prob = string.Empty;

	public EnemyType boss_type = EnemyType.E_FATCOOK;

	public bool camera_roam_enable;

	// 0x10c730
	public bool RandomQuestScene()
	{
		List<string> list = null;
		switch (mission_type)
		{
		case MissionType.Cleaner:
			list = GameConfig.Instance.clean_mission_list;
			break;
		case MissionType.Time_ALive:
			list = GameConfig.Instance.time_mission_list;
			break;
		case MissionType.Npc_Resources:
			list = GameConfig.Instance.res_mission_list;
			break;
		case MissionType.Npc_Convoy:
			list = GameConfig.Instance.convoy_mission_list;
			break;
		case MissionType.Boss:
			list = GameConfig.Instance.boss_mission_list;
			break;
		case MissionType.Daily:
			list = GameConfig.Instance.daily_mission_list;
			break;
		}
		if (list != null)
		{
			mission_tag = list[0];
			if (scene_name == string.Empty)
			{
				scene_name = list[Random.Range(1, list.Count)];
			}
			return true;
		}
		return false;
	}
}
