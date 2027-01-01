using System.Collections.Generic;
using UnityEngine;

public class EnemyRailController : MonoBehaviour
{
	public bool rail_triger;

	// 0x10bcc4
	public List<EnemyController> rail_enemys = new List<EnemyController>();

	// 0x10bd2c
	private void Start()
	{
	}

	// 0x10bd58
	private void Update()
	{
	}

	// 0x10bd84
	private void OnTriggerEnter(Collider other)
	{
		Debug.Log("other:" + other.gameObject.name);
		if (rail_triger && other.gameObject.layer == PhysicsLayer.ENEMY)
		{
			EnemyController component = other.gameObject.GetComponent<EnemyController>();
			if (component != null && component.RailEnable && !component.IsRail)
			{
				component.StartRailing();
				component.cur_rail = this;
				rail_enemys.Add(component);
			}
		}
	}

	// 0x10beb4
	public void RemoveEnemy(EnemyController enemy)
	{
		if (rail_enemys.Contains(enemy))
		{
			rail_enemys.Remove(enemy);
		}
	}

	// 0x10bf1c
	public void ReleaseRailEnemys()
	{
		rail_triger = false;
		foreach (EnemyController rail_enemy in rail_enemys)
		{
			rail_enemy.cur_rail = null;
			rail_enemy.EndRailing();
		}
		rail_enemys.Clear();
	}

	// 0x10c078
	public void StartRail()
	{
		rail_triger = true;
	}
}
