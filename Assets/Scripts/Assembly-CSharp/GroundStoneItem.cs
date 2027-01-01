using UnityEngine;

public class GroundStoneItem : PoolItem
{
	private GameObject stone_1;

	private GameObject stone_2;

	// 0xb4cd4
	protected override void Awake()
	{
		base.Awake();
		stone_1 = base.transform.Find("Groud_Cranny").gameObject;
		stone_2 = base.transform.Find("Groud_Stone").gameObject;
	}

	// 0xb4d78
	public override void OnItemCreate()
	{
		AnimationUtil.Stop(stone_1);
		AnimationUtil.Stop(stone_2);
	}

	// 0xb4dbc
	public override void OnItemActive()
	{
		base.OnItemActive();
		AnimationUtil.PlayAnimate(stone_1, "01", WrapMode.Once);
		AnimationUtil.PlayAnimate(stone_2, "01", WrapMode.Once);
	}

	// 0xb4e28
	public override void OnItemDeactive()
	{
		AnimationUtil.Stop(stone_1);
		AnimationUtil.Stop(stone_2);
	}
}
