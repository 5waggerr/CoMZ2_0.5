using UnityEngine;

public class BoomFireLight : MonoBehaviour
{
	// 0xfc13c
	public float fire_light_decay = 5f;

	public float fire_light_limit = 3f;

	public float fire_light_range = 20f;

	// 0xfc1b8
	private void Start()
	{
		base.GetComponent<Light>().intensity = fire_light_limit;
		base.GetComponent<Light>().range = fire_light_range;
	}

	// 0xfc23c
	private void Update()
	{
		if (base.GetComponent<Light>().enabled && base.GetComponent<Light>().intensity > 0.1f)
		{
			base.GetComponent<Light>().intensity -= Time.deltaTime * fire_light_decay;
			if (base.GetComponent<Light>().intensity <= 0.1f)
			{
				base.GetComponent<Light>().enabled = false;
			}
		}
	}

	// 0xfc37c
	public void Reset()
	{
		base.GetComponent<Light>().enabled = true;
		base.GetComponent<Light>().intensity = fire_light_limit;
		base.GetComponent<Light>().range = fire_light_range;
	}
}
