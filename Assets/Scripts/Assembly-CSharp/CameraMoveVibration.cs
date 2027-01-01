using UnityEngine;

public class CameraMoveVibration : ICameraMove
{
	// 0xa7000
	protected DampedVibration dv = new DampedVibration();

	protected float time;

	// 0xa704c
	public void OnPoisitonMove(Camera camera, Vector3 position)
	{
		time += Time.deltaTime;
		dv.SetParameter(3f, 0.1f, 30f, 0f);
		float y = dv.CalculateDistance(time);
		camera.transform.position = position + new Vector3(0f, y, 0f);
	}

	// 0xa7240
	public void OnRotationMove(Camera camera, Quaternion rotation)
	{
		camera.transform.rotation = rotation;
	}
}
