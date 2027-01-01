using UnityEngine;

public class ShotgunCartridgeItem : PoolItem
{
	private GameObject cartridge;

	// 0xb5b48
	protected override void Awake()
	{
		base.Awake();
		cartridge = base.transform.Find("Cartridge_case_01").gameObject;
	}

	// 0xb5bb4
	public override void OnItemCreate()
	{
		AnimationUtil.Stop(cartridge);
	}

	// 0xb5bec
	public override void OnItemActive()
	{
		base.OnItemActive();
		AnimationUtil.PlayAnimate(cartridge, "02", WrapMode.Once);
	}

	// 0xb5c40
	public override void OnItemDeactive()
	{
		AnimationUtil.Stop(cartridge);
	}
}
