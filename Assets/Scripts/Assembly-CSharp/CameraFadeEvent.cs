using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class CameraFadeEvent : MonoBehaviour, IRoamEvent
{
	public bool isFadeIn;

	public float fadeInTime;

	public bool isFadeOut;

	public float fadeOutTime;

	public Action on_fadeout_end;

	// 0xa68a0
	public void OnRoamTrigger()
	{
		if (isFadeIn)
		{
			CameraFade.CameraFadeIn(fadeInTime);
		}
	}

	// 0xa68f8
	public void OnRoamStop()
	{
		if (isFadeOut)
		{
			CameraFade.CameraFadeOut(fadeOutTime);
			StartCoroutine("OnFadeOutEnd");
		}
	}

	// 0xa6960, 0x16e778
	[DebuggerHidden]
	private IEnumerator OnFadeOutEnd()
	{
		yield return new WaitForSeconds(fadeOutTime);
		if (on_fadeout_end != null)
		{
			on_fadeout_end();
		}
		yield return 1;
		CameraFade.Clear();
	}

	// 0xa69a8
	private void OnDestroy()
	{
		on_fadeout_end = null;
	}
}
