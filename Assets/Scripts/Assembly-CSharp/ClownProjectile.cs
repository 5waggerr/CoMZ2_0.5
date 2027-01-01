using UnityEngine;

public class ClownProjectile : ProjectileController
{
	// 0x127d7c
	public override void OnProjectileCollideEnter(GameObject obj)
	{
		if (obj.layer == PhysicsLayer.PLAYER || obj.layer == PhysicsLayer.NPC)
		{
			ObjectController component = obj.GetComponent<ObjectController>();
			if (component != null)
			{
				component.OnHit(damage, null, object_controller, component.centroid, Vector3.zero);
			}
		}
		Object.Destroy(gameObject);
	}

	// 0x127ec4
	public override void OnProjectileCollideStay(GameObject obj)
	{
	}

	// 0x127ef4
	public override void UpdateTransform(float deltaTime)
	{
		launch_speed += Physics.gravity.y * Vector3.up * deltaTime;
		transform.Translate(launch_speed * deltaTime, Space.World);
		transform.Rotate(transform.right, 1000f * deltaTime, Space.World);
	}
}
