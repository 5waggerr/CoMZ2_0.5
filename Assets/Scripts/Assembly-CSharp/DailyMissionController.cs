using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class DailyMissionController : MissionController
{
	// 0xfecdc
	public float mission_life = 5f;

	private float last_mission_life = 5f;

	private float mission_life_total = 5f;

	[DebuggerHidden]
	// 0xfed58, 0x175ed0, 0x176924
	public override IEnumerator Start()
	{
		InitMissionController();
		mission_type = MissionType.Daily;
		CaculateDifficulty();
		yield return 1;
		PlayerController player = GameSceneController.Instance.player_controller;
		while (player == null)
		{
			yield return 1;
			player = GameSceneController.Instance.player_controller;
		}
		List<EnemyWaveInfo> EnemyWaveInfo_Set = null;
		foreach (int level in GameConfig.Instance.EnemyWaveInfo_Daily_Set.Keys)
		{
			if (GameSceneController.Instance.MissionLevel <= level)
			{
				EnemyWaveInfo_Set = GameConfig.Instance.EnemyWaveInfo_Daily_Set[level].wave_info_list;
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
			int index = Random.Range(0, EnemyWaveInfo_Set.Count);
			EnemyWaveInfo wave = EnemyWaveInfo_Set[index];
			foreach (EnemySpawnInfo spawn_info in wave.spawn_info_list)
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
						GameObject grave = FindClosedGrave(player.transform.position);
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

	// 0xfeda0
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

	// 0xfeea0
	public override void CaculateDifficulty()
	{
		mission_life = (mission_life_total = GameSceneController.Instance.enemy_standard_reward_total);
	}
}
