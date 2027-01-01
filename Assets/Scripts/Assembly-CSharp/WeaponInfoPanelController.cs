using System;

public class WeaponInfoPanelController : UIPanelController
{
	public ShopWeaponItemController cur_choice_weapon;

	public TUILabel content_lv;

	public TUILabel content_damage;

	public TUILabel content_frequency;

	public TUILabel content_bullet;

	// 0x1131c8
	public void Start()
	{
	}

	// 0x1131f4
	public void Update()
	{
	}

	// 0x113220
	public void ResetWeaponInfo(ShopWeaponItemController weapon)
	{
		cur_choice_weapon = weapon;
		content_lv.Text = cur_choice_weapon.weapon.level.ToString();
		content_damage.Text = Math.Round(cur_choice_weapon.weapon.damage_val, 2).ToString();
		content_frequency.Text = Math.Round(cur_choice_weapon.weapon.frequency_val, 2).ToString() + "s";
		content_bullet.Text = cur_choice_weapon.weapon.total_bullet_count.ToString();
		if (weapon.weapon.exist_state == WeaponExistState.Owned)
		{
			content_bullet.gameObject.SetActive(true);
		}
		else
		{
			content_bullet.gameObject.SetActive(false);
		}
	}
}
