using UnityEngine;

public class ControllerHitScript : MonoBehaviour
{
	// 0x103f74
	private void Start()
	{
	}

	// 0x103fa0
	private void Update()
	{
	}

	// 0x103fcc
	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (hit.collider.name.StartsWith("E_"))
		{
		}
	}
}
