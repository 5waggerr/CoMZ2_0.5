using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class EnemyFactory : MonoBehaviour
{
	protected static EnemyFactory instance;

	public EnemyFactory Instance
	{
		// 0xc6ce0
		get
		{
			if (instance == null)
			{
				GameObject.CreatePrimitive(PrimitiveType.Cube);
			}
			return instance;
		}
	}

	// 0xc6d4c, 0x17004c
	[DebuggerHidden]
	public static IEnumerator CreateEnemy(EnemyType type, Vector3 pos, Quaternion rot)
	{
		GameObject gameObject = GameSceneController.Instance.enemy_ref_map.Enemy_Set[type];
		yield return 1;
		GameObject gameObject2 = Object.Instantiate(gameObject.GetComponent<SinglePrefabReference>().Instance, pos, rot) as GameObject;
		yield return 1;
		EnemyController enemyController = gameObject2.AddComponent(System.Type.GetType(GetEnemyTypeControllerName(type))) as EnemyController;
		EnemyData enemyData = EnemyData.CreateData(GameConfig.Instance.EnemyConfig_Set[type]);
		enemyController.SetEnemyData(enemyData);
		enemyController.EnemyID = GameSceneController.Instance.EnemyIndex;
		enemyController.Accessory = gameObject.GetComponent<SinglePrefabReference>().Accessory;
		enemyController.is_traped = false;
		gameObject2.name = "Enemy_" + enemyController.EnemyID;
		gameObject2.GetComponent<EnemyAnimationEvent>().SetController(enemyController);
		GameSceneController.Instance.OnEnemySpawn(enemyData);
		yield return 1;
		GameSceneController.Instance.Enemy_Set.Add(enemyController.EnemyID, enemyController);
	}

	// 0xc6e44
	public static EnemyController CreateEnemyGetEnemyController(EnemyType type, Vector3 pos, Quaternion rot)
	{
		GameObject gameObject = GameSceneController.Instance.enemy_ref_map.Enemy_Set[type];
		GameObject gameObject2 = Object.Instantiate(gameObject.GetComponent<SinglePrefabReference>().Instance, pos, rot) as GameObject;
		EnemyController enemyController = gameObject2.AddComponent(System.Type.GetType(GetEnemyTypeControllerName(type))) as EnemyController;
		EnemyData enemyData = EnemyData.CreateData(GameConfig.Instance.EnemyConfig_Set[type]);
		enemyController.SetEnemyData(enemyData);
		enemyController.EnemyID = GameSceneController.Instance.EnemyIndex;
		enemyController.Accessory = gameObject.GetComponent<SinglePrefabReference>().Accessory;
		enemyController.is_traped = false;
		gameObject2.name = "Enemy_" + enemyController.EnemyID;
		gameObject2.GetComponent<EnemyAnimationEvent>().SetController(enemyController);
		GameSceneController.Instance.Enemy_Set.Add(enemyController.EnemyID, enemyController);
		GameSceneController.Instance.OnEnemySpawn(enemyData);
		return enemyController;
	}

	// 0xc7170
	public static EnemyController CreateEnemyForTrap(EnemyType type, Vector3 pos)
	{
		GameObject gameObject = GameSceneController.Instance.enemy_ref_map.Enemy_Set[type];
		GameObject gameObject2 = Object.Instantiate(gameObject.GetComponent<SinglePrefabReference>().Instance, pos, Quaternion.identity) as GameObject;
		EnemyController enemyController = gameObject2.AddComponent(System.Type.GetType(GetEnemyTypeControllerName(type))) as EnemyController;
		EnemyData enemyData = EnemyData.CreateData(GameConfig.Instance.EnemyConfig_Set[type]);
		enemyController.SetEnemyData(enemyData);
		enemyController.EnemyID = GameSceneController.Instance.EnemyIndex;
		enemyController.Accessory = gameObject.GetComponent<SinglePrefabReference>().Accessory;
		enemyController.is_traped = true;
		gameObject2.name = "Enemy_" + enemyController.EnemyID;
		gameObject2.GetComponent<EnemyAnimationEvent>().SetController(enemyController);
		GameSceneController.Instance.Enemy_Set.Add(enemyController.EnemyID, enemyController);
		return enemyController;
	}

	// 0xc745c
	public static string GetEnemyTypeControllerName(EnemyType type)
	{
		string result = "EnemyController";
		switch (type)
		{
		case EnemyType.E_ZOMBIE:
			result = "ZombieController";
			break;
		case EnemyType.E_NURSE:
			result = "NurseController";
			break;
		case EnemyType.E_BOOMER:
			result = "BoomerController";
			break;
		case EnemyType.E_BOOMER_TIMER:
			result = "BoomerTimerController";
			break;
		case EnemyType.E_CROW:
			result = "CrowController";
			break;
		case EnemyType.E_CLOWN:
			result = "ClownController";
			break;
		case EnemyType.E_FATCOOK:
			result = "FatCookController";
			break;
		case EnemyType.E_HAOKE_A:
		case EnemyType.E_HAOKE_B:
			result = "HaokeController";
			break;
		}
		return result;
	}
}
