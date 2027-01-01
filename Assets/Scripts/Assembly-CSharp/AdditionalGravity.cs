using UnityEngine;

public class AdditionalGravity : MonoBehaviour
{
	// 0xb5d48
	public float force_val = 1f;

	// 0xb5d94
	private void Start()
	{
	}

	// 0xb5dc0
	private void Update()
	{
	}

	// 0xb5dec
	private void FixedUpdate()
	{
		if (!GetComponent<Rigidbody>().isKinematic && !GetComponent<Rigidbody>().IsSleeping())
		{
			GetComponent<Rigidbody>().AddForce(Vector3.down * force_val, ForceMode.Force);
		}
	}
}
