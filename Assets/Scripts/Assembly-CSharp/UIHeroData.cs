using System.Collections.Generic;

public class UIHeroData
{
	// 0x146d50
	public UI_MAIN_AVATAR_TYPE m_avatar_type = UI_MAIN_AVATAR_TYPE.TYPE_NONE;

	public UI_AVA_OWN_STATE m_ava_own_state = UI_AVA_OWN_STATE.STATE_NONE;

	public int m_unlock_day;

	public int m_amount;

	public string m_name = string.Empty;

	public int m_level;

	public int m_hp;

	public int m_exp;

	public int m_exp_last_level;

	public int m_exp_next_level;

	public int m_damage;

	public int m_move_speed;

	public int m_install_cartridge_time;

	public UI_WEAPON_ID m_primary_weapon_id = UI_WEAPON_ID.ID_NONE;

	public UI_WEAPON_ID m_secondary_weapon_id = UI_WEAPON_ID.ID_NONE;

	public List<UIWeaponData> m_secondary_weapons;
}
