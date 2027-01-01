using UnityEngine;

public class AudioControlSelfBehaviour : MonoBehaviour
{
	private float deltaTime;

	// 0xb420c
	public void Awake()
	{
	}

	// 0xb4238
	public void OnDestroy()
	{
	}

	// 0xb4264
	public void FadeOut()
	{
		Object.Destroy(gameObject);
	}

	// 0xb429c
	public void Update()
	{
		deltaTime += Time.deltaTime;
		if (deltaTime >= 1f)
		{
			TAudioEffectRandom component = gameObject.GetComponent<TAudioEffectRandom>();
			if (component != null && !component.isPlaying)
			{
				Object.Destroy(gameObject);
				return;
			}
			TAudioEffectSequence component2 = gameObject.GetComponent<TAudioEffectSequence>();
			if (component2 != null && !component2.isPlaying)
			{
				Object.Destroy(gameObject);
				return;
			}
			TAudioEffectTogether component3 = gameObject.GetComponent<TAudioEffectTogether>();
			if (component3 != null && !component3.isPlaying)
			{
				Object.Destroy(gameObject);
			}
		}
	}
}
