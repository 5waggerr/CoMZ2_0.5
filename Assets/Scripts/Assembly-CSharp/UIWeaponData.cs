using System.Collections.Generic;

public class UIWeaponData
{
	// 0x1470c0
	public UI_WEAPON_ID m_id;

	public bool m_unlock;

	public List<UIDebrisData> m_debris;

	public int m_amount;

	public bool m_own;

	public UIWeaponType m_type;

	public string m_name = "weapon name";

	public string m_desp = "weapon desp";

	public string m_photo;

	public int m_level = -1;

	public int m_level_max;

	public UIBulletData m_bullet = new UIBulletData();

	public int m_num_buy_bullet = -1;

	public int m_amount_buy_bullet;

	public int m_damage = -1;

	public int m_damage_added;

	public float m_fire_rate;

	public float m_fire_rate_added;

	public float m_accuracy;

	public float m_accuracy_added;

	public int m_ammo = -1;

	public int m_ammo_max = -1;

	public bool m_equiped;

	public int m_upgrade_amount_need = -1;
}
