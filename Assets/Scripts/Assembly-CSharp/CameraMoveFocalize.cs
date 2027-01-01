using UnityEngine;

public class CameraMoveFocalize : ICameraMove
{
	private float focalize;

	// 0xa6d94
	public float modify = 10f;

	// 0xa6ddc
	public void OnPoisitonMove(Camera camera, Vector3 position)
	{
		camera.transform.position = position;
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis != 0f)
		{
			focalize += axis * modify;
		}
		camera.transform.position += camera.transform.forward.normalized * focalize;
	}

	// 0xa6f84
	public void OnRotationMove(Camera camera, Quaternion rotation)
	{
		camera.transform.rotation = rotation;
	}
}
