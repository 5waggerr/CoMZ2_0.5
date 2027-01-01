using UnityEngine;

public class HaokeRushTriger : MonoBehaviour
{
	public bool enable_triger;

	public OnHaokeRushed on_rushed;

	// 0x128b20
	private void Start()
	{
	}

	// 0x128b4c
	private void Update()
	{
	}

	// 0x128b78
	private void OnTriggerEnter(Collider other)
	{
		if (enable_triger && other.gameObject.layer == PhysicsLayer.PLAYER)
		{
			PlayerController component = other.gameObject.GetComponent<PlayerController>();
			if (on_rushed != null && component != null)
			{
				on_rushed(component);
			}
		}
	}
}
