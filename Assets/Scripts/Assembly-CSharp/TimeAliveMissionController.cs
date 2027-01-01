using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class TimeAliveMissionController : MissionController
{
	// 0xffea0
	public float mission_life_time = 50f;

	protected bool mission_started;

	private float last_update_info_time;

	private float update_info_rate = 0.3f;

	// 0xfff04, 0x178b44
	[DebuggerHidden]
	public override IEnumerator Start()
	{
		InitMissionController();
		mission_type = MissionType.Time_ALive;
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
		while (GameSceneController.Instance.GamePlayingState == PlayingState.CG)
		{
			yield return 1;
		}
		mission_started = true;
		yield return new WaitForSeconds(1f);
		while (mission_life_time > 0f)
		{
			int index = UnityEngine.Random.Range(0, mission_waves.Count);
			EnemyWaveInfo wave = mission_waves[index];
			foreach (EnemySpawnInfo spawn_info in wave.spawn_info_list)
			{
				if (mission_life_time <= 0f)
				{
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
					if (mission_life_time <= 0f)
					{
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
						SpwanZombiesFromNest(EType, zombie_nest_array[UnityEngine.Random.Range(0, zombie_nest_array.Length)]);
						yield return new WaitForSeconds(1f);
					}
				}
			}
		}
		UnityEngine.Debug.Log("Mission Life Over~");
	}

	// 0xfff4c
	private void Update()
	{
		if (GameSceneController.Instance.GamePlayingState != PlayingState.CG && mission_started && !is_mission_finished)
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
				TimeSpan timeSpan = TimeSpan.FromSeconds(Mathf.FloorToInt(mission_life_time));
				GameSceneController.Instance.game_main_panel.time_alive_panel.SetContent(timeSpan.Minutes.ToString("d2") + ":" + timeSpan.Seconds.ToString("d2"));
			}
		}
	}

	// 0x100150
	public override void CaculateDifficulty()
	{
		mission_life_time = 90f;
	}
}
