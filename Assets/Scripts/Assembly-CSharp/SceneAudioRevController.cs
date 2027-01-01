using UnityEngine;

public class SceneAudioRevController : MonoBehaviour
{
	// 0x10c9f4
	private void Start()
	{
		GetComponent<AudioReverbZone>().enabled = false;
	}

	// 0x10ca48
	private void Update()
	{
	}

	// 0x10ca74
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == PhysicsLayer.PLAYER)
		{
			GetComponent<AudioReverbZone>().enabled = true;
		}
	}

	// 0x10cb00
	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.layer == PhysicsLayer.PLAYER)
		{
			GetComponent<AudioReverbZone>().enabled = false;
		}
	}
}
