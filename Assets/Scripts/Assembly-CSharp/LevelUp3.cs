using UnityEngine;

public class LevelUp3 : MonoBehaviour
{
	public ParticleSystem particle1;

	public ParticleSystem particle2;

	private void Start()
	{
	}

	private void Update()
	{
	}

	// 0x16e1a4
	private void OnAnimationEvent()
	{
		particle1.GetComponent<Renderer>().enabled = false;
		particle2.GetComponent<Renderer>().enabled = false;
	}

	// 0x16e218
	private void OnEnable()
	{
		particle1.GetComponent<Renderer>().enabled = true;
		particle2.GetComponent<Renderer>().enabled = true;
	}
}
