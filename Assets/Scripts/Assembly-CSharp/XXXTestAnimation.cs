using UnityEngine;

public class XXXTestAnimation : MonoBehaviour
{
	// 0x16e404
	private void Start()
	{
		GetComponent<Animation>()["relive_02_01"].wrapMode = WrapMode.Loop;
		GetComponent<Animation>().Play("relive_02_01");
	}

	private void Update()
	{
	}
}
