using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class GameConfig : MonoBehaviour
{
	private static GameConfig instance;

	// 0xca8d8
	public Dictionary<string, WeaponConfig> WeaponConfig_Set = new Dictionary<string, WeaponConfig>();

	public Dictionary<AvatarType, AvatarConfig> AvatarConfig_Set = new Dictionary<AvatarType, AvatarConfig>();

	public Dictionary<EnemyType, EnemyConfig> EnemyConfig_Set = new Dictionary<EnemyType, EnemyConfig>();

	public Dictionary<NpcType, NpcConfig> NpcConfig_Set = new Dictionary<NpcType, NpcConfig>();

	public Dictionary<int, EnemyWaveInfoList> EnemyWaveInfo_Normal_Set = new Dictionary<int, EnemyWaveInfoList>();

	public Dictionary<int, EnemyWaveInfoList> EnemyWaveInfo_Boss_Set = new Dictionary<int, EnemyWaveInfoList>();

	public Dictionary<int, EnemyWaveInfoList> EnemyWaveInfo_Npc_Set = new Dictionary<int, EnemyWaveInfoList>();

	public Dictionary<int, EnemyWaveInfoList> EnemyWaveInfo_Daily_Set = new Dictionary<int, EnemyWaveInfoList>();

	public Dictionary<string, GameProbsCfg> ProbsConfig_Set = new Dictionary<string, GameProbsCfg>();

	public List<QuestInfo> Side_Quest_Order = new List<QuestInfo>();

	public Dictionary<int, QuestInfo> Main_Quest_Order = new Dictionary<int, QuestInfo>();

	public Dictionary<int, PlayerComboBuff> Player_Combo_Buff_Info = new Dictionary<int, PlayerComboBuff>();

	public List<string> clean_mission_list = new List<string>();

	public List<string> time_mission_list = new List<string>();

	public List<string> convoy_mission_list = new List<string>();

	public List<string> res_mission_list = new List<string>();

	public List<string> boss_mission_list = new List<string>();

	public List<string> daily_mission_list = new List<string>();

	public Dictionary<int, MainQuestDifficultyInfo> Main_Quest_Difficulty_Set = new Dictionary<int, MainQuestDifficultyInfo>();

	public Dictionary<int, SideQuestHpDifficultyInfo> Side_Quest_Hp_Difficulty_Set = new Dictionary<int, SideQuestHpDifficultyInfo>();

	public Dictionary<int, SideQuestDmgDifficultyInfo> Side_Quest_Dmg_Difficulty_Set = new Dictionary<int, SideQuestDmgDifficultyInfo>();

	public Dictionary<int, SideQuestHpDifficultyInfo> Daily_Quest_Hp_Difficulty_Set = new Dictionary<int, SideQuestHpDifficultyInfo>();

	public Dictionary<int, SideQuestDmgDifficultyInfo> Daily_Quest_Dmg_Difficulty_Set = new Dictionary<int, SideQuestDmgDifficultyInfo>();

	public Dictionary<int, StandardWeaponDpsInfo> Standard_Weapon_Dps_Set = new Dictionary<int, StandardWeaponDpsInfo>();

	public Dictionary<int, StandardWeaponPriceInfo> Standard_Weapon_Price_Set = new Dictionary<int, StandardWeaponPriceInfo>();

	public Dictionary<int, StandardWeaponPriceInfo> Standard_Weapon_Price_Voucher_Set = new Dictionary<int, StandardWeaponPriceInfo>();

	public Dictionary<int, float> Standard_Weapon_Dps_Info = new Dictionary<int, float>();

	public Dictionary<int, float> Standard_Weapon_Price_Info = new Dictionary<int, float>();

	public Dictionary<int, float> Standard_Weapon_Price_Voucher_Info = new Dictionary<int, float>();

	public StandaryEnemyInfo Standary_Enemy_Info = new StandaryEnemyInfo();

	public MissionEnemyRewardInfo Mission_Enemy_Reward_Info = new MissionEnemyRewardInfo();

	public MissionFinishRewardInfo Mission_Finish_Reward_Info = new MissionFinishRewardInfo();

	public Dictionary<int, AvatarUpInfo> Avatar_Up_Info_Set = new Dictionary<int, AvatarUpInfo>();

	public Dictionary<int, StandaryEnemyCountInfo> Standary_Enemy_Count_Set = new Dictionary<int, StandaryEnemyCountInfo>();

	public EditorMode editor_mode = new EditorMode();

	public bool Load_finished;

	// 0xcae48
	public static GameConfig Instance
	{
		get
		{
			return instance;
		}
	}

	// 0xcae80
	private void Awake()
	{
		instance = this;
		Object.DontDestroyOnLoad(gameObject);
	}

	// 0xcaecc
	private void Init()
	{
		LoadAvatarConfig();
		LoadWeaponConfig();
		LoadEnemyConfig();
		LoadNpcConfig();
		LoadProbsConfig();
		LoadEnemyWaveConfig();
		LoadMainQuestConfig();
		LoadSideQuestConfig();
		LoadMainQuestDifficultyConfig();
		LoadSideQuestDifficultyConfig();
		LoadDailyQuestDifficultyConfig();
		LoadStandardWeaponConfig();
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor)
		{
			LoadEditorConfig();
		}
		Application.targetFrameRate = 120;
		Load_finished = true;
	}

	// 0xcaf88
	public static void CheckGameConfig()
	{
		if (!GameObject.Find("GameConfig"))
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("GameConfig")) as GameObject;
			gameObject.name = "GameConfig";
			instance.Init();
		}
	}

	// 0xcb064
	public void LoadEditorConfig()
	{
		string xml = LoadConfigFile("Config/EditorModeCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlNodeList elementsByTagName = documentElement.GetElementsByTagName("EditorMode");
		XmlElement xmlElement = (XmlElement)elementsByTagName[0];
		editor_mode.is_enable = int.Parse(xmlElement.GetAttribute("editorMode")) == 1;
		editor_mode.editor_mission_type = int.Parse(xmlElement.GetAttribute("missionType"));
		editor_mode.editor_camera_roam = int.Parse(xmlElement.GetAttribute("cameraRoam")) == 1;
	}

	// 0xcb23c
	public void LoadWeaponConfig()
	{
		string xml = LoadConfigFile("Config/WeaponCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("Weapon"))
		{
			WeaponConfig weaponConfig = new WeaponConfig();
			weaponConfig.weapon_name = item.GetAttribute("weapon_name");
			weaponConfig.wType = GetWeaponTypeFromCfg(item.GetAttribute("type"));
			weaponConfig.show_name = item.GetAttribute("showName");
			weaponConfig.moveSpeedDrag = float.Parse(item.GetAttribute("moveSpeedDrag"));
			weaponConfig.is_voucher_weapon = int.Parse(item.GetAttribute("voucherWeapon")) == 1;
			weaponConfig.price = int.Parse(item.GetAttribute("price"));
			weaponConfig.is_voucher_bullet_shop = int.Parse(item.GetAttribute("voucherBulletShop")) == 1;
			weaponConfig.is_voucher_bullet_battle = int.Parse(item.GetAttribute("voucherBulletBattle")) == 1;
			weaponConfig.battle_buttle_count_ratio = float.Parse(item.GetAttribute("battleButtleCountRatio"));
			weaponConfig.battle_buttle_price_ratio = float.Parse(item.GetAttribute("battleButtlePriceRatio"));
			weaponConfig.bulletVoucherPrice = int.Parse(item.GetAttribute("bulletVoucherPrice"));
			weaponConfig.bulletCashPrice = int.Parse(item.GetAttribute("bulletCashPrice"));
			weaponConfig.initBullet = int.Parse(item.GetAttribute("initBullet"));
			weaponConfig.buy_bullet_count = int.Parse(item.GetAttribute("buyBulletCount"));
			weaponConfig.intensifier_drop_weight = int.Parse(item.GetAttribute("IntensifierDropWeight"));
			weaponConfig.damage_ratio = float.Parse(item.GetAttribute("dmgRatio"));
			weaponConfig.up_price_ratio = float.Parse(item.GetAttribute("upPriceRatio"));
			weaponConfig.up_price = int.Parse(item.GetAttribute("basePrice"));
			weaponConfig.max_level = int.Parse(item.GetAttribute("maxLevel"));
			weaponConfig.afterFireTime = float.Parse(item.GetAttribute("AfterFireTime"));
			weaponConfig.combo_base = float.Parse(item.GetAttribute("ComboBase"));
			weaponConfig.stretchRangeOffset = float.Parse(item.GetAttribute("stretchRange"));
			weaponConfig.stretchRangeRunOffset = float.Parse(item.GetAttribute("stretchRangeRun"));
			weaponConfig.is_auto_lock = int.Parse(item.GetAttribute("AutoLock")) == 1;
			weaponConfig.recoil = float.Parse(item.GetAttribute("Recoil"));
			weaponConfig.exist_state = (WeaponExistState)int.Parse(item.GetAttribute("existState"));
			weaponConfig.is_secondary = int.Parse(item.GetAttribute("secondaryWeapon")) == 1;
			weaponConfig.owner = GetAvatarTypeFromCfg(item.GetAttribute("owner"));
			XmlElement element = item.GetElementsByTagName("Frequency")[0] as XmlElement;
			weaponConfig.frequency_conf = GetUpgradeCfg(element);
			XmlElement element2 = item.GetElementsByTagName("stretchMaxRange")[0] as XmlElement;
			weaponConfig.stretch_max = GetUpgradeCfg(element2);
			XmlElement element3 = item.GetElementsByTagName("Clip")[0] as XmlElement;
			weaponConfig.clip_conf = GetUpgradeCfg(element3);
			XmlElement xmlElement = item.GetElementsByTagName("Ex")[0] as XmlElement;
			if (xmlElement != null)
			{
				weaponConfig.Ex_conf = GetWeaponExCfg(xmlElement, weaponConfig.wType);
			}
			WeaponConfig_Set[weaponConfig.weapon_name] = weaponConfig;
		}
	}

	// 0xcbd9c
	public void LoadEnemyConfig()
	{
		string xml = LoadConfigFile("Config/EnemyCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("Monster"))
		{
			EnemyConfig enemyConfig = new EnemyConfig();
			enemyConfig.enemy_name = item.GetAttribute("name");
			enemyConfig.enemy_type = GetEnemyTypeFromCfg(enemyConfig.enemy_name);
			enemyConfig.view_range = float.Parse(item.GetAttribute("viewRange"));
			enemyConfig.attack_range = float.Parse(item.GetAttribute("attackRange"));
			enemyConfig.speed_val = float.Parse(item.GetAttribute("walkSpeed"));
			enemyConfig.attack_frequency = float.Parse(item.GetAttribute("attackFrequency"));
			enemyConfig.missionWeight = float.Parse(item.GetAttribute("missionWeight"));
			enemyConfig.hp_ratio = float.Parse(item.GetAttribute("hpRatio"));
			enemyConfig.damage_ratio = float.Parse(item.GetAttribute("damRatio"));
			enemyConfig.reward_ratio = float.Parse(item.GetAttribute("rewardRatio"));
			enemyConfig.attack_priority = GetEnemyPriorityFromCfg(item.GetAttribute("priority"));
			XmlElement xmlElement = item.GetElementsByTagName("Ex")[0] as XmlElement;
			if (xmlElement != null)
			{
				enemyConfig.Ex_conf = GetEnemyExCfg(xmlElement, enemyConfig.enemy_type);
			}
			EnemyConfig_Set[enemyConfig.enemy_type] = enemyConfig;
		}
		foreach (XmlElement item2 in documentElement.GetElementsByTagName("StandardMonsterCount"))
		{
			StandaryEnemyCountInfo standaryEnemyCountInfo = new StandaryEnemyCountInfo();
			int key = int.Parse(item2.GetAttribute("levelRange"));
			standaryEnemyCountInfo.base_val = float.Parse(item2.GetAttribute("base"));
			standaryEnemyCountInfo.para = float.Parse(item2.GetAttribute("para"));
			Standary_Enemy_Count_Set[key] = standaryEnemyCountInfo;
		}
		XmlElement xmlElement2 = documentElement.GetElementsByTagName("StandardMonster")[0] as XmlElement;
		Standary_Enemy_Info.ParaA = float.Parse(xmlElement2.GetAttribute("paraA"));
		Standary_Enemy_Info.ParaB = float.Parse(xmlElement2.GetAttribute("paraB"));
		Standary_Enemy_Info.ParaC = float.Parse(xmlElement2.GetAttribute("paraC"));
		Standary_Enemy_Info.ParaK = float.Parse(xmlElement2.GetAttribute("paraK"));
		XmlElement xmlElement3 = documentElement.GetElementsByTagName("MissionMonsterReward")[0] as XmlElement;
		Mission_Enemy_Reward_Info.main_ratio = float.Parse(xmlElement3.GetAttribute("ratioMain"));
		Mission_Enemy_Reward_Info.side_ratio = float.Parse(xmlElement3.GetAttribute("ratioSide"));
		Mission_Enemy_Reward_Info.daily_ratio_a = float.Parse(xmlElement3.GetAttribute("ratioDailyA"));
		Mission_Enemy_Reward_Info.daily_ratio_b = float.Parse(xmlElement3.GetAttribute("ratioDailyB"));
		XmlElement xmlElement4 = documentElement.GetElementsByTagName("MissionFinishReward")[0] as XmlElement;
		Mission_Finish_Reward_Info.side_ratio = float.Parse(xmlElement4.GetAttribute("ratioSide"));
		Mission_Finish_Reward_Info.daily_ratio_a = float.Parse(xmlElement4.GetAttribute("ratioDailyA"));
		Mission_Finish_Reward_Info.daily_ratio_b = float.Parse(xmlElement4.GetAttribute("ratioDailyB"));
		Mission_Finish_Reward_Info.daily_ratio_voucher_a = float.Parse(xmlElement4.GetAttribute("ratioDailyVoucherA"));
		Mission_Finish_Reward_Info.daily_ratio_voucher_b = float.Parse(xmlElement4.GetAttribute("ratioDailyVoucherB"));
		Mission_Finish_Reward_Info.daily_ratio_voucher_base = float.Parse(xmlElement4.GetAttribute("ratioDailyVoucherBase"));
	}

	// 0xccc08
	public void LoadAvatarConfig()
	{
		string xml = LoadConfigFile("Config/AvatarCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("Avatar"))
		{
			AvatarConfig avatarConfig = new AvatarConfig();
			avatarConfig.show_name = item.GetAttribute("showName");
			avatarConfig.avatar_name = item.GetAttribute("avatar_name");
			avatarConfig.avatar_type = GetAvatarTypeFromCfg(item.GetAttribute("type"));
			avatarConfig.is_voucher_avatar = int.Parse(item.GetAttribute("voucherAvatar")) == 1;
			avatarConfig.price = int.Parse(item.GetAttribute("price"));
			avatarConfig.up_price_factor = float.Parse(item.GetAttribute("upPriceFactor"));
			avatarConfig.up_price = int.Parse(item.GetAttribute("basePrice"));
			avatarConfig.max_level = int.Parse(item.GetAttribute("maxLevel"));
			avatarConfig.reload_ratio = float.Parse(item.GetAttribute("reloadRatio"));
			avatarConfig.fix_val = float.Parse(item.GetAttribute("fixVal"));
			avatarConfig.exist_state = (AvatarExistState)int.Parse(item.GetAttribute("existState"));
			avatarConfig.secondary_equipment = item.GetAttribute("secondaryWeapon");
			XmlElement element = item.GetElementsByTagName("HP")[0] as XmlElement;
			avatarConfig.hp_conf = GetUpgradeCfg(element);
			XmlElement element2 = item.GetElementsByTagName("Speed")[0] as XmlElement;
			avatarConfig.speed_conf = GetUpgradeCfg(element2);
			XmlElement element3 = item.GetElementsByTagName("Damage")[0] as XmlElement;
			avatarConfig.damage_conf = GetUpgradeCfg(element3);
			XmlElement element4 = item.GetElementsByTagName("Armor")[0] as XmlElement;
			avatarConfig.armor_conf = GetUpgradeCfg(element4);
			XmlElement element5 = item.GetElementsByTagName("Ex")[0] as XmlElement;
			avatarConfig.extension_conf = GetUpgradeCfg(element5);
			foreach (XmlElement item2 in item.GetElementsByTagName("SecondWeapon"))
			{
				avatarConfig.Second_Weapon_Cfg[int.Parse(item2.GetAttribute("level"))] = item2.GetAttribute("weapon");
			}
			AvatarConfig_Set[avatarConfig.avatar_type] = avatarConfig;
		}
		foreach (XmlElement item3 in documentElement.GetElementsByTagName("AvatarExp"))
		{
			AvatarUpInfo avatarUpInfo = new AvatarUpInfo();
			int key = int.Parse(item3.GetAttribute("levelRange"));
			avatarUpInfo.ParaA = float.Parse(item3.GetAttribute("ParaA"));
			avatarUpInfo.ParaB = float.Parse(item3.GetAttribute("ParaB"));
			Avatar_Up_Info_Set[key] = avatarUpInfo;
		}
		foreach (XmlElement item4 in documentElement.GetElementsByTagName("AvatarCombo"))
		{
			PlayerComboBuff playerComboBuff = new PlayerComboBuff();
			int key2 = int.Parse(item4.GetAttribute("level"));
			playerComboBuff.damage_ratio = float.Parse(item4.GetAttribute("DmgRatio"));
			playerComboBuff.rate_ratio = float.Parse(item4.GetAttribute("RateRatio"));
			Player_Combo_Buff_Info[key2] = playerComboBuff;
		}
	}

	// 0xcdd78
	public void LoadMainQuestDifficultyConfig()
	{
		string xml = LoadConfigFile("Config/MainQuestDifficultyCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("MainQuestDifficulty"))
		{
			MainQuestDifficultyInfo mainQuestDifficultyInfo = new MainQuestDifficultyInfo();
			int key = int.Parse(item.GetAttribute("level"));
			mainQuestDifficultyInfo.playerHp = float.Parse(item.GetAttribute("playerHp"));
			mainQuestDifficultyInfo.playerDps = float.Parse(item.GetAttribute("playerDps"));
			mainQuestDifficultyInfo.weaponDps = float.Parse(item.GetAttribute("weaponDps"));
			mainQuestDifficultyInfo.killTime = float.Parse(item.GetAttribute("killTime"));
			mainQuestDifficultyInfo.deathTime = float.Parse(item.GetAttribute("deathTime"));
			mainQuestDifficultyInfo.comboVal = float.Parse(item.GetAttribute("comboVal"));
			mainQuestDifficultyInfo.reward = float.Parse(item.GetAttribute("reward"));
			mainQuestDifficultyInfo.finish_reward = float.Parse(item.GetAttribute("finishReward"));
			Main_Quest_Difficulty_Set[key] = mainQuestDifficultyInfo;
		}
	}

	// 0xce2a0
	public void LoadSideQuestDifficultyConfig()
	{
		string xml = LoadConfigFile("Config/SideQuestDifficultyCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("SideQuestHpDifficulty"))
		{
			SideQuestHpDifficultyInfo sideQuestHpDifficultyInfo = new SideQuestHpDifficultyInfo();
			int key = int.Parse(item.GetAttribute("levelRange"));
			sideQuestHpDifficultyInfo.hp_n = int.Parse(item.GetAttribute("hpN"));
			sideQuestHpDifficultyInfo.hpParaA = float.Parse(item.GetAttribute("hpParaA"));
			sideQuestHpDifficultyInfo.hpParaB = float.Parse(item.GetAttribute("hpParaB"));
			Side_Quest_Hp_Difficulty_Set[key] = sideQuestHpDifficultyInfo;
		}
		foreach (XmlElement item2 in documentElement.GetElementsByTagName("SideQuestDmgDifficulty"))
		{
			SideQuestDmgDifficultyInfo sideQuestDmgDifficultyInfo = new SideQuestDmgDifficultyInfo();
			int key2 = int.Parse(item2.GetAttribute("levelRange"));
			sideQuestDmgDifficultyInfo.dmg_n = int.Parse(item2.GetAttribute("dmgN"));
			sideQuestDmgDifficultyInfo.dmgParaA = float.Parse(item2.GetAttribute("dmgParaA"));
			sideQuestDmgDifficultyInfo.dmgParaB = float.Parse(item2.GetAttribute("dmgParaB"));
			Side_Quest_Dmg_Difficulty_Set[key2] = sideQuestDmgDifficultyInfo;
		}
	}

	// 0xce9dc
	public void LoadDailyQuestDifficultyConfig()
	{
		string xml = LoadConfigFile("Config/DailyQuestDifficultyCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("DailyQuestHpDifficulty"))
		{
			SideQuestHpDifficultyInfo sideQuestHpDifficultyInfo = new SideQuestHpDifficultyInfo();
			int key = int.Parse(item.GetAttribute("levelRange"));
			sideQuestHpDifficultyInfo.hp_n = int.Parse(item.GetAttribute("hpN"));
			sideQuestHpDifficultyInfo.hpParaA = float.Parse(item.GetAttribute("hpParaA"));
			sideQuestHpDifficultyInfo.hpParaB = float.Parse(item.GetAttribute("hpParaB"));
			Daily_Quest_Hp_Difficulty_Set[key] = sideQuestHpDifficultyInfo;
		}
		foreach (XmlElement item2 in documentElement.GetElementsByTagName("DailyQuestDmgDifficulty"))
		{
			SideQuestDmgDifficultyInfo sideQuestDmgDifficultyInfo = new SideQuestDmgDifficultyInfo();
			int key2 = int.Parse(item2.GetAttribute("levelRange"));
			sideQuestDmgDifficultyInfo.dmg_n = int.Parse(item2.GetAttribute("dmgN"));
			sideQuestDmgDifficultyInfo.dmgParaA = float.Parse(item2.GetAttribute("dmgParaA"));
			sideQuestDmgDifficultyInfo.dmgParaB = float.Parse(item2.GetAttribute("dmgParaB"));
			Daily_Quest_Dmg_Difficulty_Set[key2] = sideQuestDmgDifficultyInfo;
		}
	}

	// 0xcf118
	public void LoadStandardWeaponConfig()
	{
		string xml = LoadConfigFile("Config/StandardWeaponCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("StandardWeaponDps"))
		{
			StandardWeaponDpsInfo standardWeaponDpsInfo = new StandardWeaponDpsInfo();
			int key = int.Parse(item.GetAttribute("levelRange"));
			standardWeaponDpsInfo.base_val = float.Parse(item.GetAttribute("base"));
			standardWeaponDpsInfo.para_val = float.Parse(item.GetAttribute("para"));
			Standard_Weapon_Dps_Set[key] = standardWeaponDpsInfo;
		}
		foreach (XmlElement item2 in documentElement.GetElementsByTagName("StandardWeaponPrice"))
		{
			StandardWeaponPriceInfo standardWeaponPriceInfo = new StandardWeaponPriceInfo();
			int key2 = int.Parse(item2.GetAttribute("levelRange"));
			standardWeaponPriceInfo.base_val = float.Parse(item2.GetAttribute("base"));
			standardWeaponPriceInfo.para_val = float.Parse(item2.GetAttribute("para"));
			Standard_Weapon_Price_Set[key2] = standardWeaponPriceInfo;
		}
		foreach (XmlElement item3 in documentElement.GetElementsByTagName("StandardWeaponVoucher"))
		{
			StandardWeaponPriceInfo standardWeaponPriceInfo2 = new StandardWeaponPriceInfo();
			int key3 = int.Parse(item3.GetAttribute("levelRange"));
			standardWeaponPriceInfo2.base_val = float.Parse(item3.GetAttribute("base"));
			standardWeaponPriceInfo2.para_val = float.Parse(item3.GetAttribute("para"));
			Standard_Weapon_Price_Voucher_Set[key3] = standardWeaponPriceInfo2;
		}
		for (int i = 1; i <= 10; i++)
		{
			int num = 0;
			foreach (int key4 in Standard_Weapon_Dps_Set.Keys)
			{
				if (key4 <= i)
				{
					num = key4;
				}
			}
			Standard_Weapon_Dps_Info[i] = Standard_Weapon_Dps_Set[num].base_val * Mathf.Pow(Standard_Weapon_Dps_Set[num].para_val, i - num);
		}
		for (int j = 2; j <= 10; j++)
		{
			int num2 = 0;
			foreach (int key5 in Standard_Weapon_Price_Set.Keys)
			{
				if (key5 <= j)
				{
					num2 = key5;
				}
			}
			Standard_Weapon_Price_Info[j] = Standard_Weapon_Price_Set[num2].base_val * Mathf.Pow(Standard_Weapon_Price_Set[num2].para_val, j - num2);
		}
		for (int k = 2; k <= 10; k++)
		{
			int num3 = 0;
			foreach (int key6 in Standard_Weapon_Price_Voucher_Set.Keys)
			{
				if (key6 <= k)
				{
					num3 = key6;
				}
			}
			Standard_Weapon_Price_Voucher_Info[k] = Standard_Weapon_Price_Voucher_Set[num3].base_val * Mathf.Pow(Standard_Weapon_Price_Voucher_Set[num3].para_val, k - num3);
		}
	}

	// 0xd00fc
	public void LoadNpcConfig()
	{
		string xml = LoadConfigFile("Config/NpcCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("NPC"))
		{
			NpcConfig npcConfig = new NpcConfig();
			npcConfig.npc_name = item.GetAttribute("name");
			npcConfig.npc_type = GetNpcTypeFromCfg(npcConfig.npc_name);
			npcConfig.speed_val = float.Parse(item.GetAttribute("walkSpeed"));
			npcConfig.hp_ratio = float.Parse(item.GetAttribute("hpRatio"));
			NpcConfig_Set[npcConfig.npc_type] = npcConfig;
		}
	}

	// 0xd04e4
	public void LoadProbsConfig()
	{
		string xml = LoadConfigFile("Config/GameProbsCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("GameStory"))
		{
			GameProbsCfg gameProbsCfg = new GameStoryProbsCfg();
			gameProbsCfg.prob_name = item.GetAttribute("name");
			((GameStoryProbsCfg)gameProbsCfg).level = int.Parse(item.GetAttribute("level"));
			((GameStoryProbsCfg)gameProbsCfg).weight = int.Parse(item.GetAttribute("weight"));
			((GameStoryProbsCfg)gameProbsCfg).image_name = item.GetAttribute("image");
			ProbsConfig_Set.Add(gameProbsCfg.prob_name, gameProbsCfg);
		}
		foreach (XmlElement item2 in documentElement.GetElementsByTagName("WeaponFragment"))
		{
			GameProbsCfg gameProbsCfg2 = new WeaponFragmentProbsCfg();
			gameProbsCfg2.prob_name = item2.GetAttribute("name");
			((WeaponFragmentProbsCfg)gameProbsCfg2).weapon_name = item2.GetAttribute("weapon");
			((WeaponFragmentProbsCfg)gameProbsCfg2).weight = int.Parse(item2.GetAttribute("weight"));
			((WeaponFragmentProbsCfg)gameProbsCfg2).image_name = item2.GetAttribute("image");
			ProbsConfig_Set.Add(gameProbsCfg2.prob_name, gameProbsCfg2);
		}
		foreach (XmlElement item3 in documentElement.GetElementsByTagName("WeaponIntensifier"))
		{
			GameProbsCfg gameProbsCfg3 = new WeaponIntensifierProbsCfg();
			gameProbsCfg3.prob_name = item3.GetAttribute("name");
			((WeaponIntensifierProbsCfg)gameProbsCfg3).weapon_name = item3.GetAttribute("weapon");
			((WeaponIntensifierProbsCfg)gameProbsCfg3).weight = int.Parse(item3.GetAttribute("weight"));
			((WeaponIntensifierProbsCfg)gameProbsCfg3).image_name = item3.GetAttribute("image");
			ProbsConfig_Set.Add(gameProbsCfg3.prob_name, gameProbsCfg3);
		}
	}

	// 0xd1188
	public void LoadMainQuestConfig()
	{
		string xml = LoadConfigFile("Config/MainQuestCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("MainQuest"))
		{
			int key = int.Parse(item.GetAttribute("level"));
			QuestInfo questInfo = new QuestInfo();
			questInfo.is_side_quest = false;
			if (item.HasAttribute("prob"))
			{
				questInfo.reward_prob = item.GetAttribute("prob");
			}
			else
			{
				questInfo.reward_prob = string.Empty;
			}
			if (item.HasAttribute("scene"))
			{
				questInfo.scene_name = item.GetAttribute("scene");
			}
			if (item.HasAttribute("mode"))
			{
				questInfo.mission_type = (CoMZ2.MissionType)int.Parse(item.GetAttribute("mode"));
			}
			if (item.HasAttribute("boss"))
			{
				questInfo.boss_type = GetEnemyTypeFromCfg(item.GetAttribute("boss"));
			}
			if (item.HasAttribute("comment"))
			{
				questInfo.mission_tag = item.GetAttribute("comment");
			}
			if (item.HasAttribute("avatar"))
			{
				questInfo.avatar = GetAvatarTypeFromCfg(item.GetAttribute("avatar"));
			}
			else
			{
				questInfo.avatar = AvatarType.None;
			}
			Main_Quest_Order.Add(key, questInfo);
		}
	}

	// 0xd1704
	public void LoadSideQuestConfig()
	{
		string xml = LoadConfigFile("Config/SideQuestCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		int num = 0;
		foreach (XmlElement item in documentElement.GetElementsByTagName("SideQuest"))
		{
			QuestInfo questInfo = new QuestInfo();
			questInfo.index = num++;
			questInfo.mission_type = (CoMZ2.MissionType)int.Parse(item.GetAttribute("mode"));
			if (item.HasAttribute("scene"))
			{
				questInfo.scene_name = item.GetAttribute("scene");
			}
			Side_Quest_Order.Add(questInfo);
		}
		foreach (XmlElement item2 in documentElement.GetElementsByTagName("CleanQuest"))
		{
			clean_mission_list.Add(item2.GetAttribute("comment"));
			foreach (XmlElement item3 in item2.GetElementsByTagName("scene"))
			{
				clean_mission_list.Add(item3.GetAttribute("name"));
			}
		}
		foreach (XmlElement item4 in documentElement.GetElementsByTagName("TimeQuest"))
		{
			time_mission_list.Add(item4.GetAttribute("comment"));
			foreach (XmlElement item5 in item4.GetElementsByTagName("scene"))
			{
				time_mission_list.Add(item5.GetAttribute("name"));
			}
		}
		foreach (XmlElement item6 in documentElement.GetElementsByTagName("NpcResQuest"))
		{
			res_mission_list.Add(item6.GetAttribute("comment"));
			foreach (XmlElement item7 in item6.GetElementsByTagName("scene"))
			{
				res_mission_list.Add(item7.GetAttribute("name"));
			}
		}
		foreach (XmlElement item8 in documentElement.GetElementsByTagName("NpcConvoyQuest"))
		{
			convoy_mission_list.Add(item8.GetAttribute("comment"));
			foreach (XmlElement item9 in item8.GetElementsByTagName("scene"))
			{
				convoy_mission_list.Add(item9.GetAttribute("name"));
			}
		}
		foreach (XmlElement item10 in documentElement.GetElementsByTagName("BossQuest"))
		{
			boss_mission_list.Add(item10.GetAttribute("comment"));
			foreach (XmlElement item11 in item10.GetElementsByTagName("scene"))
			{
				boss_mission_list.Add(item11.GetAttribute("name"));
			}
		}
		foreach (XmlElement item12 in documentElement.GetElementsByTagName("DailyQuest"))
		{
			daily_mission_list.Add(item12.GetAttribute("comment"));
			foreach (XmlElement item13 in item12.GetElementsByTagName("scene"))
			{
				daily_mission_list.Add(item13.GetAttribute("name"));
			}
		}
	}

	// 0xd38ec
	public NpcType GetNpcTypeFromCfg(string type_name)
	{
		NpcType result = NpcType.N_NONE;
		switch (type_name)
		{
		case "follower":
			result = NpcType.N_FOLLOWER;
			break;
		case "worker":
			result = NpcType.N_WORKER;
			break;
		}
		return result;
	}

	// 0xd3a34
	public EnemyType GetEnemyTypeFromCfg(string type_name)
	{
		EnemyType result = EnemyType.E_NONE;
		switch (type_name)
		{
		case "Zombie":
			result = EnemyType.E_ZOMBIE;
			break;
		case "Nurse":
			result = EnemyType.E_NURSE;
			break;
		case "Boomer":
			result = EnemyType.E_BOOMER;
			break;
		case "BoomerTimer":
			result = EnemyType.E_BOOMER_TIMER;
			break;
		case "Crow":
			result = EnemyType.E_CROW;
			break;
		case "Clown":
			result = EnemyType.E_CLOWN;
			break;
		case "FatCook":
			result = EnemyType.E_FATCOOK;
			break;
		case "Haoke_A":
			result = EnemyType.E_HAOKE_A;
			break;
		case "Haoke_B":
			result = EnemyType.E_HAOKE_B;
			break;
		}
		return result;
	}

	// 0xd3c9c
	public WeaponType GetWeaponTypeFromCfg(string type_name)
	{
		WeaponType result = WeaponType.NoGun;
		switch (type_name)
		{
		case "Rifle":
			result = WeaponType.AssaultRifle;
			break;
		case "ShotGun":
			result = WeaponType.ShotGun;
			break;
		case "Pistol":
			result = WeaponType.Pistol;
			break;
		case "RPG":
			result = WeaponType.RocketLauncher;
			break;
		case "MachineGun":
			result = WeaponType.MachineGun;
			break;
		case "Laser":
			result = WeaponType.LaserGun;
			break;
		case "PGM":
			result = WeaponType.PGM;
			break;
		case "Gatlin":
			result = WeaponType.Gatling;
			break;
		case "Saw":
			result = WeaponType.Saw;
			break;
		case "Baseball":
			result = WeaponType.Baseball;
			break;
		case "Sword":
			result = WeaponType.Sword;
			break;
		case "M32":
			result = WeaponType.M32;
			break;
		case "Flame":
			result = WeaponType.Flame;
			break;
		case "Mine":
			result = WeaponType.Mines;
			break;
		case "Medicine":
			result = WeaponType.Medicine;
			break;
		case "Shield":
			result = WeaponType.Shield;
			break;
		}
		return result;
	}

	// 0xd401c
	public UpgradeConfig GetUpgradeCfg(XmlElement element)
	{
		UpgradeConfig upgradeConfig = new UpgradeConfig();
		upgradeConfig.base_data = float.Parse(element.GetAttribute("base"));
		upgradeConfig.max_data = float.Parse(element.GetAttribute("max"));
		return upgradeConfig;
	}

	// 0xd40e0
	public AIUpgradeConfig GetAIUpgradeCfg(XmlElement element)
	{
		AIUpgradeConfig aIUpgradeConfig = new AIUpgradeConfig();
		aIUpgradeConfig.base_data = float.Parse(element.GetAttribute("base"));
		aIUpgradeConfig.up_factor_boss = float.Parse(element.GetAttribute("upFactorBoss"));
		aIUpgradeConfig.up_factor_daily = float.Parse(element.GetAttribute("upFactorDaily"));
		aIUpgradeConfig.up_factor_normal = float.Parse(element.GetAttribute("upFactorNormal"));
		return aIUpgradeConfig;
	}

	// 0xd421c
	public AvatarType GetAvatarTypeFromCfg(string type_name)
	{
		AvatarType result = AvatarType.None;
		switch (type_name)
		{
		case "Human":
			result = AvatarType.Human;
			break;
		case "Doctor":
			result = AvatarType.Doctor;
			break;
		case "Swat":
			result = AvatarType.Swat;
			break;
		case "Mike":
			result = AvatarType.Mike;
			break;
		case "Armer":
			result = AvatarType.Armer;
			break;
		case "Cowboy":
			result = AvatarType.Cowboy;
			break;
		case "All":
			result = AvatarType.All;
			break;
		}
		return result;
	}

	// 0xd4434
	public EnemyAttackPriority GetEnemyPriorityFromCfg(string type_name)
	{
		EnemyAttackPriority result = EnemyAttackPriority.Player;
		switch (type_name)
		{
		case "Player":
			result = EnemyAttackPriority.Player;
			break;
		case "Hostage":
			result = EnemyAttackPriority.Hostage;
			break;
		}
		return result;
	}

	// 0xd457c
	public Hashtable GetEnemyExCfg(XmlElement element, EnemyType enemy_type)
	{
		Hashtable hashtable = new Hashtable();
		if (enemy_type == EnemyType.E_CROW && element.HasAttribute("rushSpeed"))
		{
			hashtable.Add("rushSpeed", float.Parse(element.GetAttribute("rushSpeed")));
		}
		if ((enemy_type == EnemyType.E_ZOMBIE || enemy_type == EnemyType.E_BOOMER || enemy_type == EnemyType.E_BOOMER_TIMER) && element.HasAttribute("speedUpRatio"))
		{
			hashtable.Add("speedUpRatio", float.Parse(element.GetAttribute("speedUpRatio")));
		}
		if (enemy_type == EnemyType.E_BOOMER_TIMER && element.HasAttribute("LifeTime"))
		{
			hashtable.Add("LifeTime", float.Parse(element.GetAttribute("LifeTime")));
		}
		if (enemy_type == EnemyType.E_CLOWN)
		{
			if (element.HasAttribute("specailAttackRange"))
			{
				hashtable.Add("specailAttackRange", float.Parse(element.GetAttribute("specailAttackRange")));
			}
			if (element.HasAttribute("damageRatio"))
			{
				hashtable.Add("damageRatio", float.Parse(element.GetAttribute("damageRatio")));
			}
		}
		if (enemy_type == EnemyType.E_FATCOOK)
		{
			if (element.HasAttribute("comboAttackTime"))
			{
				hashtable.Add("comboAttackTime", float.Parse(element.GetAttribute("comboAttackTime")));
			}
			if (element.HasAttribute("comboRestTime"))
			{
				hashtable.Add("comboRestTime", float.Parse(element.GetAttribute("comboRestTime")));
			}
			if (element.HasAttribute("injuredPercent"))
			{
				hashtable.Add("injuredPercent", float.Parse(element.GetAttribute("injuredPercent")));
			}
			if (element.HasAttribute("damageRatioSkillAttack"))
			{
				hashtable.Add("damageRatioSkillAttack", float.Parse(element.GetAttribute("damageRatioSkillAttack")));
			}
			if (element.HasAttribute("damageRatioCombo"))
			{
				hashtable.Add("damageRatioCombo", float.Parse(element.GetAttribute("damageRatioCombo")));
			}
			if (element.HasAttribute("summonCDTime"))
			{
				hashtable.Add("summonCDTime", float.Parse(element.GetAttribute("summonCDTime")));
			}
		}
		if (enemy_type == EnemyType.E_HAOKE_A || enemy_type == EnemyType.E_HAOKE_B)
		{
			if (element.HasAttribute("rushSpeedRatio"))
			{
				hashtable.Add("rushSpeedRatio", float.Parse(element.GetAttribute("rushSpeedRatio")));
			}
			if (element.HasAttribute("rushRange"))
			{
				hashtable.Add("rushRange", float.Parse(element.GetAttribute("rushRange")));
			}
			if (element.HasAttribute("rushCDTime"))
			{
				hashtable.Add("rushCDTime", float.Parse(element.GetAttribute("rushCDTime")));
			}
			if (element.HasAttribute("rushDmgRatio"))
			{
				hashtable.Add("rushDmgRatio", float.Parse(element.GetAttribute("rushDmgRatio")));
			}
			if (element.HasAttribute("summonRange"))
			{
				hashtable.Add("summonRange", float.Parse(element.GetAttribute("summonRange")));
			}
			if (element.HasAttribute("summonCDTime"))
			{
				hashtable.Add("summonCDTime", float.Parse(element.GetAttribute("summonCDTime")));
			}
			if (element.HasAttribute("summonDmgRatio"))
			{
				hashtable.Add("summonDmgRatio", float.Parse(element.GetAttribute("summonDmgRatio")));
			}
			if (element.HasAttribute("tankRange"))
			{
				hashtable.Add("tankRange", float.Parse(element.GetAttribute("tankRange")));
			}
			if (element.HasAttribute("tankCDTime"))
			{
				hashtable.Add("tankCDTime", float.Parse(element.GetAttribute("tankCDTime")));
			}
			if (element.HasAttribute("tankDmgRatio"))
			{
				hashtable.Add("tankDmgRatio", float.Parse(element.GetAttribute("tankDmgRatio")));
			}
			if (element.HasAttribute("injuredPercent"))
			{
				hashtable.Add("injuredPercent", float.Parse(element.GetAttribute("injuredPercent")));
			}
		}
		return hashtable;
	}

	// 0xd5438
	public Hashtable GetWeaponExCfg(XmlElement element, WeaponType weapon_type)
	{
		Hashtable hashtable = new Hashtable();
		if (weapon_type == WeaponType.Medicine)
		{
			if (element.HasAttribute("base"))
			{
				hashtable.Add("base_heal", float.Parse(element.GetAttribute("base")));
			}
			if (element.HasAttribute("max"))
			{
				hashtable.Add("max_heal", float.Parse(element.GetAttribute("max")));
			}
			if (element.HasAttribute("healRange"))
			{
				hashtable.Add("heal_range", float.Parse(element.GetAttribute("healRange")));
			}
			if (element.HasAttribute("priceBase"))
			{
				hashtable.Add("priceBase", float.Parse(element.GetAttribute("priceBase")));
			}
			if (element.HasAttribute("priceMax"))
			{
				hashtable.Add("priceMax", float.Parse(element.GetAttribute("priceMax")));
			}
		}
		else if (weapon_type == WeaponType.Shield)
		{
			if (element.HasAttribute("priceBase"))
			{
				hashtable.Add("priceBase", float.Parse(element.GetAttribute("priceBase")));
			}
			if (element.HasAttribute("priceMax"))
			{
				hashtable.Add("priceMax", float.Parse(element.GetAttribute("priceMax")));
			}
		}
		else if (weapon_type == WeaponType.ShotGun)
		{
			if (element.HasAttribute("fireRange"))
			{
				hashtable.Add("fireRange", float.Parse(element.GetAttribute("fireRange")));
			}
		}
		else if ((weapon_type == WeaponType.PGM || weapon_type == WeaponType.RocketLauncher) && element.HasAttribute("explodeRange"))
		{
			hashtable.Add("explodeRange", float.Parse(element.GetAttribute("explodeRange")));
		}
		return hashtable;
	}

	// 0xd5a8c
	public SpawnFromType GetSpawnTypeFromCfg(string type_name)
	{
		SpawnFromType result = SpawnFromType.Grave;
		switch (type_name)
		{
		case "grave":
			result = SpawnFromType.Grave;
			break;
		case "nest":
			result = SpawnFromType.Nest;
			break;
		}
		return result;
	}

	// 0xd5bd4
	public void LoadEnemyWaveConfig()
	{
		LoadEnemyWaveBossConfig();
		LoadEnemyWaveNpcConfig();
		LoadEnemyWaveNormalConfig();
		LoadEnemyWaveDailyConfig();
	}

	// 0xd5c20
	public void LoadEnemyWaveBossConfig()
	{
		string xml = LoadConfigFile("Config/EnemyWaveBossCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("WaveBoss"))
		{
			int key = int.Parse(item.GetAttribute("level"));
			EnemyWaveInfo enemyWaveInfo = new EnemyWaveInfo();
			enemyWaveInfo.spawn_info_list = new List<EnemySpawnInfo>();
			foreach (XmlElement item2 in item.GetElementsByTagName("enemy"))
			{
				EnemySpawnInfo enemySpawnInfo = new EnemySpawnInfo();
				enemySpawnInfo.EType = GetEnemyTypeFromCfg(item2.GetAttribute("type"));
				enemySpawnInfo.Count = int.Parse(item2.GetAttribute("count"));
				enemySpawnInfo.From = GetSpawnTypeFromCfg(item2.GetAttribute("spawn"));
				enemyWaveInfo.spawn_info_list.Add(enemySpawnInfo);
			}
			if (EnemyWaveInfo_Boss_Set.ContainsKey(key))
			{
				EnemyWaveInfoList enemyWaveInfoList = EnemyWaveInfo_Boss_Set[key];
				enemyWaveInfoList.wave_info_list.Add(enemyWaveInfo);
			}
			else
			{
				EnemyWaveInfoList enemyWaveInfoList2 = new EnemyWaveInfoList();
				enemyWaveInfoList2.wave_info_list = new List<EnemyWaveInfo>();
				enemyWaveInfoList2.wave_info_list.Add(enemyWaveInfo);
				EnemyWaveInfo_Boss_Set.Add(key, enemyWaveInfoList2);
			}
		}
	}

	// 0xd6394
	public void LoadEnemyWaveNpcConfig()
	{
		string xml = LoadConfigFile("Config/EnemyWaveNpcCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("WaveNpc"))
		{
			int key = int.Parse(item.GetAttribute("level"));
			EnemyWaveInfo enemyWaveInfo = new EnemyWaveInfo();
			enemyWaveInfo.spawn_info_list = new List<EnemySpawnInfo>();
			foreach (XmlElement item2 in item.GetElementsByTagName("enemy"))
			{
				EnemySpawnInfo enemySpawnInfo = new EnemySpawnInfo();
				enemySpawnInfo.EType = GetEnemyTypeFromCfg(item2.GetAttribute("type"));
				enemySpawnInfo.Count = int.Parse(item2.GetAttribute("count"));
				enemySpawnInfo.From = GetSpawnTypeFromCfg(item2.GetAttribute("spawn"));
				enemyWaveInfo.spawn_info_list.Add(enemySpawnInfo);
			}
			if (EnemyWaveInfo_Npc_Set.ContainsKey(key))
			{
				EnemyWaveInfoList enemyWaveInfoList = EnemyWaveInfo_Npc_Set[key];
				enemyWaveInfoList.wave_info_list.Add(enemyWaveInfo);
			}
			else
			{
				EnemyWaveInfoList enemyWaveInfoList2 = new EnemyWaveInfoList();
				enemyWaveInfoList2.wave_info_list = new List<EnemyWaveInfo>();
				enemyWaveInfoList2.wave_info_list.Add(enemyWaveInfo);
				EnemyWaveInfo_Npc_Set.Add(key, enemyWaveInfoList2);
			}
		}
	}

	// 0xd6b08
	public void LoadEnemyWaveNormalConfig()
	{
		string xml = LoadConfigFile("Config/EnemyWaveNormalCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("WaveNormal"))
		{
			int key = int.Parse(item.GetAttribute("level"));
			EnemyWaveInfo enemyWaveInfo = new EnemyWaveInfo();
			enemyWaveInfo.spawn_info_list = new List<EnemySpawnInfo>();
			foreach (XmlElement item2 in item.GetElementsByTagName("enemy"))
			{
				EnemySpawnInfo enemySpawnInfo = new EnemySpawnInfo();
				enemySpawnInfo.EType = GetEnemyTypeFromCfg(item2.GetAttribute("type"));
				enemySpawnInfo.Count = int.Parse(item2.GetAttribute("count"));
				enemySpawnInfo.From = GetSpawnTypeFromCfg(item2.GetAttribute("spawn"));
				enemyWaveInfo.spawn_info_list.Add(enemySpawnInfo);
			}
			if (EnemyWaveInfo_Normal_Set.ContainsKey(key))
			{
				EnemyWaveInfoList enemyWaveInfoList = EnemyWaveInfo_Normal_Set[key];
				enemyWaveInfoList.wave_info_list.Add(enemyWaveInfo);
			}
			else
			{
				EnemyWaveInfoList enemyWaveInfoList2 = new EnemyWaveInfoList();
				enemyWaveInfoList2.wave_info_list = new List<EnemyWaveInfo>();
				enemyWaveInfoList2.wave_info_list.Add(enemyWaveInfo);
				EnemyWaveInfo_Normal_Set.Add(key, enemyWaveInfoList2);
			}
		}
	}

	// 0xd727c
	public void LoadEnemyWaveDailyConfig()
	{
		string xml = LoadConfigFile("Config/EnemyWaveDailyCfg");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement item in documentElement.GetElementsByTagName("DailyWave"))
		{
			int key = int.Parse(item.GetAttribute("level"));
			EnemyWaveInfo enemyWaveInfo = new EnemyWaveInfo();
			enemyWaveInfo.spawn_info_list = new List<EnemySpawnInfo>();
			foreach (XmlElement item2 in item.GetElementsByTagName("enemy"))
			{
				EnemySpawnInfo enemySpawnInfo = new EnemySpawnInfo();
				enemySpawnInfo.EType = GetEnemyTypeFromCfg(item2.GetAttribute("type"));
				enemySpawnInfo.Count = int.Parse(item2.GetAttribute("count"));
				enemySpawnInfo.From = GetSpawnTypeFromCfg(item2.GetAttribute("spawn"));
				enemyWaveInfo.spawn_info_list.Add(enemySpawnInfo);
			}
			if (EnemyWaveInfo_Daily_Set.ContainsKey(key))
			{
				EnemyWaveInfoList enemyWaveInfoList = EnemyWaveInfo_Daily_Set[key];
				enemyWaveInfoList.wave_info_list.Add(enemyWaveInfo);
			}
			else
			{
				EnemyWaveInfoList enemyWaveInfoList2 = new EnemyWaveInfoList();
				enemyWaveInfoList2.wave_info_list = new List<EnemyWaveInfo>();
				enemyWaveInfoList2.wave_info_list.Add(enemyWaveInfo);
				EnemyWaveInfo_Daily_Set.Add(key, enemyWaveInfoList2);
			}
		}
	}

	// 0xd79f0
	public float GetAvatarUpBattleTime(int avatar_lv)
	{
		int num = 0;
		foreach (int key in Avatar_Up_Info_Set.Keys)
		{
			if (key <= avatar_lv)
			{
				num = key;
			}
		}
		return Avatar_Up_Info_Set[num].ParaA + Avatar_Up_Info_Set[num].ParaB * (float)(avatar_lv - num);
	}

	// 0xd7bac
	public float GetStandaryEnemyCount(int lv)
	{
		int num = 0;
		foreach (int key in Standary_Enemy_Count_Set.Keys)
		{
			if (key <= lv)
			{
				num = key;
			}
		}
		return Standary_Enemy_Count_Set[num].base_val + Standary_Enemy_Count_Set[num].para * (float)(lv - num);
	}

	// 0xd7d68
	public string LoadConfigFile(string file)
	{
		string content = string.Empty;
		if (CoMZ2.GameDefine.IS_EDITOR_MODE)
		{
			Utils.FileReadString(Utils.DataPath() + file + ".xml", ref content);
		}
		else
		{
			content = Utils.LoadResourcesFileForText(file);
		}
		return content;
	}

	// 0xd7e0c
	public List<WeaponFragmentProbsCfg> GetWeaponFragmentProb(string weapon_name)
	{
		List<WeaponFragmentProbsCfg> list = new List<WeaponFragmentProbsCfg>();
		foreach (string key in ProbsConfig_Set.Keys)
		{
			GameProbsCfg gameProbsCfg = ProbsConfig_Set[key];
			if (gameProbsCfg.prob_type == GameProbsCfg.ProbType.WeaponFragment)
			{
				WeaponFragmentProbsCfg weaponFragmentProbsCfg = gameProbsCfg as WeaponFragmentProbsCfg;
				if (weaponFragmentProbsCfg.weapon_name == weapon_name)
				{
					list.Add(weaponFragmentProbsCfg);
				}
			}
		}
		return list;
	}
}
