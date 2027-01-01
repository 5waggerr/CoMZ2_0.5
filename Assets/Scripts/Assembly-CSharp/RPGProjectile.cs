using UnityEngine;

public class RPGProjectile : ProjectileController
{
	// 0x12c06c
	public override void OnProjectileCollideEnter(GameObject obj)
	{
		MineProjectile.ChainBoom(centroid, explode_radius);
		if (obj.layer == PhysicsLayer.PLAYER)
		{
			ObjectController component = obj.GetComponent<ObjectController>();
			if (component != null)
			{
				component.OnHit(0f, null, object_controller, component.centroid, centroid - component.centroid);
			}
		}
		else if (obj.layer == PhysicsLayer.DYNAMIC_SCENE)
		{
			if (obj.GetComponent<Rigidbody>() == null)
			{
				obj.AddComponent<Rigidbody>();
			}
			Vector3 force = (obj.transform.position - base.transform.position).normalized * 100f;
			Rigidbody component2 = obj.GetComponent<Rigidbody>();
			component2.mass = 5f;
			component2.linearDamping = 1.5f;
			component2.angularDamping = 1.5f;
			component2.AddForceAtPosition(force, obj.transform.position, ForceMode.Impulse);
			obj.layer = PhysicsLayer.WALL;
			RemoveTimerScript removeTimerScript = obj.AddComponent<RemoveTimerScript>();
			removeTimerScript.life = 3f;
		}
		else if (obj.layer == PhysicsLayer.ANIMATION_SCENE)
		{
			GameObject gameObject = obj.transform.parent.gameObject;
			if (gameObject.GetComponent<Animation>() != null)
			{
				gameObject.GetComponent<Animation>()["Take 001"].clip.wrapMode = WrapMode.Once;
				gameObject.GetComponent<Animation>().Play("Take 001");
			}
		}
		PlayerController playerController = object_controller as PlayerController;
		bool flag = false;
		foreach (EnemyController value in GameSceneController.Instance.Enemy_Set.Values)
		{
			if ((value.centroid - centroid).sqrMagnitude < explode_radius * explode_radius && !GameSceneController.CheckBlockBetween(centroid, value.centroid))
			{
				value.OnHit(damage, null, object_controller, value.centroid, centroid - value.centroid);
				flag = true;
			}
		}
		foreach (GameObject wood_box in GameSceneController.Instance.wood_box_list)
		{
			WoodBoxController component3 = wood_box.GetComponent<WoodBoxController>();
			if (component3 != null && (component3.centroid - centroid).sqrMagnitude < explode_radius * explode_radius && !GameSceneController.CheckBlockBetween(centroid, component3.centroid))
			{
				flag = true;
				component3.OnHit(damage, null, object_controller, component3.centroid, centroid - component3.centroid);
			}
		}
		if (flag && weapon_controller != null)
		{
			playerController.AddComboValue(weapon_controller.weapon_data.config.combo_base);
		}
		ObjectPool component4 = GameSceneController.Instance.boom_l_pool.GetComponent<ObjectPool>();
		component4.CreateObject(centroid, Quaternion.identity);
		Object.DestroyObject(base.gameObject);
	}

	// 0x12cd38
	public override void OnProjectileCollideStay(GameObject obj)
	{
	}

	// 0x12cd68
	public override void UpdateTransform(float deltaTime)
	{
		base.transform.Translate(fly_speed * launch_dir * deltaTime, Space.World);
		base.transform.Rotate(Vector3.forward, deltaTime * 1000f, Space.Self);
	}
}
