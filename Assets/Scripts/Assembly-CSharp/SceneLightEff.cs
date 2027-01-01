using UnityEngine;

public class SceneLightEff : MonoBehaviour
{
	// 0x10d104
	public float max_val = 3f;

	public float mim_val;

	public float speed = 1f;

	private bool is_bright;

	// 0x10d168
	private void Start()
	{
	}

	// 0x10d194
	private void Update()
	{
		if (GetComponent<Light>() != null)
		{
			if (!is_bright)
			{
				GetComponent<Light>().intensity -= speed * Time.deltaTime;
				if (GetComponent<Light>().intensity <= mim_val)
				{
					GetComponent<Light>().intensity = mim_val;
					is_bright = true;
				}
			}
			else
			{
				GetComponent<Light>().intensity += speed * Time.deltaTime;
				if (GetComponent<Light>().intensity >= max_val)
				{
					GetComponent<Light>().intensity = max_val;
					is_bright = false;
				}
			}
		}
	}
}
