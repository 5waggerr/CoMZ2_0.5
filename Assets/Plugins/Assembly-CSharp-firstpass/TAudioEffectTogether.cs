using System;
using UnityEngine;

[AddComponentMenu("AudioEffect/AudioEffect Together")]
public class TAudioEffectTogether : ITAudioEvent
{
	private struct DelayAndIndex
	{
		public int index;

		public float deltaTime;

		// 0xe3c0
		public DelayAndIndex(int index, float deltaTime)
		{
			this.index = index;
			this.deltaTime = deltaTime;
		}
	}

	public GameObject[] audioEffectRefs;

	public float maxDelayTime;

	public bool useDelayPlay;

	[HideInInspector]
	public float[] delayTimeArray;

	// 0xda88
	private ITAudioEvent[] audioEvts = new ITAudioEvent[0];

	private ITAudioLimit[] audioLimits = new ITAudioLimit[0];

	private float playTime;

	private bool isPlay;

	private int lastPlayIndex = -1;

	private bool m_awake;

	private DelayAndIndex[] delayAndIndex;

	public override bool isPlaying
	{
		// 0xe1fc
		get
		{
			for (int i = 0; i < audioEvts.Length; i++)
			{
				if (audioEvts[i].isPlaying)
				{
					return true;
				}
			}
			return false;
		}
	}

	public override bool isLoop
	{
		// 0xe298
		get
		{
			for (int i = 0; i < audioEvts.Length; i++)
			{
				if (audioEvts[i].isLoop)
				{
					return true;
				}
			}
			return false;
		}
	}

	// 0xdafc
	private void Awake()
	{
		audioLimits = GetComponents<ITAudioLimit>();
		audioEvts = new ITAudioEvent[audioEffectRefs.Length];
		for (int i = 0; i < audioEffectRefs.Length; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(audioEffectRefs[i]) as GameObject;
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = Vector3.zero;
			audioEvts[i] = gameObject.GetComponent<ITAudioEvent>();
		}
		delayAndIndex = new DelayAndIndex[delayTimeArray.Length];
		for (int j = 0; j < delayAndIndex.Length; j++)
		{
			delayAndIndex[j] = new DelayAndIndex(j, delayTimeArray[j]);
		}
		Array.Sort(delayAndIndex, Compare);
		m_awake = true;
	}

	// 0xddec
	private void Update()
	{
		if (!isPlay)
		{
			return;
		}
		float num = Time.realtimeSinceStartup - playTime;
		for (int i = lastPlayIndex + 1; i < delayAndIndex.Length; i++)
		{
			if (num > delayAndIndex[i].deltaTime * maxDelayTime * 0.001f)
			{
				audioEvts[delayAndIndex[i].index].Trigger();
				lastPlayIndex = i;
			}
		}
		if (num > maxDelayTime * 0.001f)
		{
			isPlay = false;
		}
	}

	// 0xdf70
	private void SendTriggerEvent(AudioClip clip)
	{
		for (int i = 0; i < audioLimits.Length; i++)
		{
			audioLimits[i].OnAudioTrigger(clip);
		}
	}

	// 0xdffc
	public override void Trigger()
	{
		if (!m_awake)
		{
			Debug.LogWarning("TAudioEffectTogether is not Awake");
		}
		if (audioEvts.Length == 0)
		{
			return;
		}
		for (int i = 0; i < audioLimits.Length; i++)
		{
			if (!audioLimits[i].isCanPlay)
			{
				return;
			}
		}
		if (useDelayPlay)
		{
			playTime = Time.realtimeSinceStartup;
			isPlay = true;
			lastPlayIndex = -1;
		}
		else
		{
			for (int j = 0; j < audioEvts.Length; j++)
			{
				audioEvts[j].Trigger();
			}
		}
		SendTriggerEvent(null);
	}

	// 0xe16c
	public override void Stop()
	{
		isPlay = false;
		for (int i = 0; i < audioEvts.Length; i++)
		{
			audioEvts[i].Stop();
		}
	}

	// 0xe334
	private static int Compare(DelayAndIndex l, DelayAndIndex r)
	{
		if (l.deltaTime < r.deltaTime)
		{
			return -1;
		}
		if (l.deltaTime > r.deltaTime)
		{
			return 1;
		}
		return 0;
	}
}
