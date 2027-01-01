using System.Collections;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionController : MonoBehaviour
{
	public MissionType mission_type;

	public GameObject[] zombie_nest_array;

	public GameObject[] zombie_grave_array;

	public GameObject[] zombie_boss_array;

	protected bool is_mission_finished;

	// 0xFEF54, 0x173F04
	[DebuggerHidden]
	public virtual IEnumerator Start()
	{
		yield return 1;
	}

	// 0xFEF94
	private void Update()
	{
	}

	// 0xFEFC0
	public virtual void CaculateDifficulty()
	{
	}

	// 0xFEFEC
	public virtual void InitMissionController()
	{
		zombie_nest_array = GameObject.FindGameObjectsWithTag("Zombie_Nest");
		zombie_grave_array = GameObject.FindGameObjectsWithTag("Zombie_Grave");
		zombie_boss_array = GameObject.FindGameObjectsWithTag("Zombie_Boss");
	}

	// 0xFF060
	public GameObject FindClosedGrave(Vector3 pos)
	{
		GameObject result = null;
		if (zombie_grave_array != null)
		{
			float num = 9999f;
			for (int i = 0; i < zombie_grave_array.Length; i++)
			{
				GameObject gameObject = zombie_grave_array[i];
				float sqrMagnitude = (gameObject.transform.position - pos).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					result = gameObject;
					num = sqrMagnitude;
				}
			}
		}
		return result;
	}

	// 0xFF1E4
	public float SpwanZombiesFromGrave(EnemyType type, GameObject grave)
	{
		if (grave == null)
		{
			UnityEngine.Debug.LogError("Spwan zombie from grave, grave is null.");
			return 0f;
		}
		float x = Random.Range((0f - grave.transform.localScale.x) / 2f, grave.transform.localScale.x / 2f);
		float z = Random.Range((0f - grave.transform.localScale.z) / 2f, grave.transform.localScale.z / 2f);
		Vector3 vector = grave.transform.position + new Vector3(x, 0f, z);
		if (type == EnemyType.E_CROW)
		{
			if (SceneManager.GetActiveScene().name != "test_new1")
			{
				StartCoroutine(EnemyFactory.CreateEnemy(type, GameSceneController.Instance.way_points[0].transform.position, Quaternion.identity));
			}
		}
		else
		{
			StartCoroutine(EnemyFactory.CreateEnemy(type, vector, Quaternion.identity));
			ObjectPool component = GameSceneController.Instance.ground_stone_pool.GetComponent<ObjectPool>();
			component.CreateObject(vector, Quaternion.identity);
		}
		return GameConfig.Instance.EnemyConfig_Set[type].missionWeight;
	}

	// 0xFF6CC
	public float SpwanZombiesFromNest(EnemyType type, GameObject nest)
	{
		if (nest == null)
		{
			UnityEngine.Debug.LogError("Spwan zombie from nest, nest is null.");
			return 0f;
		}
		if (type == EnemyType.E_CROW)
		{
			if (SceneManager.GetActiveScene().name != "test_new1")
			{
				StartCoroutine(EnemyFactory.CreateEnemy(type, GameSceneController.Instance.way_points[0].transform.position, Quaternion.identity));
			}
		}
		else
		{
			StartCoroutine(EnemyFactory.CreateEnemy(type, nest.transform.position, nest.transform.rotation));
		}
		return GameConfig.Instance.EnemyConfig_Set[type].missionWeight;
	}

	// 0xFF8C8
	public virtual void MissionFinished()
	{
		is_mission_finished = true;
		GameSceneController.Instance.MissionControllerFinished();
	}
}
