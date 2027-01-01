using UnityEngine;

public class AnimationUtil
{
	// 0xfba94
	public static bool IsPlayingAnimation(GameObject obj, string name)
	{
		return obj.GetComponent<Animation>().IsPlaying(name);
	}

	// 0xfbae0
	public static bool AnimationEnds(GameObject obj, string name)
	{
		if (obj.GetComponent<Animation>()[name].time < obj.GetComponent<Animation>()[name].clip.length)
		{
			if (obj.GetComponent<Animation>()[name].wrapMode != WrapMode.Loop)
			{
				return false;
			}
		}
		return true;
	}

	// 0xfbbcc
	public static bool IsAnimationPlayedPercentage(GameObject obj, string aniName, float percentage)
	{
		return obj.GetComponent<Animation>()[aniName].time >= obj.GetComponent<Animation>()[aniName].clip.length * percentage;
	}

	// 0xfbc9c
	public static void PlayAnimate(GameObject obj, string animationName, WrapMode wrapMode)
	{
		if (obj.GetComponent<Animation>()[animationName] != null)
		{
			obj.GetComponent<Animation>()[animationName].wrapMode = wrapMode;
			obj.GetComponent<Animation>().Play(animationName);
		}
	}

	// 0xfbd44
	public static void CrossAnimate(GameObject obj, string animationName, WrapMode wrapMode)
	{
		if (obj.GetComponent<Animation>()[animationName] != null)
		{
			obj.GetComponent<Animation>()[animationName].wrapMode = wrapMode;
			obj.GetComponent<Animation>().CrossFade(animationName);
		}
	}

	// 0xfbdec
	public static void CrossAnimate(GameObject obj, string animationName, WrapMode wrapMode, float len)
	{
		if (obj.GetComponent<Animation>()[animationName] != null)
		{
			obj.GetComponent<Animation>()[animationName].wrapMode = wrapMode;
			obj.GetComponent<Animation>().CrossFade(animationName, len);
		}
	}

	// 0xfbeb0
	public static void BlendAnimate(GameObject obj, string animationName, WrapMode wrapMode, float len = 0.3f)
	{
		if (obj.GetComponent<Animation>()[animationName] != null)
		{
			obj.GetComponent<Animation>()[animationName].wrapMode = wrapMode;
			obj.GetComponent<Animation>().Blend(animationName, 1f, len);
		}
	}

	// 0xfbf90
	public static void Stop(GameObject obj)
	{
		if (obj.GetComponent<Animation>() != null)
		{
			obj.GetComponent<Animation>().Stop();
		}
	}

	// 0xfbff0
	public static void Stop(GameObject obj, string animationName)
	{
		if (obj.GetComponent<Animation>() != null)
		{
			obj.GetComponent<Animation>().Stop(animationName);
		}
	}

	// 0xfc058
	public static void SetAnimationSpeedWithLength(GameObject obj, string animationName, float length)
	{
		if (obj.GetComponent<Animation>()[animationName] != null)
		{
			obj.GetComponent<Animation>()[animationName].speed = obj.GetComponent<Animation>()[animationName].clip.length / length;
		}
	}
}
