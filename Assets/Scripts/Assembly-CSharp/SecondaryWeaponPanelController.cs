using UnityEngine;

public class SecondaryWeaponPanelController : WeaponPanelController
{
	// 0x112e38
	public override void Start()
	{
		base.Start();
		panel_type = WeaponPanelType.Secondary;
	}

	// 0x112e78
	public override void Hide()
	{
		base.Hide();
		foreach (ShopWeaponItemController weapon_item in weapon_item_list)
		{
			Object.Destroy(weapon_item.gameObject);
		}
		weapon_item_list.Clear();
	}
}
