using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class CleanerMissionController : MissionController
{
	// 0xfea98
	public float mission_life = 5f;

	private float mission_life_total = 5f;

	private float last_mission_life = 5f;

	// 0xfeb14, 0x17529c
	[DebuggerHidden]
	public override IEnumerator Start()
	{
		InitMissionController();
		mission_type = MissionType.Cleaner;
		CaculateDifficulty();
		yield return 1;
		PlayerController player_controller = GameSceneController.Instance.player_controller;
		while (player_controller == null)
		{
			yield return 1;
			player_controller = GameSceneController.Instance.player_controller;
		}
		List<EnemyWaveInfo> list = null;
		foreach (int key in GameConfig.Instance.EnemyWaveInfo_Normal_Set.Keys)
		{
			if (GameSceneController.Instance.MissionLevel <= key)
			{
				list = GameConfig.Instance.EnemyWaveInfo_Normal_Set[key].wave_info_list;
				break;
			}
		}
		while (GameSceneController.Instance.GamePlayingState == PlayingState.CG)
		{
			yield return 1;
		}
		yield return new WaitForSeconds(4f);
		while (mission_life > 0f)
		{
			int index = Random.Range(0, list.Count);
			EnemyWaveInfo info = list[index];
			foreach (EnemySpawnInfo spawn_info in info.spawn_info_list)
			{
				if (mission_life <= 0f)
				{
					mission_life = 0f;
					break;
				}
				EnemyType EType = spawn_info.EType;
				int Count = spawn_info.Count;
				SpawnFromType From = spawn_info.From;
				for (int i = 0; i < Count; i++)
				{
					while (GameSceneController.Instance.Enemy_Set.Count >= 8)
					{
						yield return new WaitForSeconds(1f);
					}
					if (mission_life <= 0f)
					{
						mission_life = 0f;
						break;
					}
					if (From == SpawnFromType.Grave)
					{
						GameObject grave = FindClosedGrave(player_controller.transform.position);
						SpwanZombiesFromGrave(EType, grave);
						yield return new WaitForSeconds(1f);
					}
					else if (From == SpawnFromType.Nest)
					{
						SpwanZombiesFromNest(EType, zombie_nest_array[Random.Range(0, zombie_nest_array.Length)]);
						yield return new WaitForSeconds(1f);
					}
				}
			}
		}
		MissionFinished();
	}

	// 0xfeb5c
	private void Update()
	{
		if (!is_mission_finished && last_mission_life != mission_life)
		{
			last_mission_life = mission_life;
			if (last_mission_life < 0f)
			{
				last_mission_life = 0f;
			}
			GameSceneController.Instance.game_main_panel.clean_panel.SetMissionBar(1f - last_mission_life / mission_life_total);
		}
	}

	// 0xfec5c
	public override void CaculateDifficulty()
	{
		mission_life = GameSceneController.Instance.enemy_standard_reward_total;
		mission_life_total = GameSceneController.Instance.enemy_standard_reward_total;
	}
}
