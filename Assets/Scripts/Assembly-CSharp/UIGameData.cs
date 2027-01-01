using System.Collections.Generic;

public class UIGameData
{
	// 0x147a78
	private UIEnvironmentData m_environment_data;

	private UIPlayerData m_player_data;

	private List<UIHeroData> m_heros_data;

	private UIHeroData m_hero_data;

	private List<UIHonorData> m_honors_data;

	private List<UITaskData> m_tasks_data;

	private UITaskData m_task_data;

	private List<UIDailyRecordData> m_daily_records_data;

	private List<UIBuyItemData> m_buy_items_data;

	private List<UIWeaponData> m_weapons_data;

	private List<UIMisnData> m_misns_data;

	public UIHeroData HeroData
	{
		// 0x147c68
		get
		{
			return m_hero_data;
		}
		// 0x147c9c
		set
		{
			m_hero_data = value;
		}
	}

	public UITaskData TaskData
	{
		// 0x147e18
		get
		{
			return m_task_data;
		}
		// 0x147e4c
		set
		{
			m_task_data = value;
		}
	}

	public List<UIMisnData> MisnData
	{
		// 0x148068
		get
		{
			if (m_misns_data == null)
			{
				m_misns_data = new List<UIMisnData>(4);
			}
			return m_misns_data;
		}
		// 0x1480cc
		set
		{
			m_misns_data = value;
		}
	}

	// 0x147aec
	public UIEnvironmentData GetEnvironmentData()
	{
		if (m_environment_data == null)
		{
			m_environment_data = new UIEnvironmentData();
		}
		return m_environment_data;
	}

	// 0x147b4c
	public void SetEnvironmentData(UIEnvironmentData environment_data)
	{
		m_environment_data = environment_data;
	}

	// 0x147b88
	public UIPlayerData GetPlayerData()
	{
		return m_player_data;
	}

	// 0x147bbc
	public void SetPlayerData(UIPlayerData player_data)
	{
		m_player_data = player_data;
	}

	// 0x147bf8
	public List<UIHeroData> GetHeroData()
	{
		return m_heros_data;
	}

	// 0x147c2c
	public void SetHeroData(List<UIHeroData> heros_data)
	{
		m_heros_data = heros_data;
	}

	// 0x147cd8
	public List<UIHonorData> GetHonorData()
	{
		if (m_honors_data == null)
		{
			m_honors_data = new List<UIHonorData>(20);
		}
		return m_honors_data;
	}

	// 0x147d3c
	public void SetHonorData(List<UIHonorData> honors_data)
	{
		m_honors_data = honors_data;
	}

	// 0x147d78
	public List<UITaskData> GetTaskData()
	{
		if (m_tasks_data == null)
		{
			m_tasks_data = new List<UITaskData>(20);
		}
		return m_tasks_data;
	}

	// 0x147ddc
	public void SetTaskData(List<UITaskData> tasks_data)
	{
		m_tasks_data = tasks_data;
	}

	// 0x147e88
	public List<UIDailyRecordData> GetDailyRecordData()
	{
		if (m_daily_records_data == null)
		{
			m_daily_records_data = new List<UIDailyRecordData>(20);
		}
		return m_daily_records_data;
	}

	// 0x147eec
	public void SetDailyRecordData(List<UIDailyRecordData> daily_records_data)
	{
		m_daily_records_data = daily_records_data;
	}

	// 0x147f28
	public List<UIBuyItemData> GetBuyItemData()
	{
		if (m_buy_items_data == null)
		{
			m_buy_items_data = new List<UIBuyItemData>(20);
		}
		return m_buy_items_data;
	}

	// 0x147f8c
	public void SetBuyItemData(List<UIBuyItemData> buy_items_data)
	{
		m_buy_items_data = buy_items_data;
	}

	// 0x147fc8
	public List<UIWeaponData> GetWeaponData()
	{
		if (m_weapons_data == null)
		{
			m_weapons_data = new List<UIWeaponData>(20);
		}
		return m_weapons_data;
	}

	// 0x14802c
	public void SetWeaponData(List<UIWeaponData> weapons_data)
	{
		m_weapons_data = weapons_data;
	}
}
