using System.Collections;
using System.Diagnostics;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[AddComponentMenu("AudioEffect/AudioEffectEx AuxFade")]
public class TAudioAuxFade : ITAudioLimit
{
	public delegate void OnFadeOutDegelate();

	public int fadeInTime;

	public int fadeOutTime;

	public bool autoFadeout;

	private float m_time_fadeout;

	public override bool isCanPlay
	{
		// 0xb9d8
		get
		{
			return true;
		}
	}

	// 0xb8e0, 0x461b8
	[DebuggerHidden]
	private IEnumerator AutoFadeOut(AudioClip clip)
	{
		float len = clip.length;
		float time = (float)fadeOutTime * 0.001f;
		if (time < len)
		{
			float time_fadeout = Time.realtimeSinceStartup;
			float time_dis = len - time;
			while (Time.realtimeSinceStartup - time_fadeout <= time_dis)
			{
				yield return 0;
			}
		}
		StartCoroutine(FadeOut(null));
	}

	// 0xb938, 0x46460
	[DebuggerHidden]
	public IEnumerator FadeIn()
	{
		if (fadeInTime <= 0)
		{
			yield break;
		}
		float volumOri = GetComponent<AudioSource>().volume;
		float volumSpd = volumOri / ((float)fadeInTime * 0.001f);
		GetComponent<AudioSource>().volume = 0f;
		float volumTime = Time.realtimeSinceStartup;
		while (true)
		{
			float volum = GetComponent<AudioSource>().volume;
			volum += volumSpd * (Time.realtimeSinceStartup - volumTime);
			volumTime = Time.realtimeSinceStartup;
			if (volum > volumOri)
			{
				break;
			}
			GetComponent<AudioSource>().volume = volum;
			yield return 0;
		}
		GetComponent<AudioSource>().volume = volumOri;
	}

	// 0xb980, 0x467c8
	[DebuggerHidden]
	public IEnumerator FadeOut(OnFadeOutDegelate onFadeOutDegelate)
	{
		if (fadeOutTime <= 0)
		{
			yield break;
		}
		float volumOri = GetComponent<AudioSource>().volume;
		float volumSpd = volumOri / ((float)fadeOutTime * 0.001f);
		float volumTime = Time.realtimeSinceStartup;
		while (true)
		{
			float volum = GetComponent<AudioSource>().volume;
			volum -= volumSpd * (Time.realtimeSinceStartup - volumTime);
			volumTime = Time.realtimeSinceStartup;
			if (volum < 0f)
			{
				break;
			}
			GetComponent<AudioSource>().volume = volum;
			yield return 0;
		}
		GetComponent<AudioSource>().volume = 0f;
		TAudioManager.instance.StopSound(GetComponent<AudioSource>());
		if (onFadeOutDegelate != null)
		{
			onFadeOutDegelate();
		}
	}

	// 0xba08
	public override void OnAudioTrigger(AudioClip clip)
	{
		StopAllCoroutines();
		StartCoroutine(FadeIn());
		if (autoFadeout && fadeOutTime > 0)
		{
			StartCoroutine(AutoFadeOut(clip));
		}
	}
}
