using System.Collections;
using System.Diagnostics;
using UnityEngine;

[ExecuteInEditMode]
public class EffectAudioBehaviour : TAudioController
{
	// 0xb46c0
	public string m_AudioName = string.Empty;

	public float m_DeltaTime;

	public bool m_DeleteWhenEnd;

	public bool player_on_awake = true;

	// 0xb4714
	public void Awake()
	{
		if (player_on_awake)
		{
			PlayEffect();
		}
	}

	// 0xb4758
	public void start()
	{
	}

	// 0xb4784
	public void OnDestroy()
	{
	}

	// 0xb47b0
	public void Update()
	{
	}

	[DebuggerHidden]
	// 0xb47dc, 0x16ed50
	private IEnumerator PlaySfxDelay()
	{
		yield return new WaitForSeconds(m_DeltaTime);
		PlayAudio(m_AudioName);
	}

	// 0xb4824
	public void PlayEffect()
	{
		if (m_AudioName != string.Empty)
		{
			StartCoroutine(PlaySfxDelay());
		}
	}

	// 0xb4898
	public void StopEffect()
	{
		GameObject gameObject = null;
		Transform transform = base.transform.Find("Audio/" + m_AudioName);
		AudioControlSelfBehaviour audioControlSelfBehaviour = null;
		if ((bool)transform)
		{
			gameObject = transform.gameObject;
			if ((bool)gameObject)
			{
				audioControlSelfBehaviour = gameObject.AddComponent<AudioControlSelfBehaviour>();
			}
		}
		if (m_DeleteWhenEnd)
		{
			TAudioAuxFade component = transform.GetComponent<TAudioAuxFade>();
			if (component != null)
			{
				component.StartCoroutine(component.FadeOut(audioControlSelfBehaviour.FadeOut));
			}
			else
			{
				StopAudio(m_AudioName);
			}
		}
		if ((bool)gameObject)
		{
			gameObject.transform.parent = null;
		}
	}
}
