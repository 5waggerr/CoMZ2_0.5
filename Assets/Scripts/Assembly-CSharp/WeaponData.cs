using UnityEngine;

public class WeaponData
{
	// 0x135628
	public string weapon_name = string.Empty;

	public WeaponType weapon_type;

	public float damage_val;

	public float frequency_val;

	public int level;

	public float stretch_max;

	public int clip_capacity;

	public int clip_bullet_count;

	public int total_bullet_count;

	public float damage_val_next;

	public float frequency_val_next;

	public float stretch_max_next;

	public int clip_capacity_next;

	public WeaponExistState exist_state;

	public bool is_secondary;

	// 0x135628
	public AvatarType owner = AvatarType.None;

	public WeaponConfig config;

	public int intensifier_drop_weight;

	public int UpgradePrice
	{
		// 0x13666c
		get
		{
			if (level >= config.max_level)
			{
				return 0;
			}
			if (weapon_type == WeaponType.Shield || weapon_type == WeaponType.Medicine)
			{
				int num = level;
				float num2 = (float)config.Ex_conf["priceBase"];
				float num3 = (float)config.Ex_conf["priceMax"];
				return (int)(num2 + (float)num * (num3 - num2) / (float)(config.max_level - 1));
			}
			if (!config.is_voucher_weapon)
			{
				return (int)(GameConfig.Instance.Standard_Weapon_Price_Info[level + 1] * config.up_price_ratio);
			}
			return (int)(GameConfig.Instance.Standard_Weapon_Price_Voucher_Info[level + 1] * config.up_price_ratio);
		}
	}

	// 0x135678
	public void ResetData()
	{
		int num = level - 1;
		stretch_max = config.stretch_max.base_data + (float)num * (config.stretch_max.max_data - config.stretch_max.base_data) / (float)(config.max_level - 1);
		frequency_val = config.frequency_conf.base_data + (float)num * (config.frequency_conf.max_data - config.frequency_conf.base_data) / (float)(config.max_level - 1);
		clip_capacity = (int)(config.clip_conf.base_data + (float)num * (config.clip_conf.max_data - config.clip_conf.base_data) / (float)(config.max_level - 1));
		if (weapon_type == WeaponType.Medicine)
		{
			float num2 = (float)config.Ex_conf["base_heal"];
			float num3 = (float)config.Ex_conf["max_heal"];
			damage_val = num2 + (float)num * (num3 - num2) / (float)(config.max_level - 1);
		}
		else
		{
			damage_val = GameConfig.Instance.Standard_Weapon_Dps_Info[level] * frequency_val * config.damage_ratio;
		}
		if (level < config.max_level)
		{
			num = level;
			stretch_max_next = config.stretch_max.base_data + (float)num * (config.stretch_max.max_data - config.stretch_max.base_data) / (float)(config.max_level - 1);
			frequency_val_next = config.frequency_conf.base_data + (float)num * (config.frequency_conf.max_data - config.frequency_conf.base_data) / (float)(config.max_level - 1);
			clip_capacity_next = (int)(config.clip_conf.base_data + (float)num * (config.clip_conf.max_data - config.clip_conf.base_data) / (float)(config.max_level - 1));
			if (weapon_type == WeaponType.Medicine)
			{
				float num4 = (float)config.Ex_conf["base_heal"];
				float num5 = (float)config.Ex_conf["max_heal"];
				damage_val_next = num4 + (float)num * (num5 - num4) / (float)(config.max_level - 1);
			}
			else
			{
				damage_val_next = GameConfig.Instance.Standard_Weapon_Dps_Info[level + 1] * frequency_val * config.damage_ratio;
			}
		}
		else
		{
			damage_val_next = damage_val;
			frequency_val_next = frequency_val;
			stretch_max_next = stretch_max;
			clip_capacity_next = clip_capacity;
		}
		if (is_secondary)
		{
			total_bullet_count = clip_capacity;
		}
		intensifier_drop_weight = config.intensifier_drop_weight;
	}

	// 0x135cd8
	public bool Upgrade()
	{
		if (level < config.max_level)
		{
			if (!config.is_voucher_weapon)
			{
				if (GameData.Instance.total_cash >= UpgradePrice)
				{
					GameData.Instance.total_cash -= UpgradePrice;
					level++;
					ResetData();
					return true;
				}
			}
			else if (GameData.Instance.total_voucher >= UpgradePrice)
			{
				GameData.Instance.total_voucher -= UpgradePrice;
				level++;
				ResetData();
				Debug.Log("GameData.Instance.total_voucher:" + GameData.Instance.total_voucher);
				return true;
			}
		}
		return false;
	}

	// 0x135e84
	public bool Buy()
	{
		if (exist_state == WeaponExistState.Unlocked)
		{
			if (!config.is_voucher_weapon)
			{
				if (GameData.Instance.total_cash >= config.price)
				{
					GameData.Instance.total_cash -= config.price;
					exist_state = WeaponExistState.Owned;
					return true;
				}
			}
			else if (GameData.Instance.total_voucher >= config.price)
			{
				GameData.Instance.total_voucher -= config.price;
				exist_state = WeaponExistState.Owned;
				return true;
			}
		}
		return false;
	}

	// 0x135fb0
	public void AddBullet(int count)
	{
		if (exist_state == WeaponExistState.Owned)
		{
			total_bullet_count += count;
			if (total_bullet_count > 9999)
			{
				total_bullet_count = 9999;
			}
		}
	}

	// 0x136018
	public bool BuyBulletShop()
	{
		if (exist_state == WeaponExistState.Owned)
		{
			if (total_bullet_count + config.buy_bullet_count > 9999)
			{
				return false;
			}
			if (!config.is_voucher_bullet_shop)
			{
				if (GameData.Instance.total_cash >= config.bulletCashPrice)
				{
					GameData.Instance.total_cash -= config.bulletCashPrice;
					total_bullet_count += config.buy_bullet_count;
					return true;
				}
			}
			else if (GameData.Instance.total_voucher >= config.bulletVoucherPrice)
			{
				GameData.Instance.total_voucher -= config.bulletVoucherPrice;
				total_bullet_count += config.buy_bullet_count;
				return true;
			}
		}
		return false;
	}

	// 0x136184
	public bool BuyBulletBattle()
	{
		if (exist_state == WeaponExistState.Owned)
		{
			if (!config.is_voucher_bullet_battle)
			{
				if (GameData.Instance.total_cash >= (int)((float)config.bulletCashPrice * config.battle_buttle_price_ratio))
				{
					GameData.Instance.total_cash -= (int)((float)config.bulletCashPrice * config.battle_buttle_price_ratio);
					total_bullet_count += (int)((float)config.buy_bullet_count * config.battle_buttle_count_ratio);
					return true;
				}
			}
			else if (GameData.Instance.total_voucher >= (int)((float)config.bulletVoucherPrice * config.battle_buttle_price_ratio))
			{
				GameData.Instance.total_voucher -= (int)((float)config.bulletVoucherPrice * config.battle_buttle_price_ratio);
				total_bullet_count += (int)((float)config.buy_bullet_count * config.battle_buttle_count_ratio);
				return true;
			}
		}
		return false;
	}

	// 0x1363a0
	public bool Unlock()
	{
		if (exist_state == WeaponExistState.Locked)
		{
			exist_state = WeaponExistState.Unlocked;
			return true;
		}
		return false;
	}

	// 0x1363f4
	public bool Reload()
	{
		if (clip_bullet_count < clip_capacity && (clip_bullet_count > clip_capacity || clip_bullet_count != total_bullet_count))
		{
			if (total_bullet_count > 0)
			{
				if (total_bullet_count > clip_capacity)
				{
					clip_bullet_count = clip_capacity;
				}
				else
				{
					clip_bullet_count = total_bullet_count;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	// 0x13649c
	public bool OnFire()
	{
		if (clip_bullet_count > 0)
		{
			clip_bullet_count--;
			total_bullet_count--;
			GameSceneController.Instance.player_controller.UpdateWeaponUIShow();
			return true;
		}
		return false;
	}

	// 0x13651c
	public bool EnableFire()
	{
		if (clip_bullet_count > 0)
		{
			return true;
		}
		return false;
	}

	// 0x136564
	public int GetRemainCount()
	{
		return total_bullet_count - clip_bullet_count;
	}

	// 0x1365a0
	public bool NeedReload()
	{
		return clip_bullet_count <= 0;
	}

	// 0x1365e8
	public bool EnableReload()
	{
		if (clip_bullet_count < clip_capacity && (clip_bullet_count > clip_capacity || clip_bullet_count != total_bullet_count) && total_bullet_count > 0)
		{
			return true;
		}
		return false;
	}
}
