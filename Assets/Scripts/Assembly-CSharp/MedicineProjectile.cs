using UnityEngine;

public class MedicineProjectile : ProjectileController
{
	public GameObject explode;

	// 0x128c7c
	public override Vector3 centroid
	{
		get
		{
			return base.transform.position + Vector3.up * 0.5f;
		}
	}

	// 0x128d44
	public override void Start()
	{
		GetComponent<Rigidbody>().sleepThreshold = 0.01f;
	}

	// 0x128da4
	public override void OnProjectileCollideEnter(GameObject obj)
	{
		if (obj.layer != PhysicsLayer.PLAYER)
		{
			return;
		}
		Object.Destroy(base.gameObject);
		Debug.Log("heal:" + damage + " range:" + explode_radius);
		if (obj.GetComponent<PlayerController>() != null)
		{
			obj.GetComponent<PlayerController>().Recover(damage);
			GameObject gameObject = Object.Instantiate(GameSceneController.Instance.Eff_Accessory[5], base.transform.position, Quaternion.identity) as GameObject;
			gameObject.transform.parent = obj.transform;
			RemoveTimerScript removeTimerScript = gameObject.AddComponent<RemoveTimerScript>();
			removeTimerScript.life = 3f;
			GameSceneController.Instance.hp_add_ring_pool.GetComponent<ObjectPool>().CreateObject(obj.GetComponent<PlayerController>().centroid, Quaternion.identity);
		}
		foreach (NPCController value in GameSceneController.Instance.NPC_Set.Values)
		{
			if ((value.centroid - centroid).sqrMagnitude < explode_radius * explode_radius && !GameSceneController.CheckBlockBetween(centroid, value.centroid))
			{
				value.Recover(damage);
				GameObject gameObject2 = Object.Instantiate(GameSceneController.Instance.Eff_Accessory[5], value.transform.position, Quaternion.identity) as GameObject;
				gameObject2.transform.parent = value.transform;
				RemoveTimerScript removeTimerScript2 = gameObject2.AddComponent<RemoveTimerScript>();
				removeTimerScript2.life = 3f;
			}
		}
	}

	// 0x129500
	public override void Update()
	{
		if (GetComponent<Rigidbody>().IsSleeping() && !GetComponent<Collider>().isTrigger)
		{
			GetComponent<Rigidbody>().useGravity = false;
			GetComponent<Rigidbody>().isKinematic = true;
			GetComponent<Collider>().isTrigger = true;
			base.gameObject.layer = PhysicsLayer.TRAP_TRIGER;
		}
	}
}
