using UnityEngine;

public class ScTer : MonoBehaviour
{
	private Quaternion rot;

	private float v;

	// 0x138898
	private void Start()
	{
		rot = base.transform.localRotation;
		v = rot.y;
	}

	// 0x138918
	private void Update()
	{
		v += 5f;
		rot.y = v;
		base.transform.localRotation = rot;
	}
}
