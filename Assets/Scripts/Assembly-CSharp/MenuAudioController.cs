using UnityEngine;

public class MenuAudioController : MonoBehaviour
{
	private static MenuAudioController instance;

	private TAudioController audio_controller;

	private AudioSource audio_source;

	// 0xe4ecc
	public static MenuAudioController Instance
	{
		get
		{
			return instance;
		}
	}

	// 0xe4f04
	private void Awake()
	{
		instance = this;
	}

	// 0xe4f48
	private void Start()
	{
		audio_controller = base.gameObject.AddComponent<TAudioController>();
		audio_controller.PlayAudio("MusicMenu");
		Object.DontDestroyOnLoad(base.gameObject);
		audio_source = base.transform.Find("Audio/MusicMenu").GetComponent<AudioSource>();
	}

	// 0xe5000
	private void OnDestroy()
	{
		instance = null;
	}

	// 0xe5044
	public static void CheckGameMenuAudio()
	{
		if (!GameObject.Find("MenuAudioObj"))
		{
			GameObject gameObject = new GameObject("MenuAudioObj");
			gameObject.transform.parent = null;
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.AddComponent<MenuAudioController>();
		}
	}

	// 0xe5180
	public static void DestroyGameMenuAudio()
	{
		if (instance != null)
		{
			Object.Destroy(instance.gameObject);
		}
	}

	// 0xe51f0
	public void SetAudioBypassStatus(bool status)
	{
		audio_source.bypassEffects = status;
	}
}
