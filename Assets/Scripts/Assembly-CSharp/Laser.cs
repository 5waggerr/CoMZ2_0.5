using UnityEngine;

public class Laser : MonoBehaviour
{
	public MeshRenderer laserRenderer;

	public Transform laser;

	public Transform rotateTrans;

	public Camera uiCamera;

	public Camera mainCamera;

	public Transform laserPoint;

	public Transform UIPoint;

	private Vector3 sP;

	private Vector3 eP;

	public Transform test1;

	public Transform test2;

	// 0x136e10
	private void Update()
	{
		_Emit();
	}

	// 0x136e44
	private void _Emit()
	{
		Ray ray = mainCamera.ScreenPointToRay(uiCamera.WorldToScreenPoint(UIPoint.position));
		eP = ray.origin + ray.direction.normalized * (laserPoint.position - mainCamera.transform.position).magnitude;
		sP = laserPoint.position;
		float magnitude = (eP - sP).magnitude;
		Scale(magnitude);
		Rotate();
	}

	// 0x13712c
	private void Scale(float drawLength)
	{
		Vector3 localScale = laser.localScale;
		localScale.y = drawLength;
		laser.localScale = localScale;
		laserRenderer.material.SetTextureScale("_MainTex", new Vector2(1f, drawLength));
	}

	// 0x13726c
	private void Rotate()
	{
		rotateTrans.LookAt(eP);
		transform.forward = eP - sP;
	}
}
