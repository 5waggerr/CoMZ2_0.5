using UnityEngine;

public class AnimationAutoPlay : MonoBehaviour
{
	public string animation_name;

	public WrapMode mode;

	private float m_during_time;

	// 0xa3810
	public float interval_time = 1f;

	// 0xa385c
	private void Start()
	{
		GetComponent<Animation>()[animation_name].wrapMode = mode;
		GetComponent<Animation>().Play(animation_name);
	}

	// 0xa38d4
	private void Update()
	{
		m_during_time += Time.deltaTime;
		if (GetComponent<Animation>()[animation_name].wrapMode == WrapMode.Once || GetComponent<Animation>()[animation_name].wrapMode == WrapMode.ClampForever || GetComponent<Animation>()[animation_name].wrapMode == WrapMode.Once || GetComponent<Animation>()[animation_name].wrapMode == WrapMode.Default)
		{
			if (m_during_time > GetComponent<Animation>()[animation_name].length + interval_time)
			{
				GetComponent<Animation>().Stop();
				GetComponent<Animation>().Play(animation_name);
				m_during_time = 0f;
			}
		}
	}
}
