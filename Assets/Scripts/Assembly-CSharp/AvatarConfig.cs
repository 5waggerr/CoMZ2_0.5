using System.Collections.Generic;

public class AvatarConfig
{
	// 0xae94c
	public string show_name = string.Empty;

	public string avatar_name;

	public AvatarType avatar_type = AvatarType.None;

	public bool is_voucher_avatar;

	public int price;

	public int up_price;

	public float up_price_factor;

	public int max_level;

	public float reload_ratio;

	public float fix_val;

	public AvatarExistState exist_state;

	public string secondary_equipment = "None";

	public UpgradeConfig hp_conf;

	public UpgradeConfig speed_conf;

	public UpgradeConfig damage_conf;

	public UpgradeConfig armor_conf;

	public UpgradeConfig extension_conf;

	public Dictionary<int, string> Second_Weapon_Cfg = new Dictionary<int, string>();
}
