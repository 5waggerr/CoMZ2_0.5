using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("AudioEffect/AudioLimit TimeAndCount")]
public class TAudioLimitTimeAndCount : ITAudioLimit
{
	public class CountLimit
	{
		private Queue<float> timeBound;

		private int m_max;

		// 0xe768
		public CountLimit(float t, int m)
		{
			timeBound = new Queue<float>();
			timeBound.Enqueue(t);
			m_max = m;
		}

		// 0xe808
		public bool Add(float time)
		{
			while (timeBound.Count > 0 && timeBound.Peek() < Time.realtimeSinceStartup)
			{
				timeBound.Dequeue();
			}
			if (timeBound.Count > m_max)
			{
				return false;
			}
			timeBound.Enqueue(time);
			return true;
		}

		// 0xe8f8
		public bool Check()
		{
			while (timeBound.Count > 0 && timeBound.Peek() < Time.realtimeSinceStartup)
			{
				timeBound.Dequeue();
			}
			return timeBound.Count >= m_max;
		}
	}

	public int maxCount;

	// 0xe410
	public float deltaTime = 0.2f;

	// 0xe45c
	private static Dictionary<string, CountLimit> s_records = new Dictionary<string, CountLimit>();

	public override bool isCanPlay
	{
		// 0xe4b8
		get
		{
			return !Limit(base.name);
		}
	}

	// 0xe4fc
	public override void OnAudioTrigger(AudioClip clip)
	{
		string key = "TimeAndCountLimit_" + base.name;
		if (s_records.ContainsKey(key))
		{
			s_records[key].Add(Time.realtimeSinceStartup + deltaTime);
		}
		else
		{
			s_records.Add(key, new CountLimit(Time.realtimeSinceStartup + deltaTime, maxCount));
		}
	}

	// 0xe66c
	public static bool Limit(string name)
	{
		string key = "TimeAndCountLimit_" + name;
		if (s_records.ContainsKey(key) && s_records[key].Check())
		{
			return true;
		}
		return false;
	}

	// 0xe724
	public static void ClearRecords()
	{
		s_records.Clear();
	}
}
