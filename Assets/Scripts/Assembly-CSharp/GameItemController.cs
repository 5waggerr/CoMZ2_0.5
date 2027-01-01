using UnityEngine;

public class GameItemController : MonoBehaviour
{
	// 0x10c0b0
	public ItemType item_type = (ItemType)(-1);

	public int item_val = 100;

	// 0x10c0f4
	private void Start()
	{
	}

	// 0x10c120
	private void Update()
	{
	}

	// 0x10c14c
	private void OnTriggerEnter(Collider other)
	{
		if (other.GetComponent<Collider>().gameObject.layer == PhysicsLayer.PLAYER)
		{
			PlayerController component = other.GetComponent<Collider>().gameObject.GetComponent<PlayerController>();
			if (component != null)
			{
				component.OnGetItem(this);
				GameSceneController.Instance.add_item_pool.GetComponent<ObjectPool>().CreateObject(base.transform.position, Quaternion.identity);
				Object.Destroy(base.gameObject.transform.parent.gameObject);
			}
		}
	}
}
