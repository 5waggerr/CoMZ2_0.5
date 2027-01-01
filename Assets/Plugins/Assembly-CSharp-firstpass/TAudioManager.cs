using System.Collections.Generic;
using UnityEngine;

public class TAudioManager : MonoBehaviour
{
	private class AudioInfo
	{
		public ITAudioEvent audioEvt;

		public bool loop;

		public bool sfx;

		public float volume;
	}

	// 0xea60
	private Dictionary<AudioSource, AudioInfo> m_playAudios = new Dictionary<AudioSource, AudioInfo>();

	private Dictionary<string, List<ITAudioRule>> m_audio_rules = new Dictionary<string, List<ITAudioRule>>();

	private bool m_isMusicOn = true;

	private bool m_isSoundOn = true;

	private float m_musicVolume = 1f;

	private float m_soundVolume = 1f;

	private AudioListener audioListener;

	private static TAudioManager s_instance;

	public static TAudioManager instance
	{
		// 0xeb1c
		get
		{
			if (s_instance == null && Application.isPlaying)
			{
				GameObject target = new GameObject("TAudioManager", typeof(TAudioManager));
				Object.DontDestroyOnLoad(target);
			}
			return s_instance;
		}
	}

	public static bool checkInstance
	{
		// 0xec04
		get
		{
			return s_instance != null;
		}
	}

	public bool isMusicOn
	{
		// 0xf17c
		get
		{
			return m_isMusicOn;
		}
		// 0xf1b0
		set
		{
			if (m_isMusicOn == value)
			{
				return;
			}
			m_isMusicOn = value;
			if (value)
			{
				foreach (KeyValuePair<AudioSource, AudioInfo> playAudio in m_playAudios)
				{
					if (!playAudio.Value.sfx)
					{
						playAudio.Key.Play();
					}
				}
			}
			else
			{
				foreach (KeyValuePair<AudioSource, AudioInfo> playAudio2 in m_playAudios)
				{
					if (!playAudio2.Value.sfx)
					{
						playAudio2.Key.Pause();
					}
				}
			}
			PlayerPrefs.SetInt("MusicOff", (!m_isMusicOn) ? 1 : 0);
		}
	}

	public bool isSoundOn
	{
		// 0xf53c
		get
		{
			return m_isSoundOn;
		}
		// 0xf570
		set
		{
			if (m_isSoundOn == value)
			{
				return;
			}
			m_isSoundOn = value;
			if (value)
			{
				foreach (KeyValuePair<AudioSource, AudioInfo> playAudio in m_playAudios)
				{
					if (playAudio.Value.sfx && playAudio.Value.loop && (bool)playAudio.Value.audioEvt)
					{
						playAudio.Value.audioEvt.Trigger();
					}
				}
			}
			else
			{
				foreach (KeyValuePair<AudioSource, AudioInfo> playAudio2 in m_playAudios)
				{
					if (playAudio2.Value.sfx)
					{
						playAudio2.Key.Stop();
					}
				}
			}
			PlayerPrefs.SetInt("SoundOff", (!m_isSoundOn) ? 1 : 0);
		}
	}

	public float musicVolume
	{
		// 0xf90c
		get
		{
			return m_musicVolume;
		}
		// 0xf94c
		set
		{
			m_musicVolume = Mathf.Clamp01(value);
			foreach (KeyValuePair<AudioSource, AudioInfo> playAudio in m_playAudios)
			{
				if (!playAudio.Value.sfx)
				{
					playAudio.Key.volume = playAudio.Value.volume * m_musicVolume;
				}
			}
		}
	}

	public float soundVolume
	{
		// 0xfb48
		get
		{
			return m_soundVolume;
		}
		// 0xfb88
		set
		{
			m_soundVolume = Mathf.Clamp01(value);
			foreach (KeyValuePair<AudioSource, AudioInfo> playAudio in m_playAudios)
			{
				if (playAudio.Value.sfx)
				{
					playAudio.Key.volume = playAudio.Value.volume * m_soundVolume;
				}
			}
		}
	}

	public AudioListener AudioListener
	{
		// 0xfd84
		get
		{
			return audioListener;
		}
	}

	// 0xec44
	private void Awake()
	{
		m_isMusicOn = PlayerPrefs.GetInt("MusicOff") == 0;
		m_isSoundOn = PlayerPrefs.GetInt("SoundOff") == 0;
		if (s_instance != null)
		{
			Object.Destroy(s_instance.gameObject);
		}
		AudioListener audioListener = Object.FindObjectOfType(typeof(AudioListener)) as AudioListener;
		if (!audioListener)
		{
			GameObject gameObject = new GameObject("AudioListener", typeof(AudioListener));
			Object.DontDestroyOnLoad(gameObject);
			audioListener = gameObject.GetComponent<AudioListener>();
		}
		this.audioListener = audioListener;
		s_instance = this;
	}

	// 0xee20
	private void OnDestroy()
	{
		s_instance = null;
	}

	// 0xee64
	private void Update()
	{
		List<AudioSource> list = new List<AudioSource>();
		foreach (KeyValuePair<AudioSource, AudioInfo> playAudio in m_playAudios)
		{
			if ((bool)playAudio.Value.audioEvt && !playAudio.Value.audioEvt.isPlaying)
			{
				list.Add(playAudio.Key);
			}
		}
		foreach (AudioSource item in list)
		{
			m_playAudios.Remove(item);
		}
	}

	// 0xfdb8
	public void Pause(AudioSource audio)
	{
		audio.Pause();
	}

	// 0xfdf4
	public void PlaySound(AudioSource audio, AudioClip clip, bool loop, bool cutoff)
	{
		if (!TryPlay(audio.gameObject, clip.length / audio.pitch))
		{
			return;
		}
		AudioInfo value = null;
		if (!m_playAudios.TryGetValue(audio, out value))
		{
			value = new AudioInfo();
			value.audioEvt = audio.GetComponent<ITAudioEvent>();
			value.loop = loop;
			value.sfx = true;
			value.volume = audio.volume;
			m_playAudios.Add(audio, value);
		}
		else
		{
			value.volume = audio.volume;
		}
		audio.volume *= m_soundVolume;
		if (loop)
		{
			audio.loop = true;
			audio.clip = clip;
			if (m_isSoundOn)
			{
				audio.Play();
			}
			return;
		}
		audio.loop = false;
		if (cutoff)
		{
			audio.clip = clip;
		}
		if (m_isSoundOn)
		{
			if (cutoff)
			{
				audio.Play();
			}
			else
			{
				audio.PlayOneShot(clip);
			}
		}
	}

	// 0x10070
	public void PlaySound(AudioSource audio, AudioClip clip, bool loop)
	{
		PlaySound(audio, clip, loop, false);
	}

	// 0x100c4
	public void StopSound(AudioSource audio)
	{
		audio.Stop();
		TryStop(audio.gameObject);
		if (m_playAudios.ContainsKey(audio))
		{
			m_playAudios.Remove(audio);
		}
	}

	// 0x10144
	public void PlayMusic(AudioSource audio, AudioClip clip, bool loop)
	{
		PlayMusic(audio, clip, loop, false);
	}

	// 0x10198
	public void PlayMusic(AudioSource audio, AudioClip clip, bool loop, bool cutoff)
	{
		if (!TryPlay(audio.gameObject, clip.length / audio.pitch))
		{
			return;
		}
		AudioInfo value = null;
		if (!m_playAudios.TryGetValue(audio, out value))
		{
			value = new AudioInfo();
			value.audioEvt = audio.GetComponent<ITAudioEvent>();
			value.loop = loop;
			value.sfx = false;
			value.volume = audio.volume;
			m_playAudios.Add(audio, value);
		}
		else
		{
			value.volume = audio.volume;
		}
		audio.volume *= m_musicVolume;
		if (loop)
		{
			audio.loop = true;
			audio.clip = clip;
			if (m_isMusicOn)
			{
				audio.Play();
			}
			return;
		}
		audio.loop = false;
		if (cutoff)
		{
			audio.clip = clip;
		}
		if (m_isMusicOn)
		{
			if (cutoff)
			{
				audio.Play();
			}
			else
			{
				audio.PlayOneShot(clip);
			}
		}
	}

	// 0x10414
	public void StopMusic(AudioSource audio)
	{
		audio.Stop();
		TryStop(audio.gameObject);
		if (m_playAudios.ContainsKey(audio))
		{
			m_playAudios.Remove(audio);
		}
	}

	// 0x10494
	public void StopAll()
	{
		List<AudioInfo> list = new List<AudioInfo>();
		foreach (KeyValuePair<AudioSource, AudioInfo> playAudio in m_playAudios)
		{
			list.Add(playAudio.Value);
		}
		foreach (AudioInfo item in list)
		{
			item.audioEvt.Stop();
		}
		m_playAudios.Clear();
	}

	// 0x10778
	private bool TryPlay(GameObject go, float length)
	{
		string text = go.name;
		for (int num = text.IndexOf("(Clone)"); num >= 0; num = text.IndexOf("(Clone)"))
		{
			text = text.Substring(0, num);
		}
		List<ITAudioRule> value = null;
		if (!m_audio_rules.TryGetValue(text, out value))
		{
			return true;
		}
		float over_time = Time.realtimeSinceStartup + length;
		foreach (ITAudioRule item in value)
		{
			if (!item.Try(text, go, over_time))
			{
				return false;
			}
		}
		return true;
	}

	// 0x109d4
	private void TryStop(GameObject go)
	{
		string text = go.name;
		for (int num = text.IndexOf("(Clone)"); num >= 0; num = text.IndexOf("(Clone)"))
		{
			text = text.Substring(0, num);
		}
		List<ITAudioRule> value = null;
		if (!m_audio_rules.TryGetValue(text, out value))
		{
			return;
		}
		foreach (ITAudioRule item in value)
		{
			item.Stop(go);
		}
	}

	// 0x10bd0
	public void RegistRule(string name, ITAudioRule rule)
	{
		List<ITAudioRule> value = null;
		if (m_audio_rules.TryGetValue(name, out value))
		{
			value.Add(rule);
			return;
		}
		value = new List<ITAudioRule>();
		value.Add(rule);
		m_audio_rules.Add(name, value);
	}
}
