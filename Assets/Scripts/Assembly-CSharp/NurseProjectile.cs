using UnityEngine;

public class NurseProjectile : ProjectileController
{
	public GameObject Saliva_area;

	// 0x12a3e4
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
		Ray ray = new Ray(transform.position + Vector3.up * 1f, Vector3.down);
		Quaternion rotation = Quaternion.identity;
		float num = 10000f;
		RaycastHit hitInfo;
		if (Physics.Raycast(ray, out hitInfo, 100f, (1 << PhysicsLayer.FLOOR) | (1 << PhysicsLayer.WALL) | (1 << PhysicsLayer.WALL_METAL) | (1 << PhysicsLayer.WALL_WOOD)))
		{
			num = hitInfo.point.y;
			rotation = Quaternion.LookRotation(Vector3.forward, hitInfo.normal);
		}
		Object.Instantiate(Saliva_area, new Vector3(transform.position.x, num + 0.1f, transform.position.z), rotation);
		Object.Destroy(gameObject);
	}

	// 0x12a914
	public override void OnProjectileCollideStay(GameObject obj)
	{
	}

	// 0x12a944
	public override void UpdateTransform(float deltaTime)
	{
		launch_speed += Vector3.up * Physics.gravity.y * deltaTime;
		transform.Translate(launch_speed * deltaTime, Space.World);
		transform.LookAt(transform.position + launch_speed * 10f);
	}
}
