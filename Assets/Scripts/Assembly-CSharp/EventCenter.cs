using System;
using System.Collections.Generic;

public class EventCenter
{
	public delegate void EventHandler<T>(object sender, T evt);

	private static EventCenter instance;

	// 0x1453b0
	private Dictionary<Type, List<object>> handlers = new Dictionary<Type, List<object>>();

	// 0x145404
	public static EventCenter Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new EventCenter();
			}
			return instance;
		}
	}

	// 0x145490
	public void Register<T>(EventHandler<T> handler)
	{
		Register(typeof(T), handler);
	}

	// 0x1454ec
	private void Register<T>(Type eventType, EventHandler<T> handler)
	{
		if (!handlers.ContainsKey(eventType))
		{
			handlers.Add(eventType, new List<object>());
		}
		if (!handlers[eventType].Contains(handler))
		{
			handlers[eventType].Add(handler);
		}
	}

	// 0x145604
	public void Unregister<T>(EventHandler<T> handler)
	{
		Unregister(typeof(T), handler);
	}

	// 0x145660
	private void Unregister<T>(Type eventType, EventHandler<T> handler)
	{
		if (handlers.ContainsKey(eventType))
		{
			handlers[eventType].Remove(handler);
			if (handlers[eventType].Count == 0)
			{
				handlers.Remove(eventType);
			}
		}
	}

	// 0x14574c
	public void Publish<T>(object sender, T evt)
	{
		Publish(sender, typeof(T), evt);
	}

	// 0x1457b0
	public void Publish<T>(object sender, Type eventType, T evt)
	{
		if (!handlers.ContainsKey(eventType))
		{
			return;
		}
		handlers[eventType].RemoveAll((object handler) => handler == null);
		foreach (object item in handlers[eventType])
		{
			item.GetType().GetMethod("Invoke").Invoke(item, new object[2] { sender, evt });
		}
	}

	// 0x145a38
	public void Clear()
	{
		handlers.Clear();
	}
}
