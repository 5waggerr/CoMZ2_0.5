using UnityEngine;

public class CameraMove : ICameraMove
{
	// 0xa6cb4
	public void OnPoisitonMove(Camera camera, Vector3 position)
	{
		camera.transform.position = position;
	}

	// 0xa6d18
	public void OnRotationMove(Camera camera, Quaternion rotation)
	{
		camera.transform.rotation = rotation;
	}
}
