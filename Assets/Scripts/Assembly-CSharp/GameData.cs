using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using LitJson;
using UnityEngine;

public class GameData : MonoBehaviour
{
	public enum DailyMissionStatus
	{
		Disenable = 0,
		Free = 1,
		Crystal = 2
	}

	public enum GameSceneState
	{
		None = 0,
		Shop = 1,
		Gaming = 2
	}

	private static GameData instance;

	public DateTime last_checked_date_now;

	public DateTime next_cd_date;

	// 0xd8744
	public string cur_save_date = string.Empty;

	public string save_date = string.Empty;

	public int daily_mission_count;

	public bool daily_mode_enable;

	public bool is_crazy_daily;

	public GameDataInt total_cash = new GameDataInt(0);

	public GameDataInt total_crystal = new GameDataInt(0);

	public GameDataInt total_voucher = new GameDataInt(0);

	public int day_level;

	public int main_mission_level;

	public AvatarType cur_avatar = AvatarType.None;

	public Dictionary<string, WeaponData> WeaponData_Set = new Dictionary<string, WeaponData>();

	public Dictionary<AvatarType, AvatarData> AvatarData_Set = new Dictionary<AvatarType, AvatarData>();

	public Dictionary<string, GameProb> GameStoryProbs_Set = new Dictionary<string, GameProb>();

	public Dictionary<string, GameProb> WeaponFragmentProbs_Set = new Dictionary<string, GameProb>();

	public Dictionary<string, GameProb> WeaponIntensifierProbs_Set = new Dictionary<string, GameProb>();

	public List<int> side_quest_list = new List<int>();

	public GameSceneState scene_state;

	public string loading_to_scene = "test_new1";

	public QuestInfo cur_quest_info;

	public Action reset_nist_time_error;

	public Action reset_nist_time_finish;

	public float sensitivity_ratio = 0.4f;

	// 0xd895c
	public static GameData Instance
	{
		get
		{
			return instance;
		}
	}

	// 0xd8994
	private void Awake()
	{
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// 0xd89e0
	private void Init()
	{
		daily_mission_count = 0;
		day_level = 1;
		main_mission_level = 1;
		total_cash = new GameDataInt(3000);
		total_crystal = new GameDataInt(10);
		total_voucher = new GameDataInt(5000);
		cur_avatar = AvatarType.Human;
		foreach (AvatarConfig value in GameConfig.Instance.AvatarConfig_Set.Values)
		{
			AvatarData avatarData = new AvatarData();
			avatarData.show_name = value.show_name;
			avatarData.avatar_name = value.avatar_name;
			avatarData.avatar_type = value.avatar_type;
			avatarData.secondary_equipment = value.secondary_equipment;
			avatarData.config = value;
			avatarData.level = 1;
			avatarData.cur_exp = new GameDataInt(0);
			avatarData.exist_state = value.exist_state;
			avatarData.primary_equipment = "MP5";
			AvatarData_Set[avatarData.avatar_type] = avatarData;
		}
		foreach (WeaponConfig value2 in GameConfig.Instance.WeaponConfig_Set.Values)
		{
			WeaponData weaponData = new WeaponData();
			weaponData.weapon_name = value2.weapon_name;
			weaponData.weapon_type = value2.wType;
			weaponData.is_secondary = value2.is_secondary;
			weaponData.owner = value2.owner;
			weaponData.config = value2;
			weaponData.total_bullet_count = value2.initBullet;
			weaponData.level = 1;
			weaponData.exist_state = value2.exist_state;
			WeaponData_Set[weaponData.weapon_name] = weaponData;
		}
		cur_quest_info = new QuestInfo();
		cur_quest_info.mission_type = MissionType.Cleaner;
		if (!LoadData())
		{
			SaveData();
		}
		foreach (WeaponData value3 in WeaponData_Set.Values)
		{
			value3.ResetData();
		}
	}

	// 0xd8ffc
	public static void CheckGameData()
	{
		if (!GameObject.Find("GameData"))
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("GameData")) as GameObject;
			gameObject.name = "GameData";
			instance.Init();
		}
	}

	// 0xd90d8
	public void SaveData()
	{
		Configure configure = new Configure();
		configure.AddSection("Save", string.Empty, string.Empty);
		configure.AddValueSingle("Save", "Cash", total_cash.ToString(), string.Empty, string.Empty);
		configure.AddValueSingle("Save", "Crystal", total_crystal.ToString(), string.Empty, string.Empty);
		configure.AddValueSingle("Save", "Voucher", total_voucher.ToString(), string.Empty, string.Empty);
		configure.AddValueSingle("Save", "DayLevel", day_level.ToString(), string.Empty, string.Empty);
		configure.AddValueSingle("Save", "MainQuestLevel", main_mission_level.ToString(), string.Empty, string.Empty);
		configure.AddValueSingle("Save", "AvatarType", ((int)cur_avatar).ToString(), string.Empty, string.Empty);
		configure.AddValueSingle("Save", "SensitivityRatio", sensitivity_ratio.ToString(), string.Empty, string.Empty);
		ArrayList arrayList = new ArrayList();
		foreach (WeaponData value in WeaponData_Set.Values)
		{
			StringLine stringLine = new StringLine();
			stringLine.AddString(value.weapon_name);
			stringLine.AddString(((int)value.weapon_type).ToString());
			stringLine.AddString(value.level.ToString());
			stringLine.AddString(value.total_bullet_count.ToString());
			stringLine.AddString(((int)value.exist_state).ToString());
			arrayList.Add(stringLine.content);
		}
		configure.AddValueArray2("Save", "WeaponsData", arrayList, string.Empty, string.Empty);
		configure.AddValueSingle("Save", "WeaponsDataCount", arrayList.Count.ToString(), string.Empty, string.Empty);
		ArrayList arrayList2 = new ArrayList();
		foreach (AvatarData value2 in AvatarData_Set.Values)
		{
			StringLine stringLine2 = new StringLine();
			stringLine2.AddString(value2.avatar_name);
			stringLine2.AddString(((int)value2.avatar_type).ToString());
			stringLine2.AddString(value2.secondary_equipment);
			stringLine2.AddString(value2.level.ToString());
			stringLine2.AddString(value2.cur_exp.ToString());
			stringLine2.AddString(((int)value2.exist_state).ToString());
			stringLine2.AddString(value2.primary_equipment);
			arrayList2.Add(stringLine2.content);
		}
		configure.AddValueArray2("Save", "AvatarsData", arrayList2, string.Empty, string.Empty);
		configure.AddValueSingle("Save", "AvatarsDataCount", arrayList2.Count.ToString(), string.Empty, string.Empty);
		ArrayList arrayList3 = new ArrayList();
		foreach (string key in GameStoryProbs_Set.Keys)
		{
			StringLine stringLine3 = new StringLine();
			stringLine3.AddString(key);
			stringLine3.AddString(GameStoryProbs_Set[key].count.ToString());
			arrayList3.Add(stringLine3.content);
		}
		configure.AddValueArray2("Save", "StoryProbData", arrayList3, string.Empty, string.Empty);
		configure.AddValueSingle("Save", "StoryProbDataCount", arrayList3.Count.ToString(), string.Empty, string.Empty);
		ArrayList arrayList4 = new ArrayList();
		foreach (string key2 in WeaponFragmentProbs_Set.Keys)
		{
			StringLine stringLine4 = new StringLine();
			stringLine4.AddString(key2);
			stringLine4.AddString(WeaponFragmentProbs_Set[key2].count.ToString());
			arrayList4.Add(stringLine4.content);
		}
		configure.AddValueArray2("Save", "FragmentProbData", arrayList4, string.Empty, string.Empty);
		configure.AddValueSingle("Save", "FragmentProbDataCount", arrayList4.Count.ToString(), string.Empty, string.Empty);
		ArrayList arrayList5 = new ArrayList();
		foreach (string key3 in WeaponIntensifierProbs_Set.Keys)
		{
			StringLine stringLine5 = new StringLine();
			stringLine5.AddString(key3);
			stringLine5.AddString(WeaponIntensifierProbs_Set[key3].count.ToString());
			arrayList5.Add(stringLine5.content);
		}
		configure.AddValueArray2("Save", "IntensifierProbData", arrayList5, string.Empty, string.Empty);
		configure.AddValueSingle("Save", "IntensifierProbDataCount", arrayList5.Count.ToString(), string.Empty, string.Empty);
		StringLine stringLine6 = new StringLine();
		int num = 0;
		foreach (int item in side_quest_list)
		{
			num++;
			stringLine6.AddString(item.ToString());
		}
		configure.AddValueArray("Save", "SideQuestOrder", stringLine6.content, string.Empty, string.Empty);
		configure.AddValueSingle("Save", "SideQuestOrderCount", num.ToString(), string.Empty, string.Empty);
		string writeString = configure.Save();
		writeString = Encipher(writeString);
		Utils.FileWriteString(Utils.SavePath() + "CoMZ2.save", writeString);
	}

	// 0xda860
	public void SaveDailyData()
	{
		Configure configure = new Configure();
		configure.AddSection("Save", string.Empty, string.Empty);
		configure.AddValueSingle("Save", "SavDate", cur_save_date, string.Empty, string.Empty);
		configure.AddValueSingle("Save", "DailyMissionCount", daily_mission_count.ToString(), string.Empty, string.Empty);
		string writeString = configure.Save();
		writeString = Encipher(writeString);
		Utils.FileWriteString(Utils.SavePath() + "CoMZ2Daily.save", writeString);
	}

	// 0xdaa80
	public bool LoadData()
	{
		string content = string.Empty;
		if (!Utils.FileReadString(Utils.SavePath() + "CoMZ2.save", ref content))
		{
			return false;
		}
		Configure configure = new Configure();
		content = Encipher(content);
		configure.Load(content);
		total_cash = new GameDataInt(int.Parse(configure.GetSingle("Save", "Cash")));
		total_crystal = new GameDataInt(int.Parse(configure.GetSingle("Save", "Crystal")));
		total_voucher = new GameDataInt(int.Parse(configure.GetSingle("Save", "Voucher")));
		day_level = int.Parse(configure.GetSingle("Save", "DayLevel"));
		main_mission_level = int.Parse(configure.GetSingle("Save", "MainQuestLevel"));
		cur_avatar = (AvatarType)int.Parse(configure.GetSingle("Save", "AvatarType"));
		sensitivity_ratio = float.Parse(configure.GetSingle("Save", "SensitivityRatio"));
		int num = int.Parse(configure.GetSingle("Save", "WeaponsDataCount"));
		for (int i = 0; i < num; i++)
		{
			string array = configure.GetArray2("Save", "WeaponsData", i, 0);
			WeaponData weaponData = null;
			if (WeaponData_Set.ContainsKey(array))
			{
				weaponData = WeaponData_Set[array];
				weaponData.level = int.Parse(configure.GetArray2("Save", "WeaponsData", i, 2));
				weaponData.total_bullet_count = int.Parse(configure.GetArray2("Save", "WeaponsData", i, 3));
				weaponData.exist_state = (WeaponExistState)int.Parse(configure.GetArray2("Save", "WeaponsData", i, 4));
			}
		}
		num = int.Parse(configure.GetSingle("Save", "AvatarsDataCount"));
		for (int j = 0; j < num; j++)
		{
			AvatarType key = (AvatarType)int.Parse(configure.GetArray2("Save", "AvatarsData", j, 1));
			AvatarData avatarData = null;
			if (AvatarData_Set.ContainsKey(key))
			{
				avatarData = AvatarData_Set[key];
				avatarData.secondary_equipment = configure.GetArray2("Save", "AvatarsData", j, 2);
				avatarData.level = int.Parse(configure.GetArray2("Save", "AvatarsData", j, 3));
				avatarData.cur_exp = new GameDataInt(int.Parse(configure.GetArray2("Save", "AvatarsData", j, 4)));
				avatarData.exist_state = (AvatarExistState)int.Parse(configure.GetArray2("Save", "AvatarsData", j, 5));
				avatarData.primary_equipment = configure.GetArray2("Save", "AvatarsData", j, 6);
			}
		}
		GameStoryProbs_Set.Clear();
		num = int.Parse(configure.GetSingle("Save", "StoryProbDataCount"));
		for (int k = 0; k < num; k++)
		{
			string array2 = configure.GetArray2("Save", "StoryProbData", k, 0);
			int count = int.Parse(configure.GetArray2("Save", "StoryProbData", k, 1));
			GameProb gameProb = new GameProb();
			gameProb.prob_cfg = GameConfig.Instance.ProbsConfig_Set[array2];
			gameProb.count = count;
			GameStoryProbs_Set.Add(array2, gameProb);
		}
		WeaponFragmentProbs_Set.Clear();
		num = int.Parse(configure.GetSingle("Save", "FragmentProbDataCount"));
		for (int l = 0; l < num; l++)
		{
			string array3 = configure.GetArray2("Save", "FragmentProbData", l, 0);
			int count2 = int.Parse(configure.GetArray2("Save", "FragmentProbData", l, 1));
			GameProb gameProb2 = new GameProb();
			gameProb2.prob_cfg = GameConfig.Instance.ProbsConfig_Set[array3];
			gameProb2.count = count2;
			WeaponFragmentProbs_Set.Add(array3, gameProb2);
		}
		WeaponIntensifierProbs_Set.Clear();
		num = int.Parse(configure.GetSingle("Save", "IntensifierProbDataCount"));
		for (int m = 0; m < num; m++)
		{
			string array4 = configure.GetArray2("Save", "IntensifierProbData", m, 0);
			int count3 = int.Parse(configure.GetArray2("Save", "IntensifierProbData", m, 1));
			GameProb gameProb3 = new GameProb();
			gameProb3.prob_cfg = GameConfig.Instance.ProbsConfig_Set[array4];
			gameProb3.count = count3;
			WeaponIntensifierProbs_Set.Add(array4, gameProb3);
		}
		num = int.Parse(configure.GetSingle("Save", "SideQuestOrderCount"));
		for (int n = 0; n < num; n++)
		{
			int item = int.Parse(configure.GetArray("Save", "SideQuestOrder", n));
			side_quest_list.Add(item);
		}
		return true;
	}

	// 0xdb5f4
	public bool LoadDailyData()
	{
		string content = string.Empty;
		if (!Utils.FileReadString(Utils.SavePath() + "CoMZ2Daily.save", ref content))
		{
			return false;
		}
		Configure configure = new Configure();
		content = Encipher(content);
		configure.Load(content);
		save_date = configure.GetSingle("Save", "SavDate");
		daily_mission_count = int.Parse(configure.GetSingle("Save", "DailyMissionCount"));
		if (save_date != cur_save_date)
		{
			UnityEngine.Debug.Log("Reset DailyMissionCount!");
			save_date = cur_save_date;
			daily_mission_count = 0;
			SaveDailyData();
		}
		return true;
	}

	// 0xdb78c
	public List<WeaponData> GetOwnerWeapons()
	{
		List<WeaponData> list = new List<WeaponData>();
		foreach (WeaponData value in WeaponData_Set.Values)
		{
			if (value.exist_state == WeaponExistState.Owned)
			{
				list.Add(value);
			}
		}
		return list;
	}

	// 0xdb94c
	public List<WeaponData> GetCouldIntensifierWeapons()
	{
		List<WeaponData> list = new List<WeaponData>();
		foreach (WeaponData value in WeaponData_Set.Values)
		{
			if (value.exist_state == WeaponExistState.Owned)
			{
				list.Add(value);
			}
		}
		return list;
	}

	// 0xdbb0c
	public void DropIntensifierRandom(List<WeaponData> WeaponSet)
	{
		int num = 0;
		foreach (WeaponData item in WeaponSet)
		{
			num += item.intensifier_drop_weight;
		}
		int num2 = UnityEngine.Random.Range(1, num);
		int num3 = 0;
		foreach (WeaponData item2 in WeaponSet)
		{
			num3 += item2.intensifier_drop_weight;
			if (num3 >= num2)
			{
				UnityEngine.Debug.Log("drop intensifier, weapon name:" + item2.weapon_name);
				break;
			}
		}
	}

	// 0xdbd94
	public bool CheckStoryProbCombine(int level)
	{
		List<GameProb> list = new List<GameProb>();
		foreach (GameProb value in GameStoryProbs_Set.Values)
		{
			GameStoryProbsCfg gameStoryProbsCfg = value.prob_cfg as GameStoryProbsCfg;
			if (gameStoryProbsCfg.level == level)
			{
				list.Add(value);
			}
		}
		int num = 0;
		foreach (GameProb item in list)
		{
			GameStoryProbsCfg gameStoryProbsCfg2 = item.prob_cfg as GameStoryProbsCfg;
			num += gameStoryProbsCfg2.weight * item.count;
		}
		if (num >= 10)
		{
			foreach (GameProb item2 in list)
			{
				GameStoryProbs_Set.Remove(item2.prob_cfg.prob_name);
			}
			return true;
		}
		return false;
	}

	// 0xdc248
	public List<GameProb> GetWeaponFragmentProbs(string weapon_name)
	{
		List<GameProb> list = new List<GameProb>();
		foreach (GameProb value in WeaponFragmentProbs_Set.Values)
		{
			WeaponFragmentProbsCfg weaponFragmentProbsCfg = value.prob_cfg as WeaponFragmentProbsCfg;
			if (weaponFragmentProbsCfg.weapon_name == weapon_name)
			{
				list.Add(value);
			}
		}
		return list;
	}

	// 0xdc45c
	public bool CheckFragmentProbCombine(string weapon_name)
	{
		if (WeaponData_Set[weapon_name].exist_state != 0)
		{
			UnityEngine.Debug.Log("Weapon:" + weapon_name + "can not combine,it is already combined.");
			return false;
		}
		List<GameProb> weaponFragmentProbs = GetWeaponFragmentProbs(weapon_name);
		int num = 0;
		foreach (GameProb item in weaponFragmentProbs)
		{
			WeaponFragmentProbsCfg weaponFragmentProbsCfg = item.prob_cfg as WeaponFragmentProbsCfg;
			num += weaponFragmentProbsCfg.weight * item.count;
		}
		if (num >= 10)
		{
			return true;
		}
		return false;
	}

	// 0xdc674
	public bool WeaponCombine(string weapon_name)
	{
		List<GameProb> weaponFragmentProbs = GetWeaponFragmentProbs(weapon_name);
		int num = 0;
		foreach (GameProb item in weaponFragmentProbs)
		{
			WeaponFragmentProbsCfg weaponFragmentProbsCfg = item.prob_cfg as WeaponFragmentProbsCfg;
			if (weaponFragmentProbsCfg.weapon_name == weapon_name)
			{
				num += item.count * weaponFragmentProbsCfg.weight;
			}
		}
		if (num >= 10)
		{
			foreach (GameProb item2 in weaponFragmentProbs)
			{
				WeaponFragmentProbs_Set.Remove(item2.prob_cfg.prob_name);
			}
			instance.WeaponData_Set[weapon_name].exist_state = WeaponExistState.Owned;
			return true;
		}
		return false;
	}

	// 0xdc98c
	public List<WeaponData> GetPrimaryWeapons()
	{
		List<WeaponData> list = new List<WeaponData>();
		foreach (WeaponData value in WeaponData_Set.Values)
		{
			if (!value.is_secondary)
			{
				list.Add(value);
			}
		}
		return list;
	}

	// 0xdcb4c
	public List<WeaponData> GetSecondaryWeaponsFor(AvatarType avatar_type)
	{
		List<WeaponData> list = new List<WeaponData>();
		foreach (WeaponData value in WeaponData_Set.Values)
		{
			if (value.is_secondary && value.owner == avatar_type)
			{
				list.Add(value);
			}
		}
		return list;
	}

	// 0xdcd1c
	public void ResetCurNistTime()
	{
		UnityEngine.Debug.Log("ResetCurNistTime...");
		StartCoroutine(ResetCurServerTime());
	}

	// 0xdcd80, 0x170774
	[DebuggerHidden]
	public IEnumerator ResetCurServerTime()
	{
		string url = "http://97.74.205.45:7600/gameapi/GameCommonNo.do?action=groovy&json={\"cmd\":\"GetServerTime\"}";
		WWW www = new WWW(url);
		yield return www;
		if (www.error != null)
		{
			daily_mode_enable = false;
			if (reset_nist_time_error != null)
			{
				reset_nist_time_error();
			}
			yield break;
		}
		JsonData jsonData = JsonMapper.ToObject(www.text);
		string text = jsonData["code"].ToString();
		if (text == "0")
		{
			string text2 = jsonData["datetime"].ToString();
			string[] array = text2.Split(' ');
			string[] array2 = array[0].Split('-');
			string[] array3 = array[1].Split(':');
			int year = int.Parse(array2[0]);
			int month = int.Parse(array2[1]);
			int day = int.Parse(array2[2]);
			int hour = int.Parse(array3[0]);
			int minute = int.Parse(array3[1]);
			int second = int.Parse(array3[2]);
			last_checked_date_now = new DateTime(year, month, day, hour, minute, second);
			next_cd_date = last_checked_date_now.AddDays(1.0);
			next_cd_date = new DateTime(next_cd_date.Year, next_cd_date.Month, next_cd_date.Day, 0, 0, 0);
			UnityEngine.Debug.Log("last_checked_date_now:" + last_checked_date_now);
			UnityEngine.Debug.Log("next_cd_date:" + next_cd_date);
			UnityEngine.Debug.Log("cd:" + (next_cd_date - last_checked_date_now) + " totalSec:" + (next_cd_date - last_checked_date_now).TotalSeconds);
			string text3 = last_checked_date_now.Year.ToString() + last_checked_date_now.Month.ToString() + last_checked_date_now.Day.ToString();
			cur_save_date = text3;
			daily_mode_enable = true;
			if (!LoadDailyData())
			{
				SaveDailyData();
			}
			if (reset_nist_time_finish != null)
			{
				reset_nist_time_finish();
			}
		}
		else
		{
			daily_mode_enable = false;
			if (reset_nist_time_error != null)
			{
				reset_nist_time_error();
			}
		}
	}

	// 0xdcdc8
	public void ResetSideQuestOrder()
	{
		foreach (QuestInfo item in GameConfig.Instance.Side_Quest_Order)
		{
			side_quest_list.Add(item.index);
		}
	}

	// 0xdcf1c
	public void SetMapMissionList(ref List<UIMisnData> misnsData)
	{
		if (GameConfig.Instance.Main_Quest_Order.ContainsKey(instance.main_mission_level))
		{
			UIMisnData uIMisnData = new UIMisnData();
			uIMisnData.m_type = MisnType.PRIM;
			uIMisnData.quest_info = GameConfig.Instance.Main_Quest_Order[instance.main_mission_level];
			uIMisnData.m_nam = uIMisnData.quest_info.mission_type.ToString();
			uIMisnData.m_purp = uIMisnData.quest_info.mission_tag;
			misnsData.Add(uIMisnData);
		}
		if (instance.side_quest_list.Count == 0)
		{
			instance.ResetSideQuestOrder();
			instance.SaveData();
		}
		int index = instance.side_quest_list[0];
		UIMisnData uIMisnData2 = new UIMisnData();
		uIMisnData2.m_type = MisnType.SECD;
		uIMisnData2.quest_info = GameConfig.Instance.Side_Quest_Order[index];
		uIMisnData2.quest_info.RandomQuestScene();
		uIMisnData2.m_nam = uIMisnData2.quest_info.mission_type.ToString();
		uIMisnData2.m_purp = uIMisnData2.quest_info.mission_tag;
		misnsData.Add(uIMisnData2);
		if (instance.side_quest_list.Count > 1)
		{
			int index2 = instance.side_quest_list[1];
			UIMisnData uIMisnData3 = new UIMisnData();
			uIMisnData3.m_type = MisnType.SECD;
			uIMisnData3.quest_info = GameConfig.Instance.Side_Quest_Order[index2];
			uIMisnData3.quest_info.RandomQuestScene();
			uIMisnData3.m_nam = uIMisnData3.quest_info.mission_type.ToString();
			uIMisnData3.m_purp = uIMisnData3.quest_info.mission_tag;
			misnsData.Add(uIMisnData3);
		}
	}

	// 0xdd324
	public void MapSceneQuestInfoWrite(QuestInfo info)
	{
		instance.cur_quest_info = info;
		instance.loading_to_scene = instance.cur_quest_info.scene_name;
		if (instance.cur_quest_info.mission_type == MissionType.Daily)
		{
			instance.daily_mission_count++;
			instance.SaveDailyData();
		}
	}

	// 0xdd408
	public List<WeaponFragmentList> GetWeaponFragmentProbsState(string weapon_name)
	{
		List<WeaponFragmentList> list = new List<WeaponFragmentList>();
		List<GameProb> weaponFragmentProbs = GetWeaponFragmentProbs(weapon_name);
		List<WeaponFragmentProbsCfg> weaponFragmentProb = GameConfig.Instance.GetWeaponFragmentProb(weapon_name);
		foreach (WeaponFragmentProbsCfg item in weaponFragmentProb)
		{
			WeaponFragmentList weaponFragmentList = new WeaponFragmentList(item.prob_name, 0, item.image_name);
			foreach (GameProb item2 in weaponFragmentProbs)
			{
				WeaponFragmentProbsCfg weaponFragmentProbsCfg = item2.prob_cfg as WeaponFragmentProbsCfg;
				if (weaponFragmentProbsCfg != null && item.prob_name == weaponFragmentProbsCfg.prob_name)
				{
					weaponFragmentList.count += item2.count;
				}
			}
			list.Add(weaponFragmentList);
		}
		return list;
	}

	// 0xdd778
	public float GetSideEnemyStandardReward()
	{
		return GameConfig.Instance.Standary_Enemy_Info.ParaA * Mathf.Pow((float)instance.day_level - GameConfig.Instance.Standary_Enemy_Info.ParaB, GameConfig.Instance.Standary_Enemy_Info.ParaK) + GameConfig.Instance.Standary_Enemy_Info.ParaC;
	}

	// 0xdd8ec
	public float GetSideEnemyStandardRewardTotal()
	{
		return GetSideEnemyStandardReward() * GameConfig.Instance.GetStandaryEnemyCount(instance.day_level);
	}

	// 0xdd99c
	public float GetMissionRewardCash(MissionType mission_type, bool is_side_quest, int crazy_daily = 0)
	{
		float sideEnemyStandardRewardTotal = GetSideEnemyStandardRewardTotal();
		float result = 0f;
		if (is_side_quest && mission_type == MissionType.Daily)
		{
			if (crazy_daily == 0)
			{
				result = ((!instance.is_crazy_daily) ? (GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_a * sideEnemyStandardRewardTotal) : (GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_b * sideEnemyStandardRewardTotal));
			}
			else if (crazy_daily == 1)
			{
				result = GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_a * sideEnemyStandardRewardTotal;
			}
			else if (crazy_daily == 2)
			{
				result = GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_b * sideEnemyStandardRewardTotal;
			}
		}
		else if (!is_side_quest)
		{
			result = GameConfig.Instance.Main_Quest_Difficulty_Set[instance.main_mission_level].finish_reward;
		}
		else
		{
			result = GameConfig.Instance.Mission_Finish_Reward_Info.side_ratio * sideEnemyStandardRewardTotal;
		}
		return result;
	}

	// 0xddbd4
	public float GetMissionRewardCrystal(MissionType mission_type, bool is_side_quest)
	{
		float result = 0f;
		if (is_side_quest && mission_type == MissionType.Daily)
		{
		}
		else if (!is_side_quest)
		{
			result = 2f;
		}
		return result;
	}

	// 0xddc6c
	public float GetMissionRewardVoucher(MissionType mission_type, bool is_side_quest, int crazy_daily = 0)
	{
		float result = 0f;
		if (is_side_quest && mission_type == MissionType.Daily)
		{
			if (crazy_daily == 0)
			{
				result = ((!instance.is_crazy_daily) ? ((float)(int)(GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_voucher_base * GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_voucher_a)) : ((float)(int)(GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_voucher_base * GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_voucher_b)));
			}
			else if (crazy_daily == 1)
			{
				result = (int)(GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_voucher_base * GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_voucher_a);
			}
			else if (crazy_daily == 2)
			{
				result = (int)(GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_voucher_base * GameConfig.Instance.Mission_Finish_Reward_Info.daily_ratio_voucher_b);
			}
		}
		else if (!is_side_quest)
		{
		}
		return result;
	}

	// 0xddeb4
	public void ShowActivityIndicator()
	{
		StartCoroutine(StartActivityIndicator());
	}

	// 0xddf00, 0x171150
	[DebuggerHidden]
	private IEnumerator StartActivityIndicator()
	{
#if UNITY_IOS
		Handheld.SetActivityIndicatorStyle(UnityEngine.iOS.ActivityIndicatorStyle.Medium);
#endif
		yield return 1;
	}

	// 0xddf40
	public void StopActivityIndicator()
	{
	}

	// 0xddf70
	public DailyMissionStatus EnableDailyMission()
	{
		if (daily_mode_enable && daily_mission_count < 1)
		{
			return DailyMissionStatus.Free;
		}
		if (daily_mode_enable && daily_mission_count < 2)
		{
			return DailyMissionStatus.Crystal;
		}
		return DailyMissionStatus.Disenable;
	}

	// 0xddfe0
	public string Encipher(string data_encipher)
	{
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			int num = 17;
			char[] array = data_encipher.ToCharArray();
			char[] array2 = data_encipher.ToCharArray();
			char[] array3 = new char[2];
			array3[1] = '\0';
			for (int i = 0; i < array.Length; i++)
			{
				array3[0] = array[i];
				string s = new string(array3);
				int num2 = char.ConvertToUtf32(s, 0);
				num2 ^= num;
				array2[i] = char.ConvertFromUtf32(num2)[0];
			}
			return new string(array2);
		}
		return data_encipher;
	}
}
