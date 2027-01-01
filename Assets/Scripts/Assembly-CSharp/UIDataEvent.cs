public class UIDataEvent
{
	public class EventGetData
	{
		private string m_event_name;

		private string m_sender_name;

		// 0x145ae4
		public EventGetData(string event_name, string sender_name)
		{
			m_event_name = event_name;
			m_sender_name = sender_name;
		}

		// 0x145b2c
		public string GetEventName()
		{
			return m_event_name;
		}

		// 0x145b60
		public string GetSenderName()
		{
			return m_sender_name;
		}
	}

	public class EventSendData
	{
		private string m_event_name;

		private string m_ui_sender_name;

		private UIGameData m_game_data;

		private bool m_complete;

		// 0x145b94
		public EventSendData(string name, string sender_name, UIGameData game_data, bool complete = false)
		{
			m_event_name = name;
			m_ui_sender_name = sender_name;
			m_game_data = game_data;
			m_complete = complete;
		}

		// 0x145bf4
		public EventSendData(string name, bool complete = false)
		{
			m_event_name = name;
			m_game_data = null;
			m_complete = complete;
		}

		// 0x145c40
		public string GetEventName()
		{
			return m_event_name;
		}

		// 0x145c74
		public string GetUISenderName()
		{
			return m_ui_sender_name;
		}

		// 0x145ca8
		public UIGameData GetGameData()
		{
			return m_game_data;
		}

		// 0x145cdc
		public bool GetComplete()
		{
			return m_complete;
		}
	}

	public class EventStoreIndex
	{
		private string m_event_name;

		private int m_index;

		public int Index
		{
			// 0x145d8c
			get
			{
				return m_index;
			}
		}

		// 0x145d10
		public EventStoreIndex(string event_name, int index)
		{
			m_event_name = event_name;
			m_index = index;
		}

		// 0x145d58
		public string GetEventName()
		{
			return m_event_name;
		}
	}

	public class EventSelectAva
	{
		private string m_event_name;

		// 0x145dc0
		private UI_MAIN_AVATAR_TYPE m_avaType = UI_MAIN_AVATAR_TYPE.TYPE_NONE;

		public UI_MAIN_AVATAR_TYPE AvaType
		{
			// 0x145e40
			get
			{
				return m_avaType;
			}
		}

		// 0x145dc0
		public EventSelectAva(string event_name, UI_MAIN_AVATAR_TYPE ava_type)
		{
			m_event_name = event_name;
			m_avaType = ava_type;
		}

		// 0x145e0c
		public string GetEventName()
		{
			return m_event_name;
		}
	}

	public class EventSelectAvaComp
	{
		private bool m_result;

		public bool Result
		{
			// 0x145eb0
			get
			{
				return m_result;
			}
		}

		// 0x145e74
		public EventSelectAvaComp(bool result)
		{
			m_result = result;
		}
	}

	public class EventTellSwitch
	{
		private string m_event_name;

		private bool m_switch;

		// 0x145ee4
		public EventTellSwitch(string event_name, bool pSwitch)
		{
			m_event_name = event_name;
			m_switch = pSwitch;
		}

		// 0x145f2c
		public string GetEventName()
		{
			return m_event_name;
		}

		// 0x145f60
		public bool GetSwitch()
		{
			return m_switch;
		}
	}

	public class EventCraftPrimWeap
	{
		private string m_event_name;

		private UI_WEAPON_ID m_prim_weap_id;

		// 0x145f94
		public EventCraftPrimWeap(string event_name, UI_WEAPON_ID prim_weap_id)
		{
			m_event_name = event_name;
			m_prim_weap_id = prim_weap_id;
		}

		// 0x145fdc
		public string GetEventName()
		{
			return m_event_name;
		}

		// 0x146010
		public UI_WEAPON_ID GetPrimWeapId()
		{
			return m_prim_weap_id;
		}
	}

	public class EventCraftPrimWeapComp
	{
		private bool m_completed;

		private UI_WEAPON_ID m_prim_weap_id;

		// 0x146044
		public EventCraftPrimWeapComp(bool completed, UI_WEAPON_ID prim_weap_id)
		{
			m_completed = completed;
			m_prim_weap_id = prim_weap_id;
		}

		// 0x14608c
		public bool GetCompleted()
		{
			return m_completed;
		}

		// 0x1460c0
		public UI_WEAPON_ID GetPrimWeapId()
		{
			return m_prim_weap_id;
		}
	}

	public class EventChangePrimWeap
	{
		private string m_event_name;

		private UI_WEAPON_ID m_prim_weap_id;

		// 0x1460f4
		public EventChangePrimWeap(string event_name, UI_WEAPON_ID prim_weap_id)
		{
			m_event_name = event_name;
			m_prim_weap_id = prim_weap_id;
		}

		// 0x14613c
		public string GetEventName()
		{
			return m_event_name;
		}

		// 0x146170
		public UI_WEAPON_ID GetPrimWeapId()
		{
			return m_prim_weap_id;
		}
	}

	public class EventChagPrimWeapComp
	{
		private bool m_completed;

		private UI_WEAPON_ID m_prim_weap_id;

		// 0x1461a4
		public EventChagPrimWeapComp(bool completed, UI_WEAPON_ID prim_weap_id)
		{
			m_completed = completed;
			m_prim_weap_id = prim_weap_id;
		}

		// 0x1461ec
		public bool GetCompleted()
		{
			return m_completed;
		}

		// 0x146220
		public UI_WEAPON_ID GetPrimWeapId()
		{
			return m_prim_weap_id;
		}
	}

	public class EventUpgradePrimWeap
	{
		private UI_WEAPON_ID m_prim_weap_id;

		public UI_WEAPON_ID PrimWeapId
		{
			// 0x146290
			get
			{
				return m_prim_weap_id;
			}
		}

		// 0x146254
		public EventUpgradePrimWeap(UI_WEAPON_ID prim_weap_id)
		{
			m_prim_weap_id = prim_weap_id;
		}
	}

	public class EventBackUpgradePrimWeap
	{
		private bool m_is_suc;

		public bool IsSuc
		{
			// 0x146300
			get
			{
				return m_is_suc;
			}
			// 0x146334
			set
			{
				m_is_suc = value;
			}
		}

		// 0x1462c4
		public EventBackUpgradePrimWeap(bool is_suc)
		{
			m_is_suc = is_suc;
		}
	}

	public class EventChangeSecdWeap
	{
		private string m_event_name;

		private UI_WEAPON_ID m_weap_id;

		// 0x146370
		public EventChangeSecdWeap(string event_name, UI_WEAPON_ID weap_id)
		{
			m_event_name = event_name;
			m_weap_id = weap_id;
		}

		// 0x1463b8
		public string GetEventName()
		{
			return m_event_name;
		}

		// 0x1463ec
		public UI_WEAPON_ID GetWeapId()
		{
			return m_weap_id;
		}
	}

	public class EventChagSecdWeapComp
	{
		private bool m_completed;

		// 0x146420
		public EventChagSecdWeapComp(bool completed)
		{
			m_completed = completed;
		}

		// 0x14645c
		public bool GetCompleted()
		{
			return m_completed;
		}
	}

	public class EventUpgradeWeap
	{
		private UI_WEAPON_ID m_weap_id;

		public UI_WEAPON_ID WeapId
		{
			// 0x1464cc
			get
			{
				return m_weap_id;
			}
		}

		// 0x146490
		public EventUpgradeWeap(UI_WEAPON_ID weap_id)
		{
			m_weap_id = weap_id;
		}
	}

	public class EventBackUpgradeWeap
	{
		private bool m_is_suc;

		public bool IsSuc
		{
			// 0x14653c
			get
			{
				return m_is_suc;
			}
			// 0x146570
			set
			{
				m_is_suc = value;
			}
		}

		// 0x146500
		public EventBackUpgradeWeap(bool is_suc)
		{
			m_is_suc = is_suc;
		}
	}

	public class EventEnterMission
	{
		private UIMisnData m_misinData;

		public UIMisnData MisinData
		{
			// 0x1465e8
			get
			{
				return m_misinData;
			}
		}

		// 0x1465ac
		public EventEnterMission(UIMisnData misinData)
		{
			m_misinData = misinData;
		}
	}

	public class EventBuyBullet
	{
		private UI_WEAPON_ID m_weapId;

		private int m_bulletCount;

		private int m_amount;

		public UI_WEAPON_ID WeapId
		{
			// 0x14666c
			get
			{
				return m_weapId;
			}
			// 0x1466a0
			set
			{
				m_weapId = value;
			}
		}

		public int BulletCount
		{
			// 0x1466dc
			get
			{
				return m_bulletCount;
			}
			// 0x146710
			set
			{
				m_bulletCount = value;
			}
		}

		public int Amount
		{
			// 0x14674c
			get
			{
				return m_amount;
			}
			// 0x146780
			set
			{
				m_amount = value;
			}
		}

		// 0x14661c
		public EventBuyBullet(UI_WEAPON_ID weap_id, int bullet_count, int amount)
		{
			m_weapId = weap_id;
			m_bulletCount = bullet_count;
			m_amount = amount;
		}
	}

	public class EventBuyBulletComp
	{
		private bool m_result;

		public bool Result
		{
			// 0x1467f8
			get
			{
				return m_result;
			}
			// 0x14682c
			set
			{
				m_result = value;
			}
		}

		// 0x1467bc
		public EventBuyBulletComp(bool result)
		{
			m_result = result;
		}
	}

	public class EventDailyMisnSelectDiff
	{
		private MisnDiff m_diff;

		public MisnDiff Diff
		{
			// 0x1468a4
			get
			{
				return m_diff;
			}
		}

		// 0x146868
		public EventDailyMisnSelectDiff(MisnDiff misn_diff)
		{
			m_diff = misn_diff;
		}
	}

	public class EventDailyMisnSelectDiffComp
	{
		private bool m_result;

		public bool Result
		{
			// 0x146914
			get
			{
				return m_result;
			}
		}

		// 0x1468d8
		public EventDailyMisnSelectDiffComp(bool result)
		{
			m_result = result;
		}
	}

	public class EventBuyAvatar
	{
		// 0x146948
		private UI_MAIN_AVATAR_TYPE m_avatarType = UI_MAIN_AVATAR_TYPE.TYPE_NONE;

		private int m_amounnt;

		public UI_MAIN_AVATAR_TYPE AvatarType
		{
			// 0x146994
			get
			{
				return m_avatarType;
			}
		}

		public int Amount
		{
			// 0x1469c8
			get
			{
				return m_amounnt;
			}
		}

		// 0x146948
		public EventBuyAvatar(UI_MAIN_AVATAR_TYPE avatar_type, int amount)
		{
			m_avatarType = avatar_type;
			m_amounnt = amount;
		}
	}

	public class EventBuyAvatarComp
	{
		private bool m_result;

		// 0x1469fc
		private UI_MAIN_AVATAR_TYPE m_avatarType = UI_MAIN_AVATAR_TYPE.TYPE_NONE;

		public bool Result
		{
			// 0x146a48
			get
			{
				return m_result;
			}
		}

		public UI_MAIN_AVATAR_TYPE AvatarType
		{
			// 0x146a7c
			get
			{
				return m_avatarType;
			}
		}

		// 0x1469fc
		public EventBuyAvatarComp(bool result, UI_MAIN_AVATAR_TYPE avatar_type)
		{
			m_result = result;
			m_avatarType = avatar_type;
		}
	}

	public enum UI_CURRCY_TYPE
	{
		TYPE_NONE = 0,
		TYPE_TOKEN = 1,
		TYPE_GOLD = 2,
		TYPE_CRYSTAL = 3
	}

	public class EventExchgCurrcy
	{
		// 0x146ab0
		private string m_eventName = string.Empty;

		private UI_CURRCY_TYPE m_exchagType;

		private UI_CURRCY_TYPE m_exchagdType;

		private int m_amount;

		public string EventName
		{
			// 0x146b28
			get
			{
				return m_eventName;
			}
		}

		public UI_CURRCY_TYPE ExchagType
		{
			// 0x146b5c
			get
			{
				return m_exchagType;
			}
		}

		public UI_CURRCY_TYPE ExchagdType
		{
			// 0x146b90
			get
			{
				return m_exchagdType;
			}
		}

		public int Amount
		{
			// 0x146bc4
			get
			{
				return m_amount;
			}
		}

		// 0x146ab0
		public EventExchgCurrcy(string event_nam, UI_CURRCY_TYPE exchag_type, UI_CURRCY_TYPE exchagd_type, int amount)
		{
			m_eventName = event_nam;
			m_exchagType = exchag_type;
			m_exchagdType = exchagd_type;
			m_amount = amount;
		}
	}

	public class EventExchgCurrcyComp
	{
		// 0x146bf8
		private string m_eventName = string.Empty;

		private bool m_result;

		public string EventName
		{
			// 0x146c54
			get
			{
				return m_eventName;
			}
		}

		public bool Result
		{
			// 0x146c88
			get
			{
				return m_result;
			}
		}

		// 0x146bf8
		public EventExchgCurrcyComp(string event_nam, bool result)
		{
			m_eventName = event_nam;
			m_result = result;
		}
	}
}
