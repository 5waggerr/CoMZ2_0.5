using UnityEngine;

[AddComponentMenu("TUI/Control/ActiveAnimationPlayer")]
[RequireComponent(typeof(Animation))]
public class TUIActiveAnimationPlayer : MonoBehaviour
{
	public bool loop;

	public AnimationClip anim;

	// 0x14bf0
	public TUIDirection direction = TUIDirection.Forward;

	private TUIActiveAnimation activeAnimation;

	private bool animFinished;

	// 0x14c2c
	public void Play()
	{
		if (anim != null)
		{
			AnimationClip clip = GetComponent<Animation>().GetClip(anim.name);
			if (clip == null || clip != anim)
			{
				GetComponent<Animation>().AddClip(anim, anim.name);
			}
			animFinished = false;
			activeAnimation = TUIActiveAnimation.Play(GetComponent<Animation>(), anim.name, direction);
		}
	}

	// 0x14d3c
	private void Start()
	{
		Play();
		activeAnimation.callWhenFinished = "OnActiveAnimationFinished";
	}

	// 0x14d8c
	private void LateUpdate()
	{
		if (loop && animFinished)
		{
			activeAnimation.Reset();
			Play();
		}
	}

	// 0x14de8
	private void OnActiveAnimationFinished()
	{
		animFinished = true;
	}
}
