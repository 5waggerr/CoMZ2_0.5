using UnityEngine;

public class Crazy_UVAnimation : MonoBehaviour
{
	public string animationname;

	// 0xb3940
	private float speed = 1f;

	public int frame;

	// 0xb398c
	private void Start()
	{
	}

	// 0xb39b8
	private void Update()
	{
	}

	// 0xb39e4
	public void OnUVAnimation()
	{
		GetComponent<Animation>().Play(animationname);
	}

	// 0xb3a30
	public void Pause()
	{
		speed = GetComponent<Animation>()[animationname].speed;
		GetComponent<Animation>()[animationname].speed = 0f;
	}

	// 0xb3adc
	public void Continue()
	{
		GetComponent<Animation>()[animationname].speed = speed;
	}

	// 0xb3b48
	public void SetTimeFactor(float factor)
	{
		speed = factor;
		GetComponent<Animation>()[animationname].speed = speed;
	}
}
