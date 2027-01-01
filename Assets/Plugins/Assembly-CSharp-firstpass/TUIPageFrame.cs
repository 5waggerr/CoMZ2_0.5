using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TUIPageFrame : TUIControlImpl
{
	public enum Orientation
	{
		Forward = 0,
		Back = 1
	}

	public delegate void PageFrameChangeHandler(TUIPageFrame pageFrame);

	public TUIGesture forwardGesture;

	public TUIGesture backGesture;

	// 0x1a21c
	public float continueThreshold = 0.5f;

	public Vector3 pageInitPos;

	public TUIPage[] scenePages;

	[SerializeField]
	private bool ignoreTimeScale;

	private int animLock;

	private int rebackAnimLock;

	private List<TUIPage> pages = new List<TUIPage>();

	public PageFrameChangeHandler handler;

	public int CurrentPage
	{
		[CompilerGenerated]
		// 0x1a298
		get;
		[CompilerGenerated]
		// 0x1a2cc
		set;
	}

	public int Count
	{
		// 0x1a308
		get
		{
			return pages.Count;
		}
	}

	protected bool IsLock
	{
		// 0x1a348
		get
		{
			return animLock > 0 || rebackAnimLock > 0;
		}
	}

	private int PrevPage
	{
		[CompilerGenerated]
		// 0x1a3a4
		get;
		[CompilerGenerated]
		// 0x1a3d8
		set;
	}

	// 0x1a414
	public void AddHandler(PageFrameChangeHandler handler)
	{
		this.handler = (PageFrameChangeHandler)Delegate.Combine(this.handler, handler);
	}

	// 0x1a4a8
	public void RemoveHandler(PageFrameChangeHandler handler)
	{
		this.handler = (PageFrameChangeHandler)Delegate.Remove(this.handler, handler);
	}

	// 0x1a53c
	private void HandlePageAnimEnd(TUIPage page)
	{
		if (animLock > 0)
		{
			animLock--;
		}
	}

	// 0x1a584
	private void HandleRebackPageAnimEnd(TUIPage page)
	{
		if (rebackAnimLock > 0)
		{
			rebackAnimLock--;
		}
	}

	// 0x1a5cc
	public void Unlock()
	{
		animLock = 0;
		rebackAnimLock = 0;
	}

	// 0x1a60c
	private void InitPage(TUIPage page)
	{
		page.transform.position = pageInitPos;
		page.AddAnimationEnd(HandlePageAnimEnd, false);
		page.AddAnimationEnd(HandleRebackPageAnimEnd, true);
	}

	// 0x1a728
	public void Add(TUIPage page)
	{
		pages.Add(page);
		page.transform.position = pageInitPos;
		InitPage(page);
		Publish();
	}

	// 0x1a7c4
	public void AddRange(params TUIPage[] pages)
	{
		this.pages.AddRange(pages);
		new List<TUIPage>(pages).ForEach(delegate(TUIPage page) // 0x1bac4
		{
			InitPage(page);
		});
		Publish();
	}

	// 0x1a88c
	public void Insert(int position, TUIPage page)
	{
		pages.Insert(position, page);
		InitPage(page);
		Publish();
	}

	// 0x1a8ec
	public void InsertRange(int position, params TUIPage[] pages)
	{
		this.pages.InsertRange(position, pages);
		new List<TUIPage>(pages).ForEach(delegate(TUIPage page) // 0x1bb00
		{
			InitPage(page);
		});
		Publish();
	}

	// 0x1a9bc
	public void Remove(int position, bool deleteObj)
	{
		if (position >= 0 && position < pages.Count)
		{
			TUIPage tUIPage = pages[position];
			pages.RemoveAt(position);
			tUIPage.RemoveAnimationEnd(HandlePageAnimEnd, false);
			tUIPage.RemoveAnimationEnd(HandleRebackPageAnimEnd, true);
			if (deleteObj)
			{
				UnityEngine.Object.Destroy(tUIPage.gameObject);
			}
			Publish();
		}
	}

	// 0x1ab08
	public void Remove(TUIPage page, bool deleteObj)
	{
		// 0x46f08
		int position = pages.FindIndex((TUIPage x) => x == page);
		Remove(position, deleteObj);
	}

	// 0x1abd0
	public override bool HandleInput(TUIInput input)
	{
		if (IsLock)
		{
			return false;
		}
		base.HandleInput(input);
		forwardGesture.HandleInput(input);
		backGesture.HandleInput(input);
		if (forwardGesture.Progress > 0f)
		{
			if (forwardGesture.Ended)
			{
				if (forwardGesture.Progress < continueThreshold || CurrentPage >= pages.Count - 1)
				{
					ForwardReback();
				}
				else
				{
					Forward();
				}
			}
			else
			{
				Forward(forwardGesture.Progress);
			}
		}
		else if (backGesture.Progress > 0f)
		{
			if (backGesture.Ended)
			{
				if (backGesture.Progress < continueThreshold || CurrentPage <= 0)
				{
					BackReback();
				}
				else
				{
					Back();
				}
			}
			else
			{
				Back(backGesture.Progress);
			}
		}
		if ((!forwardGesture.Ended || !backGesture.Ended) && input.inputType != TUIInputType.Began)
		{
			ResetChild();
		}
		return !(forwardGesture.Penetrate && backGesture.Penetrate);
	}

	// 0x1af84
	public void Forward()
	{
		Forward(false);
	}

	// 0x1afbc
	public void Forward(bool immediately)
	{
		int currentPage = CurrentPage;
		CurrentPage = currentPage + 1;
		if (currentPage + 1 < pages.Count)
		{
			if (!immediately)
			{
				Dismiss(currentPage, Orientation.Forward);
				BringIn(CurrentPage, Orientation.Forward);
			}
			else
			{
				CurrentPage--;
				Forward(1f);
				CurrentPage++;
			}
			Publish();
		}
		else
		{
			CurrentPage = currentPage;
		}
	}

	// 0x1b090
	private void Forward(float progress)
	{
		Play(CurrentPage, TUIPage.AnimationFlag.ForwardDismiss, progress, true);
		Play(CurrentPage + 1, TUIPage.AnimationFlag.ForwardBringIn, progress, true);
	}

	// 0x1b11c
	private void ForwardReback()
	{
		Reback(CurrentPage, TUIPage.AnimationFlag.ForwardDismiss);
		Reback(CurrentPage + 1, TUIPage.AnimationFlag.ForwardBringIn);
	}

	// 0x1b16c
	public void Back()
	{
		Back(false);
	}

	// 0x1b1a4
	public void Back(bool immediately)
	{
		int currentPage = CurrentPage;
		CurrentPage = currentPage - 1;
		if (CurrentPage >= 0)
		{
			if (!immediately)
			{
				Dismiss(currentPage, Orientation.Back);
				BringIn(CurrentPage, Orientation.Back);
			}
			else
			{
				CurrentPage++;
				Back(1f);
				CurrentPage--;
			}
			Publish();
		}
		else
		{
			CurrentPage = currentPage;
		}
	}

	// 0x1b270
	private void Back(float progress)
	{
		Play(CurrentPage, TUIPage.AnimationFlag.BackDismiss, progress, true);
		Play(CurrentPage - 1, TUIPage.AnimationFlag.BackBringIn, progress, true);
	}

	// 0x1b2fc
	private void BackReback()
	{
		Reback(CurrentPage, TUIPage.AnimationFlag.BackDismiss);
		Reback(CurrentPage - 1, TUIPage.AnimationFlag.BackBringIn);
	}

	// 0x1b34c
	private void BringIn(int pageIndex, Orientation orientation)
	{
		if (orientation == Orientation.Forward)
		{
			Play(pageIndex, TUIPage.AnimationFlag.ForwardBringIn);
		}
		else if (orientation == Orientation.Back)
		{
			Play(pageIndex, TUIPage.AnimationFlag.BackBringIn);
		}
	}

	// 0x1b3c8
	private void Dismiss(int pageIndex, Orientation orientation)
	{
		if (orientation == Orientation.Forward)
		{
			Play(pageIndex, TUIPage.AnimationFlag.ForwardDismiss);
		}
		else if (orientation == Orientation.Back)
		{
			Play(pageIndex, TUIPage.AnimationFlag.BackDismiss);
		}
	}

	// 0x1b444
	private void Play(int pageIndex, TUIPage.AnimationFlag flag)
	{
		if (pageIndex >= 0 && pageIndex < pages.Count)
		{
			TUIPage tUIPage = pages[pageIndex];
			string animationName = tUIPage.GetAnimationName(flag);
			float speed = tUIPage.Animation[animationName].speed;
			if (speed < 0f)
			{
				speed *= -1f;
			}
			if (ignoreTimeScale)
			{
				TUIActiveAnimation.Play(tUIPage.Animation, animationName, TUIDirection.Forward);
			}
			else
			{
				tUIPage.Animation.Play(animationName);
			}
			animLock++;
		}
	}

	// 0x1b5a0
	private void Play(int pageIndex, TUIPage.AnimationFlag flag, float progress, bool isSample)
	{
		if (progress >= -1f && progress <= 1f && pageIndex >= 0 && pageIndex < pages.Count)
		{
			TUIPage tUIPage = pages[pageIndex];
			string animationName = tUIPage.GetAnimationName(flag);
			AnimationState animationState = tUIPage.Animation[animationName];
			float speed = animationState.speed;
			if ((progress < 0f && speed > 0f) || (progress > 0f && speed < 0f))
			{
				speed *= -1f;
			}
			animationState.speed = speed;
			animationState.time = animationState.length * Mathf.Abs(progress);
			if (isSample)
			{
				animationState.clip.SampleAnimation(tUIPage.gameObject, animationState.time);
			}
		}
	}

	// 0x1b868
	private void Reback(int pageIndex, TUIPage.AnimationFlag flag)
	{
		if (pageIndex >= 0 && pageIndex < pages.Count)
		{
			TUIPage tUIPage = pages[pageIndex];
			string animationName = tUIPage.GetAnimationName(flag);
			float speed = tUIPage.Animation[animationName].speed;
			if (speed > 0f)
			{
				speed *= -1f;
			}
			tUIPage.Animation[animationName].speed = speed;
			if (ignoreTimeScale)
			{
				TUIActiveAnimation.Play(tUIPage.Animation, animationName, TUIDirection.Reverse);
			}
			else
			{
				tUIPage.Animation.Play(animationName);
			}
			if (ignoreTimeScale)
			{
				animLock++;
			}
			else
			{
				rebackAnimLock++;
			}
		}
	}

	// 0x1ba20
	private void Awake()
	{
		if (scenePages != null)
		{
			CurrentPage = -1;
			if (scenePages != null)
			{
				AddRange(scenePages);
			}
		}
	}

	// 0x1ba78
	private void Publish()
	{
		if (handler != null)
		{
			handler(this);
		}
	}
}
