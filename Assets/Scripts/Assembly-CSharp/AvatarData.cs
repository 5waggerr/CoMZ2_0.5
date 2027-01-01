using UnityEngine;

public class AvatarData
{
	// 0xade58
	public string show_name = string.Empty;

	public string avatar_name = string.Empty;

	public AvatarType avatar_type = AvatarType.None;

	public string primary_equipment = "None";

	public string secondary_equipment = "None";

	public float move_speed;

	public float hp_capacity;

	public float cur_hp;

	public float damage_val;

	public float armor_val;

	public float reload_speed_val;

	public int level = 1;

	public GameDataInt cur_exp = new GameDataInt(0);

	public GameDataInt next_level_exp = new GameDataInt(0);

	public AvatarExistState exist_state;

	public AvatarConfig config;

	// 0xadf3c
	public void ResetData()
	{
		move_speed = config.speed_conf.base_data + (float)(level - 1) * (config.speed_conf.max_data - config.speed_conf.base_data) / (float)(config.max_level - 1);
		hp_capacity = (cur_hp = config.hp_conf.base_data + (float)(level - 1) * (config.hp_conf.max_data - config.hp_conf.base_data) / (float)(config.max_level - 1));
		damage_val = config.damage_conf.base_data + (float)(level - 1) * (config.damage_conf.max_data - config.damage_conf.base_data) / (float)(config.max_level - 1);
		armor_val = config.armor_conf.base_data + (float)(level - 1) * (config.armor_conf.max_data - config.armor_conf.base_data) / (float)(config.max_level - 1);
		next_level_exp = new GameDataInt((int)((GameConfig.Instance.Standary_Enemy_Info.ParaA * Mathf.Pow((float)level - GameConfig.Instance.Standary_Enemy_Info.ParaB, GameConfig.Instance.Standary_Enemy_Info.ParaK) + GameConfig.Instance.Standary_Enemy_Info.ParaC) * (float)GameConfig.Instance.GetStandaryEnemyCount((int)(float)level) * GameConfig.Instance.GetAvatarUpBattleTime(level)));
		reload_speed_val = config.reload_ratio;
	}

	// 0xae340
	public bool Upgrade()
	{
		bool flag = level < config.max_level;
		if (flag)
		{
			level++;
			ResetData();
			CheckUnlockSecondaryWeapon();
		}
		return flag;
	}

	// 0xae3a8
	public bool AddExp(int exp)
	{
		if (level < config.max_level)
		{
			cur_exp += exp;
			if (cur_exp >= next_level_exp.GetIntVal())
			{
				cur_exp -= next_level_exp.GetIntVal();
				Upgrade();
				return true;
			}
			return false;
		}
		return false;
	}

	// 0xae468
	public bool EquipWeapon(WeaponData weapon)
	{
		if (weapon.exist_state == WeaponExistState.Owned)
		{
			if (!weapon.is_secondary)
			{
				primary_equipment = weapon.weapon_name;
				return true;
			}
			if (weapon.owner == avatar_type)
			{
				secondary_equipment = weapon.weapon_name;
				return true;
			}
			return false;
		}
		return false;
	}

	// 0xae4e8
	public void Injured(float damage)
	{
		float num = damage - armor_val;
		if (num < 0f)
		{
			num = 0f;
		}
		cur_hp -= num;
	}

	// 0xae590
	public void CheckUnlockSecondaryWeapon()
	{
		foreach (int key in config.Second_Weapon_Cfg.Keys)
		{
			if (key == level)
			{
			}
		}
	}

	// 0xae6dc
	public bool Unlock()
	{
		bool flag = exist_state == AvatarExistState.Locked;
		if (flag)
		{
			exist_state = AvatarExistState.Unlocked;
		}
		return flag;
	}

	// 0xae730
	public bool Buy()
	{
		if (exist_state == AvatarExistState.Unlocked)
		{
			if (!config.is_voucher_avatar)
			{
				if (GameData.Instance.total_cash >= config.price)
				{
					GameData.Instance.total_cash -= config.price;
					exist_state = AvatarExistState.Owned;
					return true;
				}
			}
			else if (GameData.Instance.total_voucher >= config.price)
			{
				GameData.Instance.total_voucher -= config.price;
				exist_state = AvatarExistState.Owned;
				return true;
			}
		}
		return false;
	}

	// 0xae85c
	public float GetVatarHpWithLv(int lv)
	{
		return config.hp_conf.base_data + (float)(lv - 1) * (config.hp_conf.max_data - config.hp_conf.base_data) / (float)(config.max_level - 1);
	}
}
