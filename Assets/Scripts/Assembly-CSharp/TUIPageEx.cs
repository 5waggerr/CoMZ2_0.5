using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Animation))]
[AddComponentMenu("TUI/Control/Frame/Page")]
public class TUIPageEx : TUIControlImpl
{
	public enum PlayingState
	{
		IDLE = 0,
		FORWARD = 1,
		FORWARD_ROLLBACK = 2,
		BACKWARD = 3,
		BACKWARD_ROLLBACK = 4
	}

	[SerializeField]
	private AnimationClip clipForward;

	[SerializeField]
	private AnimationClip clipBackward;

	private PlayingState playingState;

	public TUIPageFrameEx PageFrame
	{
		[CompilerGenerated]
		// 0x161e08
		get;
		[CompilerGenerated]
		// 0x161e3c
		set;
	}

	public Animation Animation
	{
		// 0x161e78
		get
		{
			return GetComponent<Animation>();
		}
	}

	public bool IsInAnimationPlaying
	{
		// 0x161ebc
		get
		{
			return playingState != PlayingState.IDLE;
		}
	}

	// 0x161f08
	public void PlayForward(float timePercent = 0f, bool reback = false)
	{
		playingState = ((!reback) ? PlayingState.FORWARD : PlayingState.FORWARD_ROLLBACK);
		AnimationState animationState = Animation[clipForward.name];
		animationState.time = animationState.length * timePercent;
		if (PageFrame != null && PageFrame.IsManualTime)
		{
			if (!reback)
			{
				if (timePercent < 1f)
				{
					TUIActiveAnimation tUIActiveAnimation = TUIActiveAnimation.Play(Animation, clipForward.name, TUIDirection.Forward);
					tUIActiveAnimation.callWhenFinished = "OnAnimationEnd";
				}
				else
				{
					OnAnimationEnd();
				}
			}
			else
			{
				TUIActiveAnimation tUIActiveAnimation2 = TUIActiveAnimation.Play(Animation, clipForward.name, TUIDirection.Reverse);
				tUIActiveAnimation2.callWhenFinished = "OnAnimationBegin";
			}
		}
		else
		{
			if (!reback)
			{
				animationState.speed = 1f;
			}
			else
			{
				animationState.speed = -1f;
			}
			Animation.enabled = true;
			Animation.Play(clipForward.name);
		}
		if (PageFrame != null)
		{
			PageFrame.OnPagePlayBegin(this, playingState);
		}
	}

	// 0x1621b0
	public void PlayBackward(float timePercent = 0f, bool reback = false)
	{
		playingState = ((!reback) ? PlayingState.BACKWARD : PlayingState.BACKWARD_ROLLBACK);
		AnimationState animationState = Animation[clipBackward.name];
		animationState.time = animationState.length * timePercent;
		if (PageFrame != null && PageFrame.IsManualTime)
		{
			if (!reback)
			{
				if (timePercent < 1f)
				{
					TUIActiveAnimation tUIActiveAnimation = TUIActiveAnimation.Play(Animation, clipBackward.name, TUIDirection.Forward);
					tUIActiveAnimation.callWhenFinished = "OnAnimationEnd";
				}
				else
				{
					OnAnimationEnd();
				}
			}
			else
			{
				TUIActiveAnimation tUIActiveAnimation2 = TUIActiveAnimation.Play(Animation, clipBackward.name, TUIDirection.Reverse);
				tUIActiveAnimation2.callWhenFinished = "OnAnimationBegin";
			}
		}
		else
		{
			if (!reback)
			{
				animationState.speed = 1f;
			}
			else
			{
				animationState.speed = -1f;
			}
			Animation.enabled = true;
			Animation.Play(clipBackward.name);
		}
		if (PageFrame != null)
		{
			PageFrame.OnPagePlayBegin(this, playingState);
		}
	}

	// 0x162458
	public void TrackForward(float timePercent)
	{
		clipForward.SampleAnimation(base.gameObject, clipForward.length * timePercent);
	}

	// 0x1624e0
	public void TrackBackward(float timePercent)
	{
		clipBackward.SampleAnimation(base.gameObject, clipBackward.length * timePercent);
	}

	// 0x162568
	public void Init(TUIPageFrameEx frame)
	{
		PageFrame = frame;
	}

	// 0x1625a4
	public void Start()
	{
	}

	// 0x1625d0
	private void OnAnimationEnd()
	{
		if (playingState == PlayingState.FORWARD || playingState == PlayingState.BACKWARD)
		{
			if (PageFrame != null)
			{
				PageFrame.OnPagePlayEnd(this, playingState);
			}
			playingState = PlayingState.IDLE;
		}
	}

	// 0x162648
	private void OnAnimationBegin()
	{
		if (playingState == PlayingState.FORWARD_ROLLBACK || playingState == PlayingState.BACKWARD_ROLLBACK)
		{
			if (PageFrame != null)
			{
				PageFrame.OnPagePlayEnd(this, playingState);
			}
			playingState = PlayingState.IDLE;
		}
	}
}
