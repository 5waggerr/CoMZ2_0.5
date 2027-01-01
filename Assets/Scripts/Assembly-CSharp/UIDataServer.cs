using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIDataServer
{
	private static UIDataServer instance;

	private UIGameData m_game_data;

	// 0x148108
	private int m_task_index = -1;

	private int m_hero_index = -1;

	// 0x14816c
	public static UIDataServer Instance()
	{
		if (instance == null)
		{
			instance = new UIDataServer();
		}
		return instance;
	}

	// 0x1481f8
	public void Initialize()
	{
		EventCenter.Instance.Register<UIDataEvent.EventGetData>(SortData);
		EventCenter.Instance.Register<UIDataEvent.EventSelectAva>(SelectAva);
		EventCenter.Instance.Register<UIDataEvent.EventStoreIndex>(StoreIndex);
		EventCenter.Instance.Register<UIDataEvent.EventTellSwitch>(DoSwitch);
		EventCenter.Instance.Register<UIDataEvent.EventCraftPrimWeap>(CraftPrimWeap);
		EventCenter.Instance.Register<UIDataEvent.EventChangePrimWeap>(ChangePrimWeap);
		EventCenter.Instance.Register<UIDataEvent.EventChangeSecdWeap>(ChangeSecdWeap);
		EventCenter.Instance.Register<UIDataEvent.EventUpgradePrimWeap>(UpgradePrimWeap);
		EventCenter.Instance.Register<UIDataEvent.EventUpgradeWeap>(UpgradeSecdWeap);
		EventCenter.Instance.Register<UIDataEvent.EventEnterMission>(EnterMission);
		EventCenter.Instance.Register<UIDataEvent.EventBuyBullet>(BuyBullet);
		EventCenter.Instance.Register<UIDataEvent.EventDailyMisnSelectDiff>(SelectDiff);
		EventCenter.Instance.Register<UIDataEvent.EventBuyAvatar>(BuyAvatar);
		EventCenter.Instance.Register<UIDataEvent.EventExchgCurrcy>(ExchgCurrcy);
	}

	// 0x14880c
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventGetData>(SortData);
		EventCenter.Instance.Unregister<UIDataEvent.EventStoreIndex>(StoreIndex);
		EventCenter.Instance.Unregister<UIDataEvent.EventTellSwitch>(DoSwitch);
		EventCenter.Instance.Unregister<UIDataEvent.EventCraftPrimWeap>(CraftPrimWeap);
		EventCenter.Instance.Unregister<UIDataEvent.EventChangePrimWeap>(ChangePrimWeap);
		EventCenter.Instance.Unregister<UIDataEvent.EventChangeSecdWeap>(ChangeSecdWeap);
		EventCenter.Instance.Unregister<UIDataEvent.EventUpgradePrimWeap>(UpgradePrimWeap);
		EventCenter.Instance.Unregister<UIDataEvent.EventUpgradeWeap>(UpgradeSecdWeap);
		EventCenter.Instance.Unregister<UIDataEvent.EventEnterMission>(EnterMission);
		EventCenter.Instance.Unregister<UIDataEvent.EventBuyBullet>(BuyBullet);
		EventCenter.Instance.Unregister<UIDataEvent.EventDailyMisnSelectDiff>(SelectDiff);
		EventCenter.Instance.Unregister<UIDataEvent.EventExchgCurrcy>(ExchgCurrcy);
	}

	// 0x148d48
	private void SortData(object sender, UIDataEvent.EventGetData pEvent)
	{
		if (m_game_data == null)
		{
			m_game_data = new UIGameData();
		}
		if (pEvent.GetEventName() == "eventenvironment")
		{
			UIEnvironmentData uIEnvironmentData = new UIEnvironmentData();
			uIEnvironmentData.m_switch_music = TAudioManager.instance.isMusicOn;
			uIEnvironmentData.m_switch_sound = TAudioManager.instance.isSoundOn;
			m_game_data.SetEnvironmentData(uIEnvironmentData);
		}
		else if (pEvent.GetEventName() == "eventplayer")
		{
			UIPlayerData uIPlayerData = new UIPlayerData();
			uIPlayerData.m_token = GameData.Instance.total_voucher.GetIntVal();
			uIPlayerData.m_gold = GameData.Instance.total_cash.GetIntVal();
			uIPlayerData.m_crystal = GameData.Instance.total_crystal.GetIntVal();
			uIPlayerData.m_avatar = (UI_MAIN_AVATAR_TYPE)GameData.Instance.cur_avatar;
			m_game_data.SetPlayerData(uIPlayerData);
		}
		else if (pEvent.GetEventName() == "eventhero")
		{
			List<UIWeaponData> list = new List<UIWeaponData>();
			Dictionary<string, WeaponData> weaponData_Set = GameData.Instance.WeaponData_Set;
			foreach (string key in GameData.Instance.WeaponData_Set.Keys)
			{
				GameData.Instance.WeaponData_Set[key].ResetData();
				if (!weaponData_Set[key].is_secondary)
				{
					UIWeaponData uIWeaponData = new UIWeaponData();
					uIWeaponData.m_id = NameId.Name2Id.GetWeapId(key);
					uIWeaponData.m_type = UIWeaponType.TYPE_PRIMARY;
					uIWeaponData.m_name = key;
					uIWeaponData.m_desp = "xxxxxx";
					uIWeaponData.m_photo = key;
					if (weaponData_Set[key].exist_state == WeaponExistState.Locked)
					{
						uIWeaponData.m_unlock = false;
						uIWeaponData.m_own = false;
					}
					else if (weaponData_Set[key].exist_state == WeaponExistState.Unlocked)
					{
						uIWeaponData.m_unlock = true;
						uIWeaponData.m_own = false;
					}
					else if (weaponData_Set[key].exist_state == WeaponExistState.Owned)
					{
						uIWeaponData.m_unlock = true;
						uIWeaponData.m_own = true;
					}
					List<UIDebrisData> list2 = new List<UIDebrisData>();
					List<WeaponFragmentList> weaponFragmentProbsState = GameData.Instance.GetWeaponFragmentProbsState(key);
					foreach (WeaponFragmentList item in weaponFragmentProbsState)
					{
						UIDebrisData uIDebrisData = new UIDebrisData();
						uIDebrisData.m_id = -1;
						uIDebrisData.m_weapon_id = uIWeaponData.m_id;
						uIDebrisData.m_photo = item.image_name;
						uIDebrisData.m_own = item.count != 0;
						list2.Add(uIDebrisData);
					}
					uIWeaponData.m_debris = list2;
					uIWeaponData.m_level = GameData.Instance.WeaponData_Set[key].level;
					uIWeaponData.m_level_max = 100;
					UIBulletData uIBulletData = new UIBulletData();
					uIBulletData.m_photo = "maizidan";
					uIWeaponData.m_bullet = uIBulletData;
					uIWeaponData.m_num_buy_bullet = weaponData_Set[key].config.buy_bullet_count;
					uIWeaponData.m_amount_buy_bullet = weaponData_Set[key].config.bulletCashPrice;
					uIWeaponData.m_damage = (int)GameData.Instance.WeaponData_Set[key].damage_val;
					uIWeaponData.m_damage_added = (int)(GameData.Instance.WeaponData_Set[key].damage_val_next - GameData.Instance.WeaponData_Set[key].damage_val);
					uIWeaponData.m_fire_rate = GameData.Instance.WeaponData_Set[key].frequency_val;
					uIWeaponData.m_fire_rate = (float)Math.Round(uIWeaponData.m_fire_rate, 3);
					uIWeaponData.m_fire_rate_added = GameData.Instance.WeaponData_Set[key].frequency_val_next - GameData.Instance.WeaponData_Set[key].frequency_val;
					uIWeaponData.m_fire_rate_added = (float)Math.Round(uIWeaponData.m_fire_rate_added, 3);
					uIWeaponData.m_accuracy = weaponData_Set[key].stretch_max;
					uIWeaponData.m_accuracy = (float)Math.Round(uIWeaponData.m_accuracy, 3);
					uIWeaponData.m_accuracy_added = GameData.Instance.WeaponData_Set[key].stretch_max_next - GameData.Instance.WeaponData_Set[key].stretch_max;
					uIWeaponData.m_accuracy_added = (float)Math.Round(uIWeaponData.m_accuracy_added, 3);
					uIWeaponData.m_ammo = GameData.Instance.WeaponData_Set[key].total_bullet_count;
					uIWeaponData.m_ammo_max = 9999;
					uIWeaponData.m_upgrade_amount_need = GameData.Instance.WeaponData_Set[key].UpgradePrice;
					uIWeaponData.m_amount = GameData.Instance.WeaponData_Set[key].config.price;
					uIWeaponData.m_level_max = GameData.Instance.WeaponData_Set[key].config.max_level;
					list.Add(uIWeaponData);
				}
			}
			m_game_data.SetWeaponData(list);
			List<UIHeroData> list3 = new List<UIHeroData>(10);
			foreach (AvatarType key2 in GameData.Instance.AvatarData_Set.Keys)
			{
				UIHeroData uIHeroData = new UIHeroData();
				uIHeroData.m_name = GameData.Instance.AvatarData_Set[key2].avatar_name;
				uIHeroData.m_avatar_type = (UI_MAIN_AVATAR_TYPE)key2;
				GameData.Instance.AvatarData_Set[key2].ResetData();
				uIHeroData.m_ava_own_state = (UI_AVA_OWN_STATE)GameData.Instance.AvatarData_Set[key2].exist_state;
				uIHeroData.m_unlock_day = 10;
				uIHeroData.m_amount = GameData.Instance.AvatarData_Set[key2].config.price;
				uIHeroData.m_level = GameData.Instance.AvatarData_Set[key2].level;
				uIHeroData.m_hp = (int)GameData.Instance.AvatarData_Set[key2].hp_capacity;
				uIHeroData.m_exp_last_level = 0;
				uIHeroData.m_exp = GameData.Instance.AvatarData_Set[key2].cur_exp.GetIntVal();
				uIHeroData.m_exp_next_level = GameData.Instance.AvatarData_Set[key2].next_level_exp.GetIntVal();
				uIHeroData.m_damage = (int)GameData.Instance.AvatarData_Set[key2].damage_val;
				uIHeroData.m_move_speed = (int)GameData.Instance.AvatarData_Set[key2].move_speed;
				uIHeroData.m_install_cartridge_time = (int)GameData.Instance.AvatarData_Set[key2].config.reload_ratio;
				uIHeroData.m_primary_weapon_id = NameId.Name2Id.GetWeapId(GameData.Instance.AvatarData_Set[key2].primary_equipment);
				uIHeroData.m_secondary_weapon_id = NameId.Name2Id.GetWeapId(GameData.Instance.AvatarData_Set[key2].secondary_equipment);
				List<UIWeaponData> list4 = new List<UIWeaponData>();
				foreach (string key3 in GameData.Instance.WeaponData_Set.Keys)
				{
					GameData.Instance.WeaponData_Set[key3].ResetData();
					if (weaponData_Set[key3].is_secondary && weaponData_Set[key3].owner == (AvatarType)uIHeroData.m_avatar_type)
					{
						UIWeaponData uIWeaponData2 = new UIWeaponData();
						uIWeaponData2.m_id = NameId.Name2Id.GetWeapId(key3);
						uIWeaponData2.m_type = UIWeaponType.TYPE_SECONDRY;
						uIWeaponData2.m_name = key3;
						uIWeaponData2.m_desp = string.Empty;
						uIWeaponData2.m_level = GameData.Instance.WeaponData_Set[key3].level;
						uIWeaponData2.m_photo = key3;
						uIWeaponData2.m_damage = (int)GameData.Instance.WeaponData_Set[key3].damage_val;
						uIWeaponData2.m_damage_added = (int)(GameData.Instance.WeaponData_Set[key3].damage_val_next - GameData.Instance.WeaponData_Set[key3].damage_val);
						uIWeaponData2.m_fire_rate = GameData.Instance.WeaponData_Set[key3].frequency_val;
						uIWeaponData2.m_fire_rate_added = GameData.Instance.WeaponData_Set[key3].frequency_val_next - GameData.Instance.WeaponData_Set[key3].frequency_val;
						uIWeaponData2.m_accuracy = (int)GameData.Instance.WeaponData_Set[key3].stretch_max;
						uIWeaponData2.m_accuracy_added = (int)(GameData.Instance.WeaponData_Set[key3].stretch_max_next - GameData.Instance.WeaponData_Set[key3].stretch_max);
						uIWeaponData2.m_ammo = GameData.Instance.WeaponData_Set[key3].total_bullet_count;
						uIWeaponData2.m_upgrade_amount_need = GameData.Instance.WeaponData_Set[key3].UpgradePrice;
						uIWeaponData2.m_equiped = GameData.Instance.AvatarData_Set[key2].secondary_equipment == key3;
						uIWeaponData2.m_amount = GameData.Instance.WeaponData_Set[key3].config.price;
						uIWeaponData2.m_level_max = GameData.Instance.WeaponData_Set[key3].config.max_level;
						if (weaponData_Set[key3].exist_state == WeaponExistState.Locked)
						{
							uIWeaponData2.m_unlock = false;
							uIWeaponData2.m_own = false;
						}
						else if (weaponData_Set[key3].exist_state == WeaponExistState.Unlocked)
						{
							uIWeaponData2.m_unlock = true;
							uIWeaponData2.m_own = false;
						}
						else if (weaponData_Set[key3].exist_state == WeaponExistState.Owned)
						{
							uIWeaponData2.m_unlock = true;
							uIWeaponData2.m_own = true;
						}
						list4.Add(uIWeaponData2);
					}
				}
				uIHeroData.m_secondary_weapons = list4;
				list3.Add(uIHeroData);
			}
			m_game_data.SetHeroData(list3);
		}
		else if (pEvent.GetEventName() == "eventindexhero")
		{
			List<UIHeroData> heroData = m_game_data.GetHeroData();
			SortData(this, new UIDataEvent.EventGetData("eventhero", "dataserver"));
			heroData = m_game_data.GetHeroData();
			foreach (UIHeroData item2 in heroData)
			{
				if (item2.m_avatar_type == (UI_MAIN_AVATAR_TYPE)m_hero_index)
				{
					m_game_data.HeroData = item2;
					break;
				}
			}
		}
		else if (pEvent.GetEventName() == "eventhonor")
		{
			List<UIHonorData> list5 = new List<UIHonorData>(20);
			for (int i = 0; i < 6; i++)
			{
				UIHonorData uIHonorData = new UIHonorData();
				uIHonorData.m_name = string.Format("honor name {0}", i);
				uIHonorData.m_description = string.Format("honor description {0}", i);
				list5.Add(uIHonorData);
			}
			m_game_data.SetHonorData(list5);
		}
		else if (pEvent.GetEventName() == "eventtask")
		{
			List<UITaskData> list6 = new List<UITaskData>(20);
			for (int j = 0; j < 5; j++)
			{
				UITaskData uITaskData = new UITaskData();
				uITaskData.m_id = j;
				uITaskData.m_name = string.Format("task name {0}", j);
				uITaskData.m_purpose = string.Format("the purpose is very shot {0}", j);
				UITaskReward uITaskReward = new UITaskReward();
				uITaskReward.m_gold = 1000 + j * 50;
				uITaskReward.m_crystal = 1000 + j * 5;
				uITaskData.m_reward = uITaskReward;
				list6.Add(uITaskData);
			}
			m_game_data.SetTaskData(list6);
		}
		else if (pEvent.GetEventName() == "eventindextask")
		{
			m_game_data.TaskData = m_game_data.GetTaskData()[m_task_index];
		}
		else if (pEvent.GetEventName() == "eventdailyrecord")
		{
			List<UIDailyRecordData> list7 = new List<UIDailyRecordData>(20);
			for (int k = 0; k < 3; k++)
			{
				UIDailyRecordData uIDailyRecordData = new UIDailyRecordData();
				uIDailyRecordData.m_id = k;
				uIDailyRecordData.m_photo = string.Format("dailyrecordphoto{0}", k);
				uIDailyRecordData.m_date = string.Format("2013-4-{0}", k + 1);
				uIDailyRecordData.m_description = string.Format("daily record description {0}", k);
				list7.Add(uIDailyRecordData);
			}
			m_game_data.SetDailyRecordData(list7);
		}
		else if (pEvent.GetEventName() == "eventbank")
		{
			List<UIBuyItemData> list8 = new List<UIBuyItemData>(20);
			for (int l = 0; l < 6; l++)
			{
				UIBuyItemData uIBuyItemData = new UIBuyItemData();
				uIBuyItemData.m_id = l;
				uIBuyItemData.m_type = BUY_ITEM_TYPE.TYPE_NONE;
				uIBuyItemData.m_photo = string.Format("SJ-{0}", l % 5 + 1);
				uIBuyItemData.m_num = 999;
				uIBuyItemData.m_price = 0.98f;
				list8.Add(uIBuyItemData);
			}
			m_game_data.SetBuyItemData(list8);
		}
		else if (pEvent.GetEventName() == "eventweapon")
		{
		}
		else if (pEvent.GetEventName() == "eventmission")
		{
			List<UIMisnData> misnsData = new List<UIMisnData>();
			GameData.Instance.SetMapMissionList(ref misnsData);
			foreach (UIMisnData item3 in misnsData)
			{
				MissionReward missionReward = null;
				MissionReward missionReward2 = null;
				if (item3.m_type == MisnType.DAIL)
				{
					missionReward = new MissionReward();
					missionReward.m_token = (int)GameData.Instance.GetMissionRewardVoucher(item3.quest_info.mission_type, item3.quest_info.is_side_quest, 1);
					missionReward.m_gold = (int)GameData.Instance.GetMissionRewardCash(item3.quest_info.mission_type, item3.quest_info.is_side_quest, 1);
					missionReward.m_crystal = (int)GameData.Instance.GetMissionRewardCrystal(item3.quest_info.mission_type, item3.quest_info.is_side_quest);
					missionReward.m_debris = new List<UIDebrisData>();
					missionReward2 = new MissionReward();
					missionReward2.m_token = (int)GameData.Instance.GetMissionRewardVoucher(item3.quest_info.mission_type, item3.quest_info.is_side_quest, 2);
					missionReward2.m_gold = (int)GameData.Instance.GetMissionRewardCash(item3.quest_info.mission_type, item3.quest_info.is_side_quest, 2);
					missionReward2.m_crystal = (int)GameData.Instance.GetMissionRewardCrystal(item3.quest_info.mission_type, item3.quest_info.is_side_quest);
					missionReward2.m_debris = new List<UIDebrisData>();
					item3.m_diff = MisnDiff.DIFF_EASY;
				}
				else
				{
					missionReward = new MissionReward();
					missionReward.m_token = (int)GameData.Instance.GetMissionRewardVoucher(item3.quest_info.mission_type, item3.quest_info.is_side_quest);
					missionReward.m_gold = (int)GameData.Instance.GetMissionRewardCash(item3.quest_info.mission_type, item3.quest_info.is_side_quest);
					missionReward.m_crystal = (int)GameData.Instance.GetMissionRewardCrystal(item3.quest_info.mission_type, item3.quest_info.is_side_quest);
					missionReward.m_debris = new List<UIDebrisData>();
				}
				string reward_prob = item3.quest_info.reward_prob;
				if (reward_prob != string.Empty)
				{
					string[] array = reward_prob.Split('|');
					int num = 0;
					string[] array2 = array;
					foreach (string text in array2)
					{
						Debug.Log("prob_name:" + text);
						WeaponFragmentProbsCfg weaponFragmentProbsCfg = GameConfig.Instance.ProbsConfig_Set[text] as WeaponFragmentProbsCfg;
						UIDebrisData uIDebrisData2 = new UIDebrisData();
						uIDebrisData2.m_id = num;
						uIDebrisData2.m_photo = weaponFragmentProbsCfg.image_name;
						uIDebrisData2.m_weapon_id = UI_WEAPON_ID.ID_NONE;
						num++;
						missionReward.m_debris.Add(uIDebrisData2);
					}
				}
				missionReward.m_avatar = new List<UI_MAIN_AVATAR_TYPE>();
				if (item3.quest_info.avatar != AvatarType.None)
				{
					missionReward.m_avatar.Add((UI_MAIN_AVATAR_TYPE)item3.quest_info.avatar);
					Debug.Log("avatar:" + item3.quest_info.avatar);
				}
				item3.m_reward = missionReward;
				if (missionReward2 != null)
				{
					item3.m_reward1 = missionReward2;
				}
			}
			m_game_data.MisnData = misnsData;
		}
		EventCenter.Instance.Publish(this, new UIDataEvent.EventSendData(pEvent.GetEventName(), pEvent.GetSenderName(), m_game_data));
	}

	// 0x14b5d4
	private void SelectAva(object sender, UIDataEvent.EventSelectAva pEvent)
	{
		if (pEvent.GetEventName() == "eventselectavatar")
		{
			GameData.Instance.cur_avatar = (AvatarType)pEvent.AvaType;
			EventCenter.Instance.Publish(this, new UIDataEvent.EventSelectAvaComp(true));
		}
	}

	// 0x14b698
	private void StoreIndex(object sender, UIDataEvent.EventStoreIndex pEvent)
	{
		if (pEvent.GetEventName() == "eventtaskindex")
		{
			m_task_index = pEvent.Index;
		}
		else if (pEvent.GetEventName() == "eventheroindex")
		{
			m_hero_index = pEvent.Index;
		}
	}

	// 0x14b738
	private void DoSwitch(object sender, UIDataEvent.EventTellSwitch pEvent)
	{
		if (pEvent.GetEventName() == "eventmusic")
		{
			if (!pEvent.GetSwitch())
			{
				Debug.Log("Music Off");
				TAudioManager.instance.isMusicOn = false;
			}
			else
			{
				Debug.Log("Music On");
				TAudioManager.instance.isMusicOn = true;
			}
		}
		else if (pEvent.GetEventName() == "eventsound")
		{
			if (!pEvent.GetSwitch())
			{
				Debug.Log("Sound Off");
				TAudioManager.instance.isSoundOn = false;
			}
			else
			{
				Debug.Log("Sound On");
				TAudioManager.instance.isSoundOn = true;
			}
		}
	}

	// 0x14b880
	private void CraftPrimWeap(object sender, UIDataEvent.EventCraftPrimWeap pEvent)
	{
		if (pEvent.GetEventName() == "eventcraftprimaryweapon")
		{
			Debug.Log(string.Concat("Craft Primary Weapon, avatarType = ", (UI_MAIN_AVATAR_TYPE)m_hero_index, ", id = ", pEvent.GetPrimWeapId(), ", name = ", NameId.Id2Name.GetWeapNam(pEvent.GetPrimWeapId())));
			GameData.Instance.WeaponData_Set[NameId.Id2Name.GetWeapNam(pEvent.GetPrimWeapId())].Buy();
			EventCenter.Instance.Publish(this, new UIDataEvent.EventCraftPrimWeapComp(true, pEvent.GetPrimWeapId()));
		}
	}

	// 0x14bab8
	private void ChangePrimWeap(object sender, UIDataEvent.EventChangePrimWeap pEvent)
	{
		if (pEvent.GetEventName() == "eventchangeprimaryweapon")
		{
			Debug.Log(string.Concat("Change Primary Weapon, avatarType = ", (UI_MAIN_AVATAR_TYPE)m_hero_index, ", id = ", pEvent.GetPrimWeapId(), ", name = ", NameId.Id2Name.GetWeapNam(pEvent.GetPrimWeapId())));
			List<UIHeroData> heroData = m_game_data.GetHeroData();
			m_game_data.HeroData.m_primary_weapon_id = pEvent.GetPrimWeapId();
			for (int i = 0; i < heroData.Count; i++)
			{
				UIHeroData uIHeroData = heroData[i];
				if (uIHeroData.m_avatar_type == (UI_MAIN_AVATAR_TYPE)m_hero_index)
				{
					string weapNam = NameId.Id2Name.GetWeapNam(uIHeroData.m_primary_weapon_id);
					GameData.Instance.AvatarData_Set[(AvatarType)uIHeroData.m_avatar_type].primary_equipment = weapNam;
					break;
				}
			}
			EventCenter.Instance.Publish(this, new UIDataEvent.EventChagPrimWeapComp(true, pEvent.GetPrimWeapId()));
		}
	}

	// 0x14bd6c
	private void ChangeSecdWeap(object sender, UIDataEvent.EventChangeSecdWeap pEvent)
	{
		if (pEvent.GetEventName() == "eventchangesecondaryweapon")
		{
			Debug.Log(string.Concat("Change Secondary Weapon, avatarType = ", (UI_MAIN_AVATAR_TYPE)m_hero_index, ", id = ", pEvent.GetWeapId(), ", name = ", NameId.Id2Name.GetWeapNam(pEvent.GetWeapId())));
			List<UIHeroData> heroData = m_game_data.GetHeroData();
			for (int i = 0; i < heroData.Count; i++)
			{
				UIHeroData uIHeroData = heroData[i];
				if (uIHeroData.m_avatar_type == (UI_MAIN_AVATAR_TYPE)m_hero_index)
				{
					string weapNam = NameId.Id2Name.GetWeapNam(uIHeroData.m_primary_weapon_id);
					GameData.Instance.AvatarData_Set[(AvatarType)uIHeroData.m_avatar_type].secondary_equipment = weapNam;
					break;
				}
			}
			EventCenter.Instance.Publish(this, new UIDataEvent.EventChagSecdWeapComp(true));
		}
	}

	// 0x14bfe4
	private void UpgradePrimWeap(object sender, UIDataEvent.EventUpgradePrimWeap pEvent)
	{
		Debug.Log(string.Concat("Upgrade Primary Weapon..., id = ", pEvent.PrimWeapId, ", name = ", NameId.Id2Name.GetWeapNam(pEvent.PrimWeapId)));
		GameData.Instance.WeaponData_Set[NameId.Id2Name.GetWeapNam(pEvent.PrimWeapId)].Upgrade();
		EventCenter.Instance.Publish(this, new UIDataEvent.EventBackUpgradePrimWeap(true));
	}

	// 0x14c178
	private void UpgradeSecdWeap(object sender, UIDataEvent.EventUpgradeWeap pEvent)
	{
		Debug.Log(string.Concat("Upgrade Secondary Weapon..., id = ", pEvent.WeapId, ", name = ", NameId.Id2Name.GetWeapNam(pEvent.WeapId)));
		GameData.Instance.WeaponData_Set[NameId.Id2Name.GetWeapNam(pEvent.WeapId)].Upgrade();
		EventCenter.Instance.Publish(this, new UIDataEvent.EventBackUpgradeWeap(true));
	}

	// 0x14c30c
	private void EnterMission(object sender, UIDataEvent.EventEnterMission pEvent)
	{
		Debug.Log("enter mission..." + pEvent.MisinData.m_nam);
		MenuAudioController.DestroyGameMenuAudio();
		GameData.Instance.MapSceneQuestInfoWrite(pEvent.MisinData.quest_info);
		SceneManager.LoadScene("Loading");
	}

	// 0x14c3a8
	private void BuyBullet(object sender, UIDataEvent.EventBuyBullet pEvent)
	{
		GameData.Instance.WeaponData_Set[NameId.Id2Name.GetWeapNam(pEvent.WeapId)].BuyBulletShop();
		EventCenter.Instance.Publish(this, new UIDataEvent.EventBuyBulletComp(true));
	}

	// 0x14c468
	private void SelectDiff(object sender, UIDataEvent.EventDailyMisnSelectDiff pEvent)
	{
		Debug.Log("select difficulty..." + pEvent.Diff);
		if (pEvent.Diff == MisnDiff.DIFF_EASY)
		{
			GameData.Instance.is_crazy_daily = false;
		}
		else if (pEvent.Diff == MisnDiff.DIFF_GENE)
		{
			GameData.Instance.is_crazy_daily = true;
		}
		EventCenter.Instance.Publish(this, new UIDataEvent.EventDailyMisnSelectDiffComp(true));
	}

	// 0x14c590
	private void BuyAvatar(object sender, UIDataEvent.EventBuyAvatar pEvent)
	{
		Debug.Log(string.Concat("buy avatar...", pEvent.AvatarType, ", ", pEvent.Amount));
		GameData.Instance.AvatarData_Set[(AvatarType)pEvent.AvatarType].Buy();
		EventCenter.Instance.Publish(this, new UIDataEvent.EventBuyAvatarComp(true, pEvent.AvatarType));
	}

	// 0x14c74c
	private void ExchgCurrcy(object sender, UIDataEvent.EventExchgCurrcy pEvent)
	{
		Debug.Log(string.Concat("exchange currency...", pEvent.ExchagType, ", ", pEvent.ExchagdType, ", ", pEvent.Amount));
		UIPlayerData playerData = m_game_data.GetPlayerData();
		if (pEvent.ExchagType == UIDataEvent.UI_CURRCY_TYPE.TYPE_CRYSTAL)
		{
			playerData.m_crystal -= pEvent.Amount;
		}
		if (pEvent.ExchagdType == UIDataEvent.UI_CURRCY_TYPE.TYPE_GOLD)
		{
			playerData.m_gold += pEvent.Amount * 800;
		}
		else if (pEvent.ExchagdType == UIDataEvent.UI_CURRCY_TYPE.TYPE_TOKEN)
		{
			playerData.m_token += pEvent.Amount * 80;
		}
		EventCenter.Instance.Publish(this, new UIDataEvent.EventExchgCurrcyComp(pEvent.EventName, true));
	}
}
