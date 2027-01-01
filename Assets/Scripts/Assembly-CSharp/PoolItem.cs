using UnityEngine;

public class PoolItem : MonoBehaviour
{
	protected EffectAudioBehaviour effect_audio;

	// 0xb5898
	protected virtual void Awake()
	{
		effect_audio = GetComponent<EffectAudioBehaviour>();
	}

	// 0xb58e8
	protected virtual void Start()
	{
	}

	// 0xb5914
	private void Update()
	{
	}

	// 0xb5940
	public virtual void OnItemCreate()
	{
	}

	// 0xb596c
	public virtual void OnItemActive()
	{
		if (effect_audio != null)
		{
			effect_audio.PlayEffect();
		}
	}

	// 0xb59c4
	public virtual void OnItemDeactive()
	{
	}
}
