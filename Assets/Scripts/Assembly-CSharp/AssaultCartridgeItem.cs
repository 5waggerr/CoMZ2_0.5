using UnityEngine;

public class AssaultCartridgeItem : PoolItem
{
	private GameObject cartridge;

	// 0xb40a8
	protected override void Awake()
	{
		base.Awake();
		cartridge = transform.Find("Cartridge_case_01").gameObject;
	}

	// 0xb4114
	public override void OnItemCreate()
	{
		AnimationUtil.Stop(cartridge);
	}

	// 0xb414c
	public override void OnItemActive()
	{
		base.OnItemActive();
		AnimationUtil.PlayAnimate(cartridge, "01", WrapMode.Once);
	}

	// 0xb41a0
	public override void OnItemDeactive()
	{
		AnimationUtil.Stop(cartridge);
	}
}
