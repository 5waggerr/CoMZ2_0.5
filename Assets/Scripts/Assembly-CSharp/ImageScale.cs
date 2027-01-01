using UnityEngine;

public class ImageScale : MonoBehaviour
{
	// 0x16dd18
	public float scale_to = 5f;

	public float speed = 2f;

	public bool is_live;

	private void Start()
	{
	}

	// 0x16dda8
	private void Update()
	{
		if (is_live)
		{
			transform.localScale = new Vector3(
				transform.localScale.x + speed * Time.deltaTime,
				transform.localScale.y + speed * Time.deltaTime,
				transform.localScale.z + speed * Time.deltaTime);
			if (transform.localScale.x >= scale_to)
			{
				StopEff();
			}
		}
	}

	// 0x16e008
	public void StartEff()
	{
		transform.localScale = Vector3.zero;
		is_live = true;
	}

	// 0x16e070
	public void StopEff()
	{
		transform.localScale = Vector3.zero;
		is_live = false;
		Camera.main.GetComponent<ImageSaveEffectManager>().eff_set.Remove(gameObject);
	}
}
