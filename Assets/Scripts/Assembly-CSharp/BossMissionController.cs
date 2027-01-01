using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class BossMissionController : MissionController
{
	private float last_check_time;

	// 0xfe7f0
	private float check_rate = 1f;

	protected EnemyController boss;

	// 0xfe83c, 0x1740b8
	[DebuggerHidden]
	public override IEnumerator Start()
	{
		InitMissionController();
		mission_type = MissionType.Boss;
		CaculateDifficulty();
		yield return 1;
		PlayerController player_controller = GameSceneController.Instance.player_controller;
		while (player_controller == null)
		{
			yield return 1;
			player_controller = GameSceneController.Instance.player_controller;
		}
		string frame_name = GameConfig.Instance.EnemyConfig_Set[GameData.Instance.cur_quest_info.boss_type].enemy_name + "_icon_s";
		GameSceneController.Instance.game_main_panel.boss_panel.SetIcon(frame_name);
		UnityEngine.Debug.Log("frame_name:" + frame_name);
		GameSceneController.Instance.game_main_panel.boss_panel.SetContent(0 + " / " + 1);
		List<EnemyWaveInfo> list = null;
		foreach (int key in GameConfig.Instance.EnemyWaveInfo_Boss_Set.Keys)
		{
			if (GameSceneController.Instance.MissionLevel <= key)
			{
				list = GameConfig.Instance.EnemyWaveInfo_Boss_Set[key].wave_info_list;
				break;
			}
		}
		while (!GameSceneController.Instance.enable_boss_spawn)
		{
			yield return 1;
		}
		boss = SpwanBossFromNest(GameData.Instance.cur_quest_info.boss_type, zombie_boss_array[Random.Range(0, zombie_boss_array.Length)]);
		boss.IsBoss = true;
		while (GameSceneController.Instance.GamePlayingState == PlayingState.CG)
		{
			yield return 1;
		}
		GameSceneController.Instance.player_controller.UpdateWeaponUIShow();
		yield return new WaitForSeconds(1f);
		while (boss != null && boss.enemy_data.cur_hp > 0f)
		{
			int index = Random.Range(0, list.Count);
			EnemyWaveInfo info = list[index];
			foreach (EnemySpawnInfo spawn_info in info.spawn_info_list)
			{
				if (boss == null || boss.enemy_data.cur_hp <= 0f)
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
					if (boss == null || boss.enemy_data.cur_hp <= 0f)
					{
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

	// 0xfe884
	private void Update()
	{
		if (!is_mission_finished)
		{
			last_check_time += Time.deltaTime;
			if (last_check_time >= check_rate)
			{
				last_check_time = 0f;
			}
		}
	}

	// 0xfe91c
	public override void CaculateDifficulty()
	{
	}

	// 0xfe948
	public EnemyController SpwanBossFromNest(EnemyType type, GameObject nest)
	{
		if (nest == null)
		{
			UnityEngine.Debug.LogError("Spwan zombie from nest, nest is null.");
			return null;
		}
		return EnemyFactory.CreateEnemyGetEnemyController(type, nest.transform.position, nest.transform.rotation);
	}

	// 0xfea24, 0x174fa4
	[DebuggerHidden]
	public IEnumerator FatcookSummon()
	{
		PlayerController player_controller = GameSceneController.Instance.player_controller;
		GameObject grave = FindClosedGrave(player_controller.transform.position);
		SpwanZombiesFromGrave(EnemyType.E_BOOMER_TIMER, grave);
		yield return 1;
		SpwanZombiesFromGrave(EnemyType.E_BOOMER_TIMER, grave);
		yield return 1;
		SpwanZombiesFromGrave(EnemyType.E_BOOMER_TIMER, grave);
		yield return 1;
		SpwanZombiesFromGrave(EnemyType.E_BOOMER_TIMER, grave);
		yield return 1;
	}

	// 0xfea6c
	public void SpawnBoss()
	{
	}
}
