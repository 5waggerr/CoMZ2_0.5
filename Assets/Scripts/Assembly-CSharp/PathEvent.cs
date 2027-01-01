using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Path))]
public class PathEvent : MonoBehaviour
{
	public int nodeId;

	public List<string> events;

	// 0xa95a0
	public void Send()
	{
		if (events == null)
		{
			return;
		}
		foreach (string @event in events)
		{
			Debug.Log("SendMessage:" + @event);
			gameObject.SendMessage(@event, SendMessageOptions.DontRequireReceiver);
		}
	}
}
