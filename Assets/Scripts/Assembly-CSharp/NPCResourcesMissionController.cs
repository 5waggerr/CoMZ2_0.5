using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class NPCResourcesMissionController : MissionController
{
	public int cur_res_count;

	// 0xffb28
	public int target_res_count = 2;

	private float last_check_info_time;

	private float check_info_rate = 0.5f;

	public WorkerController npc_worker;

	private bool is_spawn_enemy;

	// 0xffb7c, 0x177bcc
	[DebuggerHidden]
	public override IEnumerator Start()
	{
		InitMissionController();
		mission_type = MissionType.Npc_Resources;
		CaculateDifficulty();
		UpdatePanelInfo();
		yield return 1;
		Transform resSpawnTrans = GameObject.FindGameObjectWithTag("Npc_Res_Resource").transform;
		Transform homeSpawnTrans = GameObject.FindGameObjectWithTag("Npc_Res_Home").transform;
		GameObject resObj = Object.Instantiate(Resources.Load("Prefabs/NPC/Res_Resource"), resSpawnTrans.position, resSpawnTrans.rotation) as GameObject;
		GameObject homeObj = Object.Instantiate(Resources.Load("Prefabs/NPC/Res_Home"), homeSpawnTrans.position, homeSpawnTrans.rotation) as GameObject;
		Transform workerSpawnTrans = GameObject.FindGameObjectWithTag("Npc_Res_Spawn").transform;
		npc_worker = NPCFactory.CreateNPC(NpcType.N_WORKER, workerSpawnTrans.position, workerSpawnTrans.rotation) as WorkerController;
		npc_worker.InitRescourceTrans(resObj.transform, homeObj.transform);
		npc_worker.mission_controller = this;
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
		GameSceneController.Instance.player_controller.UpdateWeaponUIShow();
		while (!is_spawn_enemy)
		{
			yield return 1;
		}
		List<EnemyWaveInfo> waveList = null;
		foreach (int key in GameConfig.Instance.EnemyWaveInfo_Npc_Set.Keys)
		{
			if (GameSceneController.Instance.MissionLevel <= key)
			{
				waveList = GameConfig.Instance.EnemyWaveInfo_Npc_Set[key].wave_info_list;
				break;
			}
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

	// 0xffbc4
	private void Update()
	{
		if (!is_mission_finished && npc_worker != null && Time.time - last_check_info_time >= check_info_rate)
		{
			last_check_info_time = Time.time;
			if (npc_worker.Npc_State == npc_worker.DEAD_STATE)
			{
				MissionFinished();
			}
		}
	}

	// 0xffc84
	public void UpdatePanelInfo()
	{
		GameSceneController.Instance.game_main_panel.npc_res_panel.SetContent(cur_res_count + " / " + target_res_count);
	}

	// 0xffd5c
	public void AddResources(int count)
	{
		UnityEngine.Debug.Log("Add resources:" + count);
		cur_res_count += count;
		UpdatePanelInfo();
		if (cur_res_count >= target_res_count)
		{
			MissionFinished();
		}
	}

	// 0xffe04
	public override void CaculateDifficulty()
	{
		cur_res_count = 0;
		target_res_count = 3;
	}

	// 0xffe44
	public void StartSpawnEnemy()
	{
		if (!is_spawn_enemy)
		{
			is_spawn_enemy = true;
			UnityEngine.Debug.Log("On start npc res! Monster come out!");
		}
	}
}
