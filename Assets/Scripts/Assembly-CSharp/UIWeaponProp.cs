using System.Collections.Generic;

public class UIWeaponProp
{
	private static UIWeaponProp m_instance;

	private Dictionary<string, List<UI_WEAPON_PROP>> dic;

	private Dictionary<UI_WEAPON_PROP, string> dicPropNam;

	public Dictionary<string, List<UI_WEAPON_PROP>> Dic
	{
		// 0x154ec0
		get
		{
			return dic;
		}
	}

	public Dictionary<UI_WEAPON_PROP, string> DicPropNam
	{
		// 0x154ef4
		get
		{
			return dicPropNam;
		}
	}

	// 0x154448
	public UIWeaponProp()
	{
		dic = new Dictionary<string, List<UI_WEAPON_PROP>>();
		List<UI_WEAPON_PROP> list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_ACCURACY);
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		dic.Add("AK47", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_ACCURACY);
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		dic.Add("MP5", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_ACCURACY);
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		dic.Add("M16", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_ACCURACY);
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		dic.Add("Gatlin", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_ACCURACY);
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		dic.Add("Winchester1200", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_ACCURACY);
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		dic.Add("Xm1014", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_ACCURACY);
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		dic.Add("RPG", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_ACCURACY);
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		dic.Add("PGM", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_ACCURACY);
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		dic.Add("44Magnum", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_DURABILITY);
		dic.Add("Baseball", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_AMMO);
		list.Add(UI_WEAPON_PROP.PROP_TREATMENT);
		dic.Add("Medicine", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DURABILITY);
		dic.Add("Shield", list);
		list = new List<UI_WEAPON_PROP>();
		list.Add(UI_WEAPON_PROP.PROP_DAMAGE);
		list.Add(UI_WEAPON_PROP.PROP_FIRE_RATE);
		list.Add(UI_WEAPON_PROP.PROP_DURABILITY);
		dic.Add("Chainsaw", list);
		dicPropNam = new Dictionary<UI_WEAPON_PROP, string>();
		dicPropNam.Add(UI_WEAPON_PROP.PROP_DAMAGE, "Damage");
		dicPropNam.Add(UI_WEAPON_PROP.PROP_FIRE_RATE, "Rate of Fire");
		dicPropNam.Add(UI_WEAPON_PROP.PROP_ACCURACY, "Accuracy");
		dicPropNam.Add(UI_WEAPON_PROP.PROP_AMMO, "Ammo");
		dicPropNam.Add(UI_WEAPON_PROP.PROP_DURABILITY, "Durability");
		dicPropNam.Add(UI_WEAPON_PROP.PROP_TREATMENT, "Treatment");
	}

	// 0x154e34
	public static UIWeaponProp Instance()
	{
		if (m_instance == null)
		{
			m_instance = new UIWeaponProp();
		}
		return m_instance;
	}

	// 0x154f28
	public float GetPropValF(int flag, UI_WEAPON_PROP weap_prop, UIWeaponData weap_data)
	{
		float result = 0f;
		if (weap_prop == UI_WEAPON_PROP.PROP_FIRE_RATE)
		{
			result = ((flag != 0) ? weap_data.m_fire_rate_added : weap_data.m_fire_rate);
		}
		else if (weap_prop == UI_WEAPON_PROP.PROP_ACCURACY)
		{
			result = ((flag != 0) ? weap_data.m_accuracy_added : weap_data.m_accuracy);
		}
		return result;
	}

	// 0x155004
	public int GetPropValI(int flag, UI_WEAPON_PROP weap_prop, UIWeaponData weap_data)
	{
		int result = 0;
		if (weap_prop == UI_WEAPON_PROP.PROP_DAMAGE)
		{
			result = ((flag != 0) ? weap_data.m_damage_added : weap_data.m_damage);
		}
		else if (weap_prop == UI_WEAPON_PROP.PROP_AMMO)
		{
			result = ((flag == 0) ? weap_data.m_ammo : 0);
		}
		else if (weap_prop == UI_WEAPON_PROP.PROP_TREATMENT)
		{
			result = ((flag != 0) ? weap_data.m_damage_added : weap_data.m_damage);
		}
		else if (weap_prop == UI_WEAPON_PROP.PROP_DURABILITY)
		{
			result = ((flag == 0) ? weap_data.m_ammo : 0);
		}
		return result;
	}
}
