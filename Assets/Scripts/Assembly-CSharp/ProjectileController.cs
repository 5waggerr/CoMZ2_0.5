using UnityEngine;

public class ProjectileController : MonoBehaviour
{
	public Vector3 launch_dir;

	public float explode_radius;

	public Vector3 launch_speed;

	public float fly_speed;

	// 0x12bd5c
	public float life = 2f;

	public float damage;

	protected float createdTime;

	public ObjectController object_controller;

	public WeaponController weapon_controller;

	public virtual Vector3 centroid
	{
		// 0x12bda8
		get
		{
			return base.transform.position;
		}
	}

	// 0x12be10
	public virtual void Start()
	{
		createdTime = Time.time;
	}

	// 0x12be54
	public virtual void Update()
	{
		if (Time.time - createdTime > life && base.gameObject != null)
		{
			Object.DestroyObject(base.gameObject);
		}
		UpdateTransform(Time.deltaTime);
	}

	// 0x12bf00
	private void OnTriggerStay(Collider other)
	{
		OnProjectileCollideStay(other.gameObject);
	}

	// 0x12bf54
	private void OnTriggerEnter(Collider other)
	{
		OnProjectileCollideEnter(other.gameObject);
	}

	// 0x12bfa8
	public virtual void OnProjectileCollideEnter(GameObject obj)
	{
	}

	// 0x12bfd8
	public virtual void OnProjectileCollideStay(GameObject obj)
	{
	}

	// 0x12c008
	public virtual void UpdateTransform(float deltaTime)
	{
	}
}
