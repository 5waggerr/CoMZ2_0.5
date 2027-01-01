using UnityEngine;

public class HaokeProjectile : ProjectileController
{
	public bool is_ready;

	// 0x12812c
	public override void OnProjectileCollideEnter(GameObject obj)
	{
		if (!is_ready)
		{
			return;
		}
		bool flag = false;
		if (obj.layer == PhysicsLayer.PLAYER || obj.layer == PhysicsLayer.NPC)
		{
			flag = true;
		}
		foreach (PlayerController value in GameSceneController.Instance.Player_Set.Values)
		{
			if ((value.centroid - centroid).sqrMagnitude < explode_radius * explode_radius && !GameSceneController.CheckBlockBetween(centroid, value.centroid))
			{
				value.OnHit(damage, null, object_controller, value.centroid, Vector3.up);
			}
		}
		foreach (NPCController value2 in GameSceneController.Instance.NPC_Set.Values)
		{
			if ((value2.centroid - centroid).sqrMagnitude < explode_radius * explode_radius && !GameSceneController.CheckBlockBetween(centroid, value2.centroid))
			{
				value2.OnHit(damage, null, object_controller, value2.centroid, Vector3.up);
			}
		}
		if (flag)
		{
			ObjectPool component = GameSceneController.Instance.stone_boom_pool.GetComponent<ObjectPool>();
			component.CreateObject(obj.transform.position, Quaternion.identity);
		}
		else
		{
			ObjectPool component2 = GameSceneController.Instance.stone_boom_g_pool.GetComponent<ObjectPool>();
			component2.CreateObject(centroid, Quaternion.identity);
		}
		Object.Destroy(base.gameObject);
	}

	// 0x128868
	public override void OnProjectileCollideStay(GameObject obj)
	{
	}

	// 0x128898
	public override void Update()
	{
		UpdateTransform(Time.deltaTime);
	}

	// 0x1288f0
	public override void UpdateTransform(float deltaTime)
	{
		if (is_ready)
		{
			launch_speed += Physics.gravity.y * Vector3.up * deltaTime;
			base.transform.Translate(launch_speed * deltaTime, Space.World);
			base.transform.Rotate(Vector3.right, deltaTime * -1000f, Space.Self);
		}
	}
}
