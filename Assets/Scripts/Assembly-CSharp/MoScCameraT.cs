using UnityEngine;

public class MoScCameraT : MonoBehaviour
{
	private float v;

	private float v1;

	private Vector3 pos;

	// 0x138670
	private void Start()
	{
		pos = transform.localPosition;
		v = pos.x;
		v1 = v;
	}

	// 0x1386F8
	private void Update()
	{
		v += 1f;
		if (v > v1 + 800f)
		{
			v = v1;
		}
		pos = new Vector3(v, pos.y, pos.z);
		transform.localPosition = pos;
	}
}
