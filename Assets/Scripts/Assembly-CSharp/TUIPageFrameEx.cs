using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[AddComponentMenu("TUI/Control/Frame/Frame")]
public class TUIPageFrameEx : TUIControlImpl
{
	// 0x1626c0
	[SerializeField]
	private List<TUIPageEx> pages = new List<TUIPageEx>();

	[SerializeField]
	private int currentPageIndex;

	[SerializeField]
	private TUIPageGestureEx gesture;

	[SerializeField]
	private bool ignoreTimeScale;

	[SerializeField]
	private int handleLock;

	public TUIPageEx CurrentPage
	{
		// 0x162868
		get
		{
			if (pages.Count < 1 || currentPageIndex < 0 || currentPageIndex >= pages.Count)
			{
				return null;
			}
			return pages[currentPageIndex];
		}
	}

	public bool IsLock
	{
		// 0x1628f0
		get
		{
			return handleLock > 0;
		}
	}

	public bool IsManualTime
	{
		// 0x162930
		get
		{
			return ignoreTimeScale;
		}
		// 0x162964
		set
		{
			ignoreTimeScale = value;
		}
	}

	public TUIPageEx this[int index]
	{
		// 0x162c44
		get
		{
			return pages[index];
		}
	}

	// 0x162728
	private void Awake()
	{
		currentPageIndex = 0;
		foreach (TUIPageEx page in pages)
		{
			InitPage(page);
		}
	}

	// 0x1629a0
	public void AddPage(TUIPageEx page)
	{
		pages.Add(page);
		InitPage(page);
	}

	// 0x1629f4
	public void AddRange(params TUIPageEx[] pages)
	{
		this.pages.AddRange(pages);
		for (int i = 0; i < pages.Length; i++)
		{
			InitPage(pages[i]);
		}
	}

	// 0x162a84
	public void Insert(int position, TUIPageEx page)
	{
		pages.Insert(position, page);
		InitPage(page);
	}

	// 0x162ae0
	public void InsertRange(int position, params TUIPageEx[] pages)
	{
		this.pages.InsertRange(position, pages);
		for (int i = 0; i < pages.Length; i++)
		{
			InitPage(pages[i]);
		}
	}

	// 0x162b78
	public void Remove(TUIPageEx page, bool destroy = false)
	{
		pages.Remove(page);
		Release(page, destroy);
	}

	// 0x162bd4
	public void Remove(int position, bool destroy = false)
	{
		TUIPageEx page = pages[position];
		pages.RemoveAt(position);
		Release(page, destroy);
	}

	// 0x162c8c
	public bool Forward(float time = 0f)
	{
		if (IsLock)
		{
			return false;
		}
		if (currentPageIndex + 1 < pages.Count)
		{
			currentPageIndex++;
			foreach (TUIPageEx page in pages)
			{
				page.PlayForward(Mathf.Clamp01(time));
			}
			return true;
		}
		return RollBackFromForward(Mathf.Clamp01(time));
	}

	// 0x162e8c
	public bool Backward(float time = 0f)
	{
		if (IsLock)
		{
			return false;
		}
		if (currentPageIndex - 1 >= 0)
		{
			currentPageIndex--;
			foreach (TUIPageEx page in pages)
			{
				page.PlayBackward(Mathf.Clamp01(time));
			}
			return true;
		}
		return RollBackFromBackward(Mathf.Clamp01(time));
	}

	// 0x16307c
	protected bool RollBackFromForward(float time)
	{
		if (IsLock)
		{
			return false;
		}
		foreach (TUIPageEx page in pages)
		{
			page.PlayForward(time, true);
		}
		return true;
	}

	// 0x163200
	protected bool RollBackFromBackward(float time)
	{
		if (IsLock)
		{
			return false;
		}
		foreach (TUIPageEx page in pages)
		{
			page.PlayBackward(time, true);
		}
		return true;
	}

	// 0x163384
	protected void ForwardIncomplete(float timePercent)
	{
		if (IsLock)
		{
			return;
		}
		foreach (TUIPageEx page in pages)
		{
			page.TrackForward(timePercent);
		}
	}

	// 0x1634f8
	protected void BackwardIncomplete(float timePercent)
	{
		if (IsLock)
		{
			return;
		}
		foreach (TUIPageEx page in pages)
		{
			page.TrackBackward(timePercent);
		}
	}

	// 0x16366c
	public override bool HandleInput(TUIInput input)
	{
		if (IsLock)
		{
			if (null != gesture)
			{
				gesture.HandlePageFrameLock();
			}
			return false;
		}
		if (gesture != null)
		{
			bool flag = gesture.HandleInput(input);
			float currentProgress = gesture.CurrentProgress;
			if (currentProgress > 0f)
			{
				if (gesture.IsGesturing)
				{
					ForwardIncomplete(currentProgress);
				}
				else if (currentProgress >= gesture.ForwardProgress)
				{
					Forward(currentProgress);
				}
				else
				{
					RollBackFromForward(currentProgress);
				}
			}
			else if (currentProgress < 0f)
			{
				if (gesture.IsGesturing)
				{
					BackwardIncomplete(0f - currentProgress);
				}
				else if (0f - currentProgress >= gesture.BackwardProgress)
				{
					Backward(0f - currentProgress);
				}
				else
				{
					RollBackFromBackward(0f - currentProgress);
				}
			}
			if (flag)
			{
				if (CurrentPage != null)
				{
					CurrentPage.ResetChild();
				}
				return true;
			}
		}
		if (CurrentPage != null && CurrentPage.HandleInput(input))
		{
			return true;
		}
		return false;
	}

	// 0x1639cc
	public void OnPagePlayBegin(TUIPageEx page, TUIPageEx.PlayingState state)
	{
		handleLock++;
	}

	// 0x163a10
	public void OnPagePlayEnd(TUIPageEx page, TUIPageEx.PlayingState state)
	{
		StartCoroutine(coordinate_OnPagePlayEnd(page, state));
	}

	// 0x163a60
	private GameObject GetPageHandle(TUIPageEx page)
	{
		return page.transform.parent.gameObject;
	}

	// 0x163ab4
	private void InitPage(TUIPageEx page)
	{
		GameObject gameObject = new GameObject("PageHandle");
		gameObject.AddComponent<TUIControl>();
		gameObject.transform.parent = base.gameObject.transform;
		gameObject.transform.position = page.transform.position;
		page.transform.parent = gameObject.transform;
		page.Init(this);
	}

	// 0x163c10
	private void Release(TUIPageEx page, bool destroy)
	{
		GameObject pageHandle = GetPageHandle(page);
		if (destroy)
		{
			Object.Destroy(pageHandle);
			return;
		}
		page.transform.parent = null;
		Object.Destroy(pageHandle);
	}

	// 0x163c90
	private void AlignPage(TUIPageEx page)
	{
		Transform parent = page.transform.parent;
		parent.localPosition += page.transform.localPosition;
		page.transform.localPosition = Vector3.zero;
	}

	// 0x163d8c, 0x17c0ec
	[DebuggerHidden]
	private IEnumerator coordinate_OnPagePlayEnd(TUIPageEx page, TUIPageEx.PlayingState state)
	{
		yield return 0;
		AlignPage(page);
		handleLock--;
	}
}
