using UnityEngine;

public class ObjectController : MonoBehaviour
{
	// 0x10c4ac
	public virtual Vector3 centroid
	{
		get
		{
			return transform.position + Vector3.up;
		}
	}

	// 0x10c548
	protected virtual void Start()
	{
	}

	// 0x10c574
	protected virtual void Update()
	{
	}

	// 0x10c5a0
	protected virtual void OnDestroy()
	{
	}

	// 0x10c5cc
	public virtual void OnHit(float damage, WeaponController weapon, ObjectController controller, Vector3 hit_point, Vector3 hit_normal)
	{
	}

	// 0x10c634
	public virtual void OnDead(float damage, WeaponController weapon, ObjectController controller, Vector3 hit_point, Vector3 hit_normal)
	{
	}
}
