using System.Collections.Generic;

public class UIGlobal
{
	private static UIPlayerData m_playerData;

	public static UIPlayerData PlayerData
	{
		// 0x143d58
		get
		{
			return m_playerData;
		}
		// 0x143d90
		set
		{
			m_playerData = value;
		}
	}

	// 0x143dd4
	public static UIWeaponData GetWeapData(UI_WEAPON_ID weap_id, List<UIWeaponData> weapons_data)
	{
		for (int i = 0; i < weapons_data.Count; i++)
		{
			UIWeaponData uIWeaponData = weapons_data[i];
			if (uIWeaponData.m_id == weap_id)
			{
				return uIWeaponData;
			}
		}
		return null;
	}

	// 0x143e54
	public static MainAvatarController GetAvaControl(UI_MAIN_AVATAR_TYPE ava_type, List<MainAvatarController> avas_contrl)
	{
		for (int i = 0; i < avas_contrl.Count; i++)
		{
			MainAvatarController mainAvatarController = avas_contrl[i];
			if (mainAvatarController.m_avatar_type == ava_type)
			{
				return mainAvatarController;
			}
		}
		return null;
	}

	// 0x143ed4
	public static UIHeroData GetAvaData(UI_MAIN_AVATAR_TYPE ava_type, List<UIHeroData> heros_data)
	{
		for (int i = 0; i < heros_data.Count; i++)
		{
			UIHeroData uIHeroData = heros_data[i];
			if (uIHeroData.m_avatar_type == ava_type)
			{
				return uIHeroData;
			}
		}
		return null;
	}

	// 0x143f54
	public static int GetExchagdAmount(UIDataEvent.UI_CURRCY_TYPE exchag_type, UIDataEvent.UI_CURRCY_TYPE exchagd_type, int amount)
	{
		int result = 0;
		if (exchag_type == UIDataEvent.UI_CURRCY_TYPE.TYPE_CRYSTAL)
		{
			if (exchagd_type == UIDataEvent.UI_CURRCY_TYPE.TYPE_GOLD)
			{
				result = amount * 800;
			}
			else if (exchagd_type == UIDataEvent.UI_CURRCY_TYPE.TYPE_TOKEN)
			{
				result = amount * 80;
			}
		}
		return result;
	}
}
