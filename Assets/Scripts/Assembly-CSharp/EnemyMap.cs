using System.Collections.Generic;
using UnityEngine;

public class EnemyMap : MonoBehaviour
{
	// 0xc7570
	public Dictionary<EnemyType, GameObject> Enemy_Set = new Dictionary<EnemyType, GameObject>();

	// 0xc75c8
	private void Awake()
	{
		Enemy_Set.Add(EnemyType.E_ZOMBIE, Object.Instantiate(Resources.Load("Prefabs/Enemy/" + GameConfig.Instance.EnemyConfig_Set[EnemyType.E_ZOMBIE].enemy_name)) as GameObject);
		Enemy_Set.Add(EnemyType.E_NURSE, Object.Instantiate(Resources.Load("Prefabs/Enemy/" + GameConfig.Instance.EnemyConfig_Set[EnemyType.E_NURSE].enemy_name)) as GameObject);
		Enemy_Set.Add(EnemyType.E_BOOMER, Object.Instantiate(Resources.Load("Prefabs/Enemy/" + GameConfig.Instance.EnemyConfig_Set[EnemyType.E_BOOMER].enemy_name)) as GameObject);
		Enemy_Set.Add(EnemyType.E_BOOMER_TIMER, Object.Instantiate(Resources.Load("Prefabs/Enemy/" + GameConfig.Instance.EnemyConfig_Set[EnemyType.E_BOOMER_TIMER].enemy_name)) as GameObject);
		Enemy_Set.Add(EnemyType.E_FATCOOK, Object.Instantiate(Resources.Load("Prefabs/Enemy/" + GameConfig.Instance.EnemyConfig_Set[EnemyType.E_FATCOOK].enemy_name)) as GameObject);
		Enemy_Set.Add(EnemyType.E_CLOWN, Object.Instantiate(Resources.Load("Prefabs/Enemy/" + GameConfig.Instance.EnemyConfig_Set[EnemyType.E_CLOWN].enemy_name)) as GameObject);
		Enemy_Set.Add(EnemyType.E_CROW, Object.Instantiate(Resources.Load("Prefabs/Enemy/" + GameConfig.Instance.EnemyConfig_Set[EnemyType.E_CROW].enemy_name)) as GameObject);
		Enemy_Set.Add(EnemyType.E_HAOKE_A, Object.Instantiate(Resources.Load("Prefabs/Enemy/" + GameConfig.Instance.EnemyConfig_Set[EnemyType.E_HAOKE_A].enemy_name)) as GameObject);
		Enemy_Set.Add(EnemyType.E_HAOKE_B, Object.Instantiate(Resources.Load("Prefabs/Enemy/" + GameConfig.Instance.EnemyConfig_Set[EnemyType.E_HAOKE_B].enemy_name)) as GameObject);
	}
}
