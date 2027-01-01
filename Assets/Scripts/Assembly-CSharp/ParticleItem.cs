using UnityEngine;

public class ParticleItem : PoolItem
{
	public ParticleSystem particle;

	// 0xb5788
	public override void OnItemCreate()
	{
		particle.Stop();
	}

	// 0xb57c8
	public override void OnItemActive()
	{
		base.OnItemActive();
		particle.Play();
	}

	// 0xb5810
	public override void OnItemDeactive()
	{
		particle.Stop();
		particle.Clear();
	}
}
