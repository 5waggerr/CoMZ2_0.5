using System.Collections;

public class WeaponConfig
{
	public string weapon_name;

	public WeaponType wType;

	public string show_name;

	public float moveSpeedDrag;

	public bool is_voucher_weapon;

	public int price;

	public int bulletVoucherPrice;

	public int bulletCashPrice;

	public bool is_voucher_bullet_shop;

	public bool is_voucher_bullet_battle;

	// 0x136994
	public float battle_buttle_count_ratio = 1f;

	// 0x136994
	public float battle_buttle_price_ratio = 1f;

	public int initBullet;

	public int buy_bullet_count;

	public float afterFireTime;

	public float stretchRangeOffset;

	public float stretchRangeRunOffset;

	public bool is_auto_lock;

	public float recoil;

	public float combo_base;

	public float damage_ratio;

	public int up_price;

	public float up_price_ratio;

	public int max_level;

	public WeaponExistState exist_state;

	public bool is_secondary;

	// 0x136994
	public AvatarType owner = AvatarType.None;

	public UpgradeConfig frequency_conf;

	public UpgradeConfig stretch_max;

	public UpgradeConfig clip_conf;

	public int intensifier_drop_weight;

	public Hashtable Ex_conf;
}
