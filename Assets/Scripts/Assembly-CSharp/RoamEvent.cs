using UnityEngine;

public class RoamEvent : MonoBehaviour, IRoamEvent
{
	// 0xa6bd8
	public void OnRoamTrigger()
	{
		Debug.Log(base.gameObject.name + ":RoamTrigger");
	}

	// 0xa6c30
	public void OnRoamStop()
	{
		Debug.Log(base.gameObject.name + ":RoamStop");
	}
}
