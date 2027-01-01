using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class NPCConvoyMissionController : MissionController
{
	public FollowerController npc_follower;

	private float last_check_info_time;

	// 0xff978
	private float check_info_rate = 0.5f;

	private bool is_spawn_enemy;

	// 0xff9c4, 0x176b04
	[DebuggerHidden]
	public override IEnumerator Start()
	{
		InitMissionController();
		mission_type = MissionType.Npc_Convoy;
		yield return 1;
		Transform spawnTrans = GameObject.FindGameObjectWithTag("Npc_Convoy_Spawn").transform;
		Transform homeTrans = GameObject.FindGameObjectWithTag("Npc_Convoy_Home").transform;
		GameObject triggerObj = Object.Instantiate(Resources.Load("Prefabs/NPC/NpcConvoyTriger"), spawnTrans.position, spawnTrans.rotation) as GameObject;
		NpcConvoyTriger trigger = triggerObj.GetComponent<NpcConvoyTriger>();
		trigger.target_trans = homeTrans;
		if (GameData.Instance.cur_quest_info.avatar != AvatarType.None && !GameData.Instance.cur_quest_info.is_side_quest)
		{
			npc_follower = NPCFactory.CreateNPC(NpcType.N_FOLLOWER, spawnTrans.position, spawnTrans.rotation, GameData.Instance.cur_quest_info.avatar) as FollowerController;
			string iconName = GameData.Instance.AvatarData_Set[GameData.Instance.cur_quest_info.avatar].avatar_name + "_icon_s";
			GameSceneController.Instance.game_main_panel.npc_convoy_panel.SetIcon(iconName);
		}
		else
		{
			npc_follower = NPCFactory.CreateNPC(NpcType.N_FOLLOWER, spawnTrans.position, spawnTrans.rotation) as FollowerController;
			GameSceneController.Instance.game_main_panel.npc_convoy_panel.SetIcon("Npc_icon_s");
		}
		trigger.npc_follower = npc_follower;
		GameSceneController.Instance.game_main_panel.npc_convoy_panel.SetContent(0 + " / " + 1);
		List<EnemyWaveInfo> waveList = null;
		foreach (int key in GameConfig.Instance.EnemyWaveInfo_Npc_Set.Keys)
		{
			if (GameSceneController.Instance.MissionLevel <= key)
			{
				waveList = GameConfig.Instance.EnemyWaveInfo_Npc_Set[key].wave_info_list;
				break;
			}
		}
		PlayerController player = GameSceneController.Instance.player_controller;
		while (player == null)
		{
			yield return 1;
			player = GameSceneController.Instance.player_controller;
		}
		while (GameSceneController.Instance.GamePlayingState == PlayingState.CG)
		{
			yield return 1;
		}
		while (!is_spawn_enemy)
		{
			yield return 1;
		}
		yield return new WaitForSeconds(1f);
		while (!is_mission_finished)
		{
			int index = Random.Range(0, waveList.Count);
			EnemyWaveInfo waveInfo = waveList[index];
			foreach (EnemySpawnInfo spawnInfo in waveInfo.spawn_info_list)
			{
				if (is_mission_finished)
				{
					break;
				}
				EnemyType eType = spawnInfo.EType;
				int count = spawnInfo.Count;
				SpawnFromType from = spawnInfo.From;
				for (int i = 0; i < count; i++)
				{
					while (GameSceneController.Instance.Enemy_Set.Count >= 8)
					{
						yield return new WaitForSeconds(1f);
					}
					if (is_mission_finished)
					{
						break;
					}
					if (from == SpawnFromType.Grave)
					{
						GameObject grave = FindClosedGrave(player.transform.position);
						SpwanZombiesFromGrave(eType, grave);
						yield return new WaitForSeconds(1f);
					}
					else if (from == SpawnFromType.Nest)
					{
						SpwanZombiesFromNest(eType, zombie_nest_array[Random.Range(0, zombie_nest_array.Length)]);
						yield return new WaitForSeconds(1f);
					}
				}
			}
		}
		UnityEngine.Debug.Log("Mission Life Over~");
	}

	// 0xffa0c
	private void Update()
	{
		if (!is_mission_finished && npc_follower != null && Time.time - last_check_info_time >= check_info_rate)
		{
			last_check_info_time = Time.time;
			if (npc_follower.Npc_State == npc_follower.DEAD_STATE)
			{
				MissionFinished();
			}
			else if (npc_follower.arrived_home)
			{
				MissionFinished();
			}
		}
	}

	// 0xffaf0
	public void StartSpawnEnemy()
	{
		is_spawn_enemy = true;
	}
}
