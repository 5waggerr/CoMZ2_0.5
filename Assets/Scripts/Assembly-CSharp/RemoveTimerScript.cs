using UnityEngine;

public class RemoveTimerScript : MonoBehaviour
{
	public float life;

	protected float createdTime;

	// 0xfda58
	private void Start()
	{
		createdTime = Time.time;
	}

	// 0xfda9c
	private void Update()
	{
		if (Time.time - createdTime > life)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
