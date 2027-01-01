using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class SceneTrapController : MonoBehaviour
{
	public GameObject Enter_door;

	public GameObject Exit_door;

	private bool is_trigered;

	private bool is_traping;

	// 0x10d750
	private float mission_life = 5f;

	private List<EnemyController> enemy_trap_set = new List<EnemyController>();

	private float last_check_time;

	private float check_rate = 0.5f;

	// 0x10d7e4, 0x17aa10
	[DebuggerHidden]
	private IEnumerator Start()
	{
		if (GameData.Instance.cur_quest_info.mission_type == MissionType.Npc_Convoy || GameData.Instance.cur_quest_info.mission_type == MissionType.Npc_Resources || GameData.Instance.cur_quest_info.mission_type == MissionType.Daily)
		{
			is_trigered = true;
		}
		yield return 1;
		CaculateDifficulty();
		List<EnemyWaveInfo> EnemyWaveInfo_Set = null;
		foreach (int level in GameConfig.Instance.EnemyWaveInfo_Normal_Set.Keys)
		{
			if (GameSceneController.Instance.MissionLevel <= level)
			{
				EnemyWaveInfo_Set = GameConfig.Instance.EnemyWaveInfo_Normal_Set[level].wave_info_list;
				break;
			}
		}
		yield return 1;
		while (!is_trigered)
		{
			yield return 1;
		}
		while (!is_traping)
		{
			yield return 1;
		}
		while (mission_life > 0f)
		{
			int index = Random.Range(0, EnemyWaveInfo_Set.Count);
			EnemyWaveInfo wave = EnemyWaveInfo_Set[index];
			yield return new WaitForSeconds(4f);
			foreach (EnemySpawnInfo spawn_info in wave.spawn_info_list)
			{
				EnemyType EType = spawn_info.EType;
				int Count = spawn_info.Count;
				for (int i = 0; i < Count; i++)
				{
					while (enemy_trap_set.Count >= 8)
					{
						yield return new WaitForSeconds(1f);
					}
					mission_life -= SpwanZombiesFromGrave(EType);
					yield return new WaitForSeconds(1f);
					if (mission_life <= 0f)
					{
						mission_life = 0f;
						break;
					}
				}
				if (mission_life <= 0f)
				{
					mission_life = 0f;
					break;
				}
			}
		}
	}

	// 0x10d82c
	private void Update()
	{
		if (is_trigered && is_traping && Time.time - last_check_time >= check_rate)
		{
			last_check_time = Time.time;
			if (CheckTrapEnemyCount() == 0 && mission_life <= 0f)
			{
				UnityEngine.Debug.Log("Open Door!");
				is_traping = false;
				Enter_door.GetComponent<SceneDoorController>().RiseDoor();
				Exit_door.GetComponent<SceneDoorController>().RiseDoor();
			}
		}
	}

	// 0x10d960
	private void OnTriggerEnter(Collider other)
	{
		if (!is_trigered && other.gameObject.layer == PhysicsLayer.PLAYER)
		{
			is_trigered = true;
			is_traping = true;
			UnityEngine.Debug.Log("Trap is trigered!:" + other.gameObject.name);
			Enter_door.GetComponent<SceneDoorController>().DropDoor();
			Exit_door.GetComponent<SceneDoorController>().DropDoor();
		}
	}

	// 0x10daa4
	public float SpwanZombiesFromGrave(EnemyType type)
	{
		Vector3 vector = base.transform.position + new Vector3(Random.Range((0f - base.transform.localScale.x) / 2f, base.transform.localScale.x / 2f), 0f, Random.Range((0f - base.transform.localScale.z) / 2f, base.transform.localScale.z / 2f));
		if (type == EnemyType.E_CROW)
		{
			return 0f;
		}
		EnemyController enemyController = EnemyFactory.CreateEnemyForTrap(type, vector);
		enemyController.trap_controller = this;
		enemy_trap_set.Add(enemyController);
		return GameConfig.Instance.EnemyConfig_Set[type].missionWeight;
	}

	// 0x10ddd8
	public void CaculateDifficulty()
	{
		mission_life = GameData.Instance.day_level * 2 + 5;
	}

	// 0x10de3c
	public void RemoveEnemy(EnemyController enemy)
	{
		enemy_trap_set.Remove(enemy);
	}

	// 0x10de84
	public int CheckTrapEnemyCount()
	{
		int num = 0;
		foreach (EnemyController item in enemy_trap_set)
		{
			if (item != null)
			{
				num++;
			}
		}
		return num;
	}
}
