using UnityEngine;

public class NpcConvoyTriger : MonoBehaviour
{
	public Transform target_trans;

	public FollowerController npc_follower;

	// 0x1026a0
	private void Start()
	{
	}

	// 0x1026cc
	private void Update()
	{
	}

	// 0x1026f8
	private void OnTriggerStay(Collider other)
	{
	}

	// 0x102728
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == PhysicsLayer.PLAYER)
		{
			npc_follower.StartConvoyed(target_trans);
			Object.Destroy(gameObject);
		}
	}
}
