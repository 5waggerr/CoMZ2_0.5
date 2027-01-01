using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class TimeKillMissionController : MissionController
{
	public int cur_kill_count;

	// 0x100198
	public int target_kill_count = 10;

	public float mission_life_time = 50f;

	protected bool mission_started;

	private float last_update_info_time;

	private float update_info_rate = 0.5f;

	// 0x100204, 0x179744
	[DebuggerHidden]
	public override IEnumerator Start()
	{
		InitMissionController();
		CaculateDifficulty();
		yield return 1;
		PlayerController player = GameSceneController.Instance.player_controller;
		while (player == null)
		{
			yield return 1;
			player = GameSceneController.Instance.player_controller;
		}
		List<EnemyWaveInfo> mission_waves = null;
		foreach (int key in GameConfig.Instance.EnemyWaveInfo_Normal_Set.Keys)
		{
			if (GameSceneController.Instance.MissionLevel <= key)
			{
				mission_waves = GameConfig.Instance.EnemyWaveInfo_Normal_Set[key].wave_info_list;
				break;
			}
		}
		yield return new WaitForSeconds(4f);
		mission_started = true;
		while (mission_life_time > 0f)
		{
			int index = Random.Range(0, mission_waves.Count);
			EnemyWaveInfo wave = mission_waves[index];
			foreach (EnemySpawnInfo spawn_info in wave.spawn_info_list)
			{
				EnemyType EType = spawn_info.EType;
				int Count = spawn_info.Count;
				SpawnFromType From = spawn_info.From;
				for (int i = 0; i < Count; i++)
				{
					while (GameSceneController.Instance.Enemy_Set.Count >= 8)
					{
						yield return new WaitForSeconds(1f);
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
					if (mission_life_time <= 0f)
					{
						break;
					}
				}
				if (mission_life_time <= 0f)
				{
					break;
				}
			}
		}
		UnityEngine.Debug.Log("Mission Life Over~");
	}

	// 0x10024c
	private void Update()
	{
		if (mission_started && !is_mission_finished)
		{
			if (mission_life_time <= 0f)
			{
				MissionFinished();
				return;
			}
			mission_life_time -= Time.deltaTime;
			if (Time.time - last_update_info_time >= update_info_rate)
			{
				last_update_info_time = Time.time;
			}
		}
	}

	// 0x100338
	public override void CaculateDifficulty()
	{
		mission_life_time = 50 + GameData.Instance.day_level * 2;
		target_kill_count = 10 + GameData.Instance.day_level * 2;
	}

	// 0x1003c0
	public void UpdatePanelInfo()
	{
	}

	// 0x1003ec
	public void KillSomeOne(int count)
	{
		cur_kill_count += count;
		if (cur_kill_count >= target_kill_count)
		{
			MissionFinished();
		}
	}
}
