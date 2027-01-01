using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animation))]
public class TUIPage : TUIControlImpl
{
	public enum AnimationFlag
	{
		ForwardBringIn = 0,
		ForwardDismiss = 1,
		BackBringIn = 2,
		BackDismiss = 3
	}

	public delegate void AnimationEnd(TUIPage page);

	private Animation anim;

	private Dictionary<AnimationFlag, string> flag2name;

	private AnimationEnd del;

	private AnimationEnd rebackDel;

	public Animation Animation
	{
		// 0x195b4
		get
		{
			if (null == anim)
			{
				anim = GetComponent<Animation>();
			}
			return anim;
		}
	}

	// 0x19614
	public void AddAnimationEnd(AnimationEnd del, bool isReback)
	{
		if (!isReback)
		{
			this.del = (AnimationEnd)Delegate.Combine(this.del, del);
		}
		else
		{
			rebackDel = (AnimationEnd)Delegate.Combine(rebackDel, del);
		}
	}

	// 0x196f8
	public void RemoveAnimationEnd(AnimationEnd del, bool isReback)
	{
		if (!isReback)
		{
			this.del = (AnimationEnd)Delegate.Remove(this.del, del);
		}
		else
		{
			rebackDel = (AnimationEnd)Delegate.Remove(rebackDel, del);
		}
	}

	// 0x197dc
	private void DoWhenAnimationEnd()
	{
		if (del != null)
		{
			del(this);
		}
	}

	// 0x19828
	private void DoWhenRebackAnimationEnd()
	{
		if (rebackDel != null)
		{
			rebackDel(this);
		}
	}

	// 0x19874
	public string GetAnimationName(AnimationFlag flag)
	{
		if (flag2name == null)
		{
			flag2name = new Dictionary<AnimationFlag, string>();
			IEnumerator enumerator = Animation.GetEnumerator();
			enumerator.Reset();
			for (int i = 0; i < 4; i++)
			{
				enumerator.MoveNext();
				AnimationFlag key = (AnimationFlag)Enum.ToObject(typeof(AnimationFlag), i);
				flag2name.Add(key, ((AnimationState)enumerator.Current).name);
			}
		}
		return flag2name[flag];
	}

	// 0x19a4c
	private void Start()
	{
		AnimationEvent animationEvent = new AnimationEvent();
		AnimationClip clip = GetComponent<Animation>()[GetAnimationName(AnimationFlag.ForwardBringIn)].clip;
		animationEvent.functionName = "DoWhenAnimationEnd";
		animationEvent.time = clip.length;
		clip.AddEvent(animationEvent);
		animationEvent = new AnimationEvent();
		animationEvent.functionName = "DoWhenRebackAnimationEnd";
		animationEvent.time = 0f;
		clip.AddEvent(animationEvent);

		animationEvent = new AnimationEvent();
		clip = GetComponent<Animation>()[GetAnimationName(AnimationFlag.ForwardDismiss)].clip;
		animationEvent.functionName = "DoWhenAnimationEnd";
		animationEvent.time = clip.length;
		clip.AddEvent(animationEvent);
		animationEvent = new AnimationEvent();
		animationEvent.functionName = "DoWhenRebackAnimationEnd";
		animationEvent.time = 0f;
		clip.AddEvent(animationEvent);

		animationEvent = new AnimationEvent();
		clip = GetComponent<Animation>()[GetAnimationName(AnimationFlag.BackBringIn)].clip;
		animationEvent.functionName = "DoWhenAnimationEnd";
		animationEvent.time = clip.length;
		clip.AddEvent(animationEvent);
		animationEvent = new AnimationEvent();
		animationEvent.functionName = "DoWhenRebackAnimationEnd";
		animationEvent.time = 0f;
		clip.AddEvent(animationEvent);

		animationEvent = new AnimationEvent();
		clip = GetComponent<Animation>()[GetAnimationName(AnimationFlag.BackDismiss)].clip;
		animationEvent.functionName = "DoWhenAnimationEnd";
		animationEvent.time = clip.length;
		clip.AddEvent(animationEvent);
		animationEvent = new AnimationEvent();
		animationEvent.functionName = "DoWhenRebackAnimationEnd";
		animationEvent.time = 0f;
		clip.AddEvent(animationEvent);

		TUIActiveAnimation tUIActiveAnimation = GetComponent<TUIActiveAnimation>();
		if (null == tUIActiveAnimation)
		{
			tUIActiveAnimation = base.gameObject.AddComponent<TUIActiveAnimation>();
		}
		tUIActiveAnimation.callWhenFinished = "DoWhenAnimationEnd";
	}

	// 0x1a064
	private void Update()
	{
	}
}
