using UnityEngine;

public class RoamOrderEvent : MonoBehaviour, IRoamEvent
{
	public RoamOrder m_order;

	// 0xa4a3c
	public void OnRoamTrigger()
	{
	}

	// 0xa4a68
	public void OnRoamStop()
	{
		m_order.Next();
		Object.Destroy(this);
	}
}
