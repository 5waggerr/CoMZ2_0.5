using UnityEngine;

public class LookAtCameraScript : MonoBehaviour
{
	protected Transform cameraTransform;

	public bool Flip_X;

	// 0xaed60
	private void Start()
	{
		if (Camera.main != null)
		{
			cameraTransform = Camera.main.transform;
		}
	}

	// 0xaedbc
	private void Update()
	{
		base.transform.LookAt(cameraTransform);
		if (Flip_X)
		{
			base.transform.forward = cameraTransform.forward;
		}
	}
}
