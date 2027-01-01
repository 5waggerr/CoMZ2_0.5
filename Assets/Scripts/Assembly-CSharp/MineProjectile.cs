using System.Collections.Generic;
using UnityEngine;

public class MineProjectile : ProjectileController
{
	// 0x1295d8
	public bool alive = true;

	// 0x129614
	public override Vector3 centroid
	{
		get
		{
			return base.transform.position + Vector3.up * 0.5f;
		}
	}

	// 0x1296dc
	public override void Start()
	{
		GetComponent<Rigidbody>().sleepThreshold = 0.01f;
		GetComponent<Renderer>().enabled = false;
		alive = true;
	}

	// 0x12975c
	public override void OnProjectileCollideEnter(GameObject obj)
	{
		if (obj.layer == PhysicsLayer.ENEMY)
		{
			alive = false;
			ChainBoom(centroid, explode_radius);
		}
	}

	// 0x1297f4
	public override void OnProjectileCollideStay(GameObject obj)
	{
		if (obj.layer == PhysicsLayer.ENEMY)
		{
			alive = false;
			ChainBoom(centroid, explode_radius);
		}
	}

	// 0x12988c
	public override void Update()
	{
		if (GetComponent<Rigidbody>().IsSleeping() && !GetComponent<Collider>().isTrigger)
		{
			GetComponent<Rigidbody>().useGravity = false;
			GetComponent<Rigidbody>().isKinematic = true;
			GetComponent<Collider>().isTrigger = true;
			GetComponent<Renderer>().enabled = true;
		}
	}

	// 0x129950
	public static void ChainBoom(Vector3 pos, float radius)
	{
		foreach (MineProjectile item in GameSceneController.Instance.mine_area)
		{
			if (!item.alive || !((item.centroid - pos).sqrMagnitude < radius * radius) || GameSceneController.CheckBlockBetween(pos, item.centroid))
			{
				continue;
			}
			item.alive = false;
			foreach (MineProjectile item2 in GameSceneController.Instance.mine_area)
			{
				if (item2.alive && (item2.centroid - item.centroid).sqrMagnitude < item.explode_radius * item.explode_radius && !GameSceneController.CheckBlockBetween(item.centroid, item2.centroid))
				{
					item2.alive = false;
				}
			}
		}
		List<MineProjectile> list = new List<MineProjectile>();
		foreach (MineProjectile item3 in GameSceneController.Instance.mine_area)
		{
			if (!item3.alive)
			{
				list.Add(item3);
			}
		}
		foreach (MineProjectile item4 in list)
		{
			GameSceneController.Instance.mine_area.Remove(item4);
			item4.BoomEnemy();
		}
	}

	// 0x12a03c
	public void BoomEnemy()
	{
		foreach (EnemyController value in GameSceneController.Instance.Enemy_Set.Values)
		{
			if ((value.centroid - centroid).sqrMagnitude < explode_radius * explode_radius && !GameSceneController.CheckBlockBetween(centroid, value.centroid))
			{
				value.OnHit(damage, null, object_controller, value.centroid, Vector3.up);
			}
		}
		GameSceneController.Instance.boom_m_pool.GetComponent<ObjectPool>().CreateObject(centroid, Quaternion.identity);
		Object.Destroy(base.gameObject);
	}
}
