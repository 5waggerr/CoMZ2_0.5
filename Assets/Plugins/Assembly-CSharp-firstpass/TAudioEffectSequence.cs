using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[AddComponentMenu("AudioEffect/AudioEffect Sequence")]
public class TAudioEffectSequence : ITAudioEvent
{
	// 0xd53c
	public bool isSfx = true;

	public AudioClip[] audioClips;

	public float deltaTime = 0.2f;

	private ITAudioLimit[] m_audioLimits = new ITAudioLimit[0];

	private int m_lastPlayIndex = -1;

	private float m_triggerTime;

	private bool m_isTimeout = true;

	private bool m_awake;

	public override bool isPlaying
	{
		// 0xda28
		get
		{
			return false;
		}
	}

	public override bool isLoop
	{
		// 0xda58
		get
		{
			return false;
		}
	}

	// 0xd5bc
	private void Awake()
	{
		m_audioLimits = GetComponents<ITAudioLimit>();
		m_awake = true;
	}

	// 0xd60c
	private void Update()
	{
		if (!m_isTimeout && Time.realtimeSinceStartup - m_triggerTime > deltaTime)
		{
			m_isTimeout = true;
		}
	}

	// 0xd680
	private void OnDestroy()
	{
		if (TAudioManager.checkInstance)
		{
			Stop();
		}
	}

	// 0xd6cc
	private void SendTriggerEvent(AudioClip clip)
	{
		for (int i = 0; i < m_audioLimits.Length; i++)
		{
			m_audioLimits[i].OnAudioTrigger(clip);
		}
	}

	// 0xd758
	public override void Trigger()
	{
		if (!m_awake)
		{
			Debug.LogWarning("TAudioEffectSequence is not Awake");
		}
		if (audioClips.Length == 0)
		{
			return;
		}
		for (int i = 0; i < m_audioLimits.Length; i++)
		{
			if (!m_audioLimits[i].isCanPlay)
			{
				return;
			}
		}
		if (deltaTime >= 0f)
		{
			m_lastPlayIndex = (m_isTimeout ? 0 : Mathf.Min(m_lastPlayIndex + 1, audioClips.Length - 1));
			m_isTimeout = false;
			m_triggerTime = Time.realtimeSinceStartup;
		}
		else
		{
			m_lastPlayIndex = Mathf.Min(m_lastPlayIndex + 1, audioClips.Length - 1);
		}
		AudioClip audioClip = audioClips[m_lastPlayIndex];
		if (audioClip != null)
		{
			if (isSfx)
			{
				TAudioManager.instance.PlaySound(GetComponent<AudioSource>(), audioClip, GetComponent<AudioSource>().loop);
			}
			else
			{
				TAudioManager.instance.PlayMusic(GetComponent<AudioSource>(), audioClip, GetComponent<AudioSource>().loop);
			}
			SendTriggerEvent(audioClip);
		}
	}

	// 0xd990
	public override void Stop()
	{
		if (!(TAudioManager.instance == null))
		{
			if (isSfx)
			{
				TAudioManager.instance.StopSound(GetComponent<AudioSource>());
			}
			else
			{
				TAudioManager.instance.StopMusic(GetComponent<AudioSource>());
			}
		}
	}
}
