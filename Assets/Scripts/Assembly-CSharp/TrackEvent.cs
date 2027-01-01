using UnityEngine;

public class TrackEvent : MonoBehaviour
{
	private Track m_track;

	private Path m_path;

	private PathEvent[] m_events;

	private Track.TrackPathType m_trackpathtype;

	private bool issmooth;

	// 0xa5420
	protected float lastPercent = -1.1754944E-38f;

	// 0xa546c
	public static void OnTrackEvent(GameObject go, Track track)
	{
		TrackEvent trackEvent = go.AddComponent<TrackEvent>();
		trackEvent.Init(track);
	}

	// 0xa54cc
	protected void Init(Track track)
	{
		m_track = track;
		m_path = track.GetPath();
		m_events = m_path.gameObject.GetComponents<PathEvent>();
		m_trackpathtype = track.GetTrackPathType();
		issmooth = track.GetSmooth();
	}

	// 0xa554c
	private void Update()
	{
		if (m_track == null)
		{
			Object.Destroy(this);
		}
		else
		{
			PostEvent(m_track.GetPathPercent());
		}
	}

	// 0xa55e0
	private void PostEvent(float percent)
	{
		for (int i = 0; i < m_events.Length; i++)
		{
			PathEvent pathEvent = m_events[i];
			float num = GetPercent(pathEvent.nodeId);
			if (num > lastPercent && num <= percent)
			{
				pathEvent.Send();
			}
		}
		lastPercent = percent;
	}

	// 0xa56d0
	private float GetPercent(int nodeid)
	{
		if (m_trackpathtype == Track.TrackPathType.Reverse)
		{
			nodeid = m_path.nodeCount - nodeid - 1;
		}
		if (issmooth)
		{
			return 1f / (float)m_path.nodeCount * (float)(nodeid + 1);
		}
		return 1f / (float)(m_path.nodeCount - 1) * (float)nodeid;
	}
}
