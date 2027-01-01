using UnityEngine;

public class BoomItem : PoolItem
{
	public ParticleSystem boom;

	public GameObject eff_test;

	// 0xb4564
	public override void OnItemCreate()
	{
		boom.Stop();
	}

	// 0xb45a4
	public override void OnItemActive()
	{
		base.OnItemActive();
		boom.Play();
		GetComponent<BoomFireLight>().Reset();
		if (eff_test != null)
		{
			eff_test.GetComponent<ImageScale>().StartEff();
			Camera.main.GetComponent<ImageSaveEffectManager>().eff_set.Add(eff_test);
		}
	}

	// 0xb4680
	public override void OnItemDeactive()
	{
		boom.Stop();
	}
}
