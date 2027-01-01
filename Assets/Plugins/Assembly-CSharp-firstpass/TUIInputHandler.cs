using System;
using System.Collections.Generic;
using UnityEngine;

public class TUIInputHandler : MonoBehaviour
{
	[Serializable]
	public class TUIInputHandle
	{
		public TUIInputHandleModel tui;

		public int priority;

		public bool penetrate;
	}

	public TUIInputHandle[] handles;

	// 0x40080
	private List<TUIInputHandle> mHandles = new List<TUIInputHandle>();

	// 0x400e8
	public void AddHandle(TUIInputHandle handle)
	{
		List<TUIInputHandle> list = ((handles != null) ? new List<TUIInputHandle>(handles) : new List<TUIInputHandle>());
		list.Add(handle);
		handles = list.ToArray();
		mHandles.Add(handle);
		Sort();
	}

	// 0x401c8
	private void Sort()
	{
		// 0x404c4
		mHandles.RemoveAll((TUIInputHandle handle) => handle.tui == null);
		// 0x40500
		mHandles.Sort((TUIInputHandle handle1, TUIInputHandle handle2) => (handle1.priority < handle2.priority) ? 1 : ((handle1.priority != handle2.priority) ? (-1) : 0));
	}

	// 0x4032c
	private void Awake()
	{
		if (handles != null)
		{
			mHandles.AddRange(handles);
		}
		Sort();
	}

	// 0x40380
	private void Update()
	{
		TUIInput[] input = TUIInputManager.GetInput();
		for (int i = 0; i < input.Length; i++)
		{
			for (int j = 0; j < mHandles.Count; j++)
			{
				if (mHandles[j].tui.HandleInput(input[i]) && !mHandles[j].penetrate)
				{
					break;
				}
			}
		}
	}
}
