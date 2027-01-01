using UnityEngine;

public class AnimationTest : MonoBehaviour
{
	public Transform m_node1;

	public Transform m_node2;

	// 0x137a64
	private void Start()
	{
		gameObject.GetComponent<Animation>()["AK_UpperBody_Run01"].wrapMode = WrapMode.Loop;
		gameObject.GetComponent<Animation>()["AK_UpperBody_Run01"].layer = 1;
		gameObject.GetComponent<Animation>()["AK_UpperBody_Run01"].AddMixingTransform(m_node1);
		gameObject.GetComponent<Animation>().Play("AK_UpperBody_Run01");
		gameObject.GetComponent<Animation>()["Lower_body_Run01"].wrapMode = WrapMode.Loop;
		gameObject.GetComponent<Animation>().Play("Lower_body_Run01");
	}

	// 0x137c0c
	private void Update()
	{
	}
}
