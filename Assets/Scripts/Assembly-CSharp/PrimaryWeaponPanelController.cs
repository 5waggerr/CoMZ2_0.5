using System.Collections.Generic;

public class PrimaryWeaponPanelController : WeaponPanelController
{
	protected bool is_inited;

	// 0x112d10
	public override void Start()
	{
		base.Start();
		panel_type = WeaponPanelType.Primary;
	}

	// 0x112d50
	public override void ResetWeaponScroller(List<WeaponData> weapon_list, string cur_weapon)
	{
		cur_choice_weapon = null;
		weapon_scroller.scrollObject.transform.localPosition = weapon_scroller_pos_ori;
		if (!is_inited)
		{
			InitWeaponList(weapon_list);
			is_inited = true;
		}
		InitWeaponChoice(cur_weapon);
	}
}
