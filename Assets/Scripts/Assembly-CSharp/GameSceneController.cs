using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneController : MonoBehaviour
{
	private static GameSceneController instance;

	// 0xde6a4
	public PlayingState GamePlayingState = PlayingState.Gaming;

	public MissionController mission_controller;

	public ShooterGameCamera main_camera;

	public PlatformInputController input_controller;

	public PlayerController player_controller;

	public SightBeadScript SightBead;

	public Dictionary<int, PlayerController> Player_Set = new Dictionary<int, PlayerController>();

	public Dictionary<int, EnemyController> Enemy_Set = new Dictionary<int, EnemyController>();

	public Dictionary<int, NPCController> NPC_Set = new Dictionary<int, NPCController>();

	public Dictionary<EnemyType, int> enemy_death_info_set = new Dictionary<EnemyType, int>();

	public EnemyMap enemy_ref_map;

	public List<GameObject> wood_box_list;

	public GameObject[] way_points;

	public List<MineProjectile> mine_area = new List<MineProjectile>();

	private bool is_inited;

	protected int enenmy_index;

	protected int npc_index;

	public ScreenBloodController screen_blood;

	public ScreenBloodController boss_screen_blood1;

	public ScreenBloodController boss_screen_blood2;

	public GameMainPanelController game_main_panel;

	public UIPanelController game_reward_panel;

	public UIPanelController game_failed_panel;

	public UIPanelController game_pause_panel;

	public UIPanelController cg_panel;

	public UIPanelController unlock_panel;

	private List<UIPanelController> panel_set = new List<UIPanelController>();

	private bool mission_controller_finished;

	private bool mission_check_finished;

	private float last_check_mission_finished;

	private float check_mission_rate = 1f;

	private UIPanelController cur_game_info_panel;

	public GameObject boom_l_pool;

	public GameObject boom_m_pool;

	public GameObject hp_add_pool;

	public GameObject blood_pool;

	public GameObject fire_line_pool;

	public GameObject level_up_pool;

	public GameObject combo_get_pool;

	public GameObject ground_stone_pool;

	public GameObject assault_cartridge_pool;

	public GameObject shotgun_cartridge_pool;

	public GameObject add_item_pool;

	public GameObject bullet_add_item_pool;

	public GameObject money_add_item_pool;

	public GameObject stone_boom_pool;

	public GameObject stone_boom_g_pool;

	public GameObject hp_add_ring_pool;

	public TUICamera tui_camera;

	public TUIControlImpl Auto_Lock_Rect;

	public TUIControlImpl PGM_Lock_Rect;

	public List<GameObject> Eff_Accessory = new List<GameObject>();

	public MissionType misson_type = MissionType.Cleaner;

	public NearestTargetInfo auto_lock_target;

	private float cur_auto_lock_time;

	private float auto_lock_time_interval = 0.5f;

	public GameObject pgm_sight;

	public GameObject pgm_sight_pool;

	public float enemy_standard_hp;

	public float enemy_standard_dps;

	public int enemy_standard_level;

	public float weapon_standard_dps;

	public float enemy_standard_reward;

	public float enemy_standard_reward_total;

	public bool enable_boss_spawn;

	protected bool unlock_new_weapon;

	protected string unlock_new_weapon_name = string.Empty;

	protected bool is_skip_cg;

	protected RoamOrder roam_order;

	// 0xde874
	public static GameSceneController Instance
	{
		get
		{
			return instance;
		}
	}

	// 0xde8ac
	public bool Inited
	{
		get
		{
			return is_inited;
		}
	}

	// 0xde8e0
	public int EnemyIndex
	{
		get
		{
			return enenmy_index++;
		}
	}

	// 0xde920
	public int NPCIndex
	{
		get
		{
			return npc_index++;
		}
	}

	// 0xde960
	public int MissionLevel
	{
		get
		{
			if (!GameData.Instance.cur_quest_info.is_side_quest)
			{
				return GameData.Instance.main_mission_level;
			}
			return enemy_standard_level;
		}
	}

	// 0xde9d4
	public bool IsSkipCg
	{
		get
		{
			return is_skip_cg;
		}
	}

	// 0xdea08
	private void Awake()
	{
		instance = this;
#if !UNITY_IOS || UNITY_EDITOR
		ExtractedNavMeshLoader.EnsureNavMeshLoaded();
#endif
		GameConfig.CheckGameConfig();
		GameData.CheckGameData();
		enemy_ref_map = base.gameObject.AddComponent<EnemyMap>();
		GameData.Instance.scene_state = GameData.GameSceneState.Gaming;
		if (GameConfig.Instance.editor_mode.is_enable)
		{
			GameData.Instance.cur_quest_info.mission_type = (MissionType)GameConfig.Instance.editor_mode.editor_mission_type;
			GameData.Instance.cur_quest_info.camera_roam_enable = GameConfig.Instance.editor_mode.editor_camera_roam;
		}
	}

	// 0xdeb28, 0x17133c
	[DebuggerHidden]
	private IEnumerator Start()
	{
		while (main_camera == null)
		{
			yield return 1;
		}
		while (input_controller == null)
		{
			yield return 1;
		}
		AvatarFactory.CreateAvatar(GameData.Instance.cur_avatar);
		yield return 1;
		while (player_controller == null)
		{
			yield return 1;
		}
		while (!GameConfig.Instance.Load_finished)
		{
			yield return 1;
		}
		input_controller.Motor = player_controller.GetComponent<CharacterMotor>();
		main_camera.player = player_controller.transform;
		way_points = GameObject.FindGameObjectsWithTag("WayPoint");
		GameObject[] tem_array = GameObject.FindGameObjectsWithTag("Wood_Box");
		wood_box_list = new List<GameObject>(tem_array);
		yield return 1;
		boom_l_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		boom_l_pool.transform.position = Vector3.zero;
		boom_l_pool.transform.rotation = Quaternion.identity;
		boom_l_pool.GetComponent<ObjectPool>().Init("BoomLPool", Eff_Accessory[0], 1, 3f);
		boom_m_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		boom_m_pool.transform.position = Vector3.zero;
		boom_m_pool.transform.rotation = Quaternion.identity;
		boom_m_pool.GetComponent<ObjectPool>().Init("BoomMPool", Eff_Accessory[1], 3, 3f);
		blood_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		blood_pool.transform.position = Vector3.zero;
		blood_pool.transform.rotation = Quaternion.identity;
		blood_pool.GetComponent<ObjectPool>().Init("HitBloodPool", Eff_Accessory[2], 5, 0.6f);
		fire_line_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		fire_line_pool.transform.position = Vector3.zero;
		fire_line_pool.transform.rotation = Quaternion.identity;
		fire_line_pool.GetComponent<ObjectPool>().Init("FireLinePool", Eff_Accessory[3], 5, 1f);
		level_up_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		level_up_pool.transform.position = Vector3.zero;
		level_up_pool.transform.rotation = Quaternion.identity;
		level_up_pool.GetComponent<ObjectPool>().Init("LevelUpPool", Eff_Accessory[4], 1, 3f);
		pgm_sight_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		pgm_sight_pool.transform.position = Vector3.zero;
		pgm_sight_pool.transform.rotation = Quaternion.identity;
		pgm_sight_pool.GetComponent<ObjectPool>().Init("PgmSightPool", pgm_sight, 3, -1f);
		combo_get_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		combo_get_pool.transform.position = Vector3.zero;
		combo_get_pool.transform.rotation = Quaternion.identity;
		combo_get_pool.GetComponent<ObjectPool>().Init("ComboGetPool", Eff_Accessory[6], 1, 1.1f);
		ground_stone_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		ground_stone_pool.transform.position = Vector3.zero;
		ground_stone_pool.transform.rotation = Quaternion.identity;
		ground_stone_pool.GetComponent<ObjectPool>().Init("GroundStonePool", Eff_Accessory[7], 3, 1f);
		assault_cartridge_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		assault_cartridge_pool.transform.position = Vector3.zero;
		assault_cartridge_pool.transform.rotation = Quaternion.identity;
		assault_cartridge_pool.GetComponent<ObjectPool>().Init("AssaultCartridgePool", Eff_Accessory[8], 3, 1f);
		shotgun_cartridge_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		shotgun_cartridge_pool.transform.position = Vector3.zero;
		shotgun_cartridge_pool.transform.rotation = Quaternion.identity;
		shotgun_cartridge_pool.GetComponent<ObjectPool>().Init("ShotgunCartridgePool", Eff_Accessory[9], 2, 1f);
		add_item_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		add_item_pool.transform.position = Vector3.zero;
		add_item_pool.transform.rotation = Quaternion.identity;
		add_item_pool.GetComponent<ObjectPool>().Init("AddItemPool", Eff_Accessory[10], 1, 3f);
		stone_boom_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		stone_boom_pool.transform.position = Vector3.zero;
		stone_boom_pool.transform.rotation = Quaternion.identity;
		stone_boom_pool.GetComponent<ObjectPool>().Init("StoneBoomPool", Eff_Accessory[13], 1, 3f);
		stone_boom_g_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		stone_boom_g_pool.transform.position = Vector3.zero;
		stone_boom_g_pool.transform.rotation = Quaternion.identity;
		stone_boom_g_pool.GetComponent<ObjectPool>().Init("StoneBoomGPool", Eff_Accessory[14], 1, 3f);
		hp_add_ring_pool = Object.Instantiate(Resources.Load("Prefabs/ObjectPool")) as GameObject;
		hp_add_ring_pool.transform.position = Vector3.zero;
		hp_add_ring_pool.transform.rotation = Quaternion.identity;
		hp_add_ring_pool.GetComponent<ObjectPool>().Init("HpAddRingPool", Eff_Accessory[15], 1, 3f);
		panel_set.Add(game_main_panel);
		panel_set.Add(game_reward_panel);
		panel_set.Add(game_failed_panel);
		panel_set.Add(game_pause_panel);
		panel_set.Add(cg_panel);
		panel_set.Add(unlock_panel);
		HidePanels();
		game_main_panel.Show();
		yield return 1;
		UpdateSecondaryWeaponFrame(player_controller.CurSecondaryWeapon.weapon_data.weapon_name + "_button");
		string frame_name = GameData.Instance.AvatarData_Set[GameData.Instance.cur_avatar].avatar_name + "_icon";
		game_main_panel.SetIcon(frame_name);
		InitMissionController();
		yield return 2;
		is_inited = true;
		Screen.lockCursor = true;
		LoadingUIController.FinishedLoading();
		player_controller.UpdateWeaponUIShow();
		TAudioController audio_controller = main_camera.gameObject.AddComponent<TAudioController>();
		string music_name = string.Empty;
		if (SceneManager.GetActiveScene().name == "Depot")
		{
			music_name = "MusicMap01";
		}
		else if (SceneManager.GetActiveScene().name == "Church")
		{
			music_name = "MusicMap02";
		}
		else
		{
			music_name = "MusicMap03";
		}
		audio_controller.PlayAudio(music_name);
	}

	// 0xdeb70
	private void Update()
	{
		if (Time.deltaTime != 0f && Time.timeScale != 0f && Time.time - last_check_mission_finished >= check_mission_rate)
		{
			last_check_mission_finished = Time.time;
			CheckMissionFinished();
		}
	}

	// 0xdec3c
	private void OnDestroy()
	{
		instance = null;
	}

	// 0xdec80
	public void SetHpBar(float percent)
	{
		game_main_panel.SetHpBar(percent);
	}

	// 0xdecd8
	public void SetExpBar(float percent)
	{
		game_main_panel.SetExpBar(percent);
	}

	// 0xded30
	public void SetComboBar(float percent)
	{
		game_main_panel.SetComboBar(percent);
	}

	// 0xded88
	public void SetLevelLabel(int level)
	{
		game_main_panel.SetLevelLabel(level);
	}

	// 0xdedd0
	public void SetComboLabel(string combo)
	{
		game_main_panel.SetComboLabel(combo);
	}

	// 0xdee18
	public void UpdateBulletLabel(string content)
	{
		game_main_panel.UpdateBulletLabel(content);
	}

	// 0xdee60
	public void UpdateWeaponFrame(string frame)
	{
		game_main_panel.UpdateWeaponFrame(frame);
	}

	// 0xdeea8
	public void HidePanels()
	{
		foreach (UIPanelController item in panel_set)
		{
			item.Hide();
		}
	}

	// 0xdefec
	public void InitMissionController()
	{
		game_main_panel.HidePanels();
		switch (GameData.Instance.cur_quest_info.mission_type)
		{
		case MissionType.Cleaner:
			mission_controller = base.gameObject.AddComponent<CleanerMissionController>();
			cur_game_info_panel = game_main_panel.clean_panel;
			break;
		case MissionType.Time_ALive:
			mission_controller = base.gameObject.AddComponent<TimeAliveMissionController>();
			cur_game_info_panel = game_main_panel.time_alive_panel;
			break;
		case MissionType.Npc_Resources:
			mission_controller = base.gameObject.AddComponent<NPCResourcesMissionController>();
			cur_game_info_panel = game_main_panel.npc_res_panel;
			GameData.Instance.cur_quest_info.camera_roam_enable = true;
			break;
		case MissionType.Npc_Convoy:
			mission_controller = base.gameObject.AddComponent<NPCConvoyMissionController>();
			cur_game_info_panel = game_main_panel.npc_convoy_panel;
			break;
		case MissionType.Boss:
			mission_controller = base.gameObject.AddComponent<BossMissionController>();
			cur_game_info_panel = game_main_panel.boss_panel;
			GameData.Instance.cur_quest_info.camera_roam_enable = true;
			break;
		case MissionType.Daily:
			mission_controller = base.gameObject.AddComponent<DailyMissionController>();
			cur_game_info_panel = game_main_panel.clean_panel;
			break;
		}
		if (cur_game_info_panel != null)
		{
			cur_game_info_panel.Show();
		}
		ResetMissionDifficulty();
		if (GameData.Instance.cur_quest_info.camera_roam_enable)
		{
			GamePlayingState = PlayingState.CG;
			StartCameraRoam();
		}
		else
		{
			GamePlayingState = PlayingState.Gaming;
		}
	}

	// 0xdf268
	public void CheckMineArea()
	{
	}

	// 0xdf294
	public static bool CheckBlockBetween(Vector3 pos1, Vector3 pos2)
	{
		return Physics.Linecast(pos1, pos2, (1 << PhysicsLayer.WALL) | (1 << PhysicsLayer.FLOOR) | (1 << PhysicsLayer.DYNAMIC_SCENE) | (1 << PhysicsLayer.ANIMATION_SCENE) | (1 << PhysicsLayer.WALL_METAL) | (1 << PhysicsLayer.WALL_WOOD));
	}

	// 0xdf3e0
	public void MissionTimeOver()
	{
		UnityEngine.Debug.Log("Mission Time Over.");
	}

	// 0xdf420
	public void MissionFinished()
	{
		UnityEngine.Debug.Log("Mission Finished:" + GamePlayingState);
		HidePanels();
		if (GamePlayingState == PlayingState.Lose)
		{
			game_failed_panel.Show();
		}
		else if (GamePlayingState == PlayingState.Win)
		{
			game_reward_panel.Show();
		}
		GameData.Instance.SaveData();
		Screen.lockCursor = false;
		if (unlock_new_weapon)
		{
			Invoke("ShowUnlockWeaponPanel", 3f);
		}
		else
		{
			Invoke("GoShopScene", 3f);
		}
	}

	// 0xdf580
	public void MissionControllerFinished()
	{
		UnityEngine.Debug.Log("Mission Controller Finished.");
		mission_controller_finished = true;
	}

	// 0xdf5cc
	public void MissionFailed()
	{
		mission_check_finished = true;
		Invoke("SetLoseState", 1f);
		Invoke("MissionFinished", 3f);
	}

	// 0xdf668
	public void MissionWin()
	{
		mission_check_finished = true;
		MissionReward();
		Invoke("SetWinState", 1f);
		Invoke("MissionFinished", 3f);
	}

	// 0xdf70c
	public void SetWinState()
	{
		GamePlayingState = PlayingState.Win;
		CleanSceneEnemy();
	}

	// 0xdf748
	public void SetLoseState()
	{
		GamePlayingState = PlayingState.Lose;
	}

	// 0xdf780
	public void MissionReward()
	{
		List<GameReward> list = new List<GameReward>();
		int num = (int)GameData.Instance.GetMissionRewardCash(GetComponent<MissionController>().mission_type, GameData.Instance.cur_quest_info.is_side_quest);
		if (num > 0)
		{
			GameData.Instance.total_cash += num;
			list.Add(new GameReward(GameReward.GameRewardType.CASH, "jinbi", num));
			UnityEngine.Debug.Log("Mission reward cash:" + num);
		}
		int num2 = (int)GameData.Instance.GetMissionRewardCrystal(GetComponent<MissionController>().mission_type, GameData.Instance.cur_quest_info.is_side_quest);
		if (num2 > 0)
		{
			GameData.Instance.total_crystal += num2;
			list.Add(new GameReward(GameReward.GameRewardType.CRYSTAL, "shuijing", num2));
			UnityEngine.Debug.Log("Mission reward crystal:" + num2);
		}
		int num3 = (int)GameData.Instance.GetMissionRewardVoucher(GetComponent<MissionController>().mission_type, GameData.Instance.cur_quest_info.is_side_quest);
		if (num3 > 0)
		{
			GameData.Instance.total_voucher += num3;
			list.Add(new GameReward(GameReward.GameRewardType.VOUCHER, "daibi", num3));
			UnityEngine.Debug.Log("Mission reward voucher:" + num3);
		}
		if (GameData.Instance.cur_quest_info.is_side_quest && GetComponent<MissionController>().mission_type == MissionType.Daily)
		{
		}
		else if (GameData.Instance.cur_quest_info.is_side_quest)
		{
			GameData.Instance.day_level++;
			if (GameData.Instance.side_quest_list.Contains(GameData.Instance.cur_quest_info.index))
			{
				UnityEngine.Debug.Log("remove quest index:" + GameData.Instance.cur_quest_info.index);
				GameData.Instance.side_quest_list.Remove(GameData.Instance.cur_quest_info.index);
			}
		}
		else
		{
			string empty = string.Empty;
			if (GameConfig.Instance.Main_Quest_Order.ContainsKey(GameData.Instance.main_mission_level) && GameConfig.Instance.Main_Quest_Order[GameData.Instance.main_mission_level].reward_prob != string.Empty)
			{
				string[] array = GameConfig.Instance.Main_Quest_Order[GameData.Instance.main_mission_level].reward_prob.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i];
					if (!GameData.Instance.WeaponFragmentProbs_Set.ContainsKey(text))
					{
						GameProb gameProb = new GameProb();
						gameProb.prob_cfg = GameConfig.Instance.ProbsConfig_Set[text];
						gameProb.count = 1;
						GameData.Instance.WeaponFragmentProbs_Set.Add(text, gameProb);
					}
					else
					{
						GameData.Instance.WeaponFragmentProbs_Set[text].count++;
					}
					empty = empty + " " + text;
					UnityEngine.Debug.Log("reward weapon fragment:" + text);
					WeaponFragmentProbsCfg weaponFragmentProbsCfg = GameData.Instance.WeaponFragmentProbs_Set[text].prob_cfg as WeaponFragmentProbsCfg;
					list.Add(new GameReward(GameReward.GameRewardType.WEAPONFRAGMENT, weaponFragmentProbsCfg.image_name, 1));
					if (GameData.Instance.CheckFragmentProbCombine(weaponFragmentProbsCfg.weapon_name))
					{
						UnityEngine.Debug.Log("weapon:" + weaponFragmentProbsCfg.weapon_name + " is unlocked, it enable combie.");
						GameData.Instance.WeaponData_Set[weaponFragmentProbsCfg.weapon_name].exist_state = WeaponExistState.Unlocked;
						unlock_new_weapon_name = weaponFragmentProbsCfg.weapon_name;
						unlock_new_weapon = true;
					}
				}
			}
			if (GameConfig.Instance.Main_Quest_Order.ContainsKey(GameData.Instance.main_mission_level) && GameConfig.Instance.Main_Quest_Order[GameData.Instance.main_mission_level].avatar != AvatarType.None)
			{
				AvatarType avatar = GameConfig.Instance.Main_Quest_Order[GameData.Instance.main_mission_level].avatar;
				GameData.Instance.AvatarData_Set[avatar].exist_state = AvatarExistState.Unlocked;
				UnityEngine.Debug.Log(avatar + " unlocked.");
				string.Concat(empty, " ", avatar.ToString());
				list.Add(new GameReward(GameReward.GameRewardType.AVATAR, avatar.ToString() + "_icon", 1));
			}
			GameData.Instance.main_mission_level++;
		}
		((GameRewardPanelController)game_reward_panel).ResetGameReward(list);
	}

	// 0xe03e0
	public void CheckMissionFinished()
	{
		if (!mission_controller_finished || mission_check_finished || GamePlayingState != PlayingState.Gaming)
		{
			return;
		}
		if (mission_controller.mission_type == MissionType.Cleaner || mission_controller.mission_type == MissionType.Boss || mission_controller.mission_type == MissionType.Daily)
		{
			if (Enemy_Set.Count == 0)
			{
				MissionWin();
			}
		}
		else if (mission_controller.mission_type == MissionType.Time_ALive)
		{
			MissionWin();
		}
		else if (mission_controller.mission_type == MissionType.Npc_Resources)
		{
			NPCResourcesMissionController nPCResourcesMissionController = mission_controller as NPCResourcesMissionController;
			if (nPCResourcesMissionController.cur_res_count < nPCResourcesMissionController.target_res_count)
			{
				MissionFailed();
			}
			else
			{
				MissionWin();
			}
		}
		else if (mission_controller.mission_type == MissionType.Npc_Convoy)
		{
			NPCConvoyMissionController nPCConvoyMissionController = mission_controller as NPCConvoyMissionController;
			if (!nPCConvoyMissionController.npc_follower.arrived_home)
			{
				MissionFailed();
			}
			else
			{
				MissionWin();
			}
		}
	}

	// 0xe05ac
	public void UpdateEnemyDeathInfo(EnemyType type, int count)
	{
		if (!enemy_death_info_set.ContainsKey(type))
		{
			enemy_death_info_set[type] = count;
		}
		else
		{
			enemy_death_info_set[type] += count;
		}
	}

	// 0xe065c
	public void LootCash(int cash)
	{
		GameData.Instance.total_cash += cash;
		GameData.Instance.total_cash = new GameDataInt(Mathf.Clamp(GameData.Instance.total_cash.GetIntVal(), 0, 99999999));
	}

	// 0xe0740
	public Vector3 GetSightScreenPos()
	{
		return tui_camera.GetComponent<Camera>().WorldToScreenPoint(SightBead.transform.position);
	}

	// 0xe07f8
	public void SetSightBeadMaxStretch(float stretch)
	{
		SightBead.stretch_range = stretch;
	}

	// 0xe0840
	public void DoAutoLock(float deltaTime, WeaponController weapon)
	{
		cur_auto_lock_time += deltaTime;
		if (weapon.weapon_type == WeaponType.PGM)
		{
			if (SightBead.gameObject.activeInHierarchy)
			{
				SightBead.gameObject.SetActive(false);
			}
		}
		else if (!SightBead.gameObject.activeInHierarchy)
		{
			SightBead.gameObject.SetActive(true);
		}
		if (!weapon.weapon_data.config.is_auto_lock)
		{
			SightBead.transform.localPosition = Vector3.zero;
			SightBead.SetUnLockColor();
			return;
		}
		if (auto_lock_target != null)
		{
			if (auto_lock_target.target_obj == null)
			{
				auto_lock_target = null;
			}
			else if (auto_lock_target.type == NearestTargetInfo.NearestTargetType.Enemy && ((EnemyController)auto_lock_target.target_obj).Enemy_State.GetStateType() == EnemyStateType.Dead)
			{
				auto_lock_target = null;
			}
		}
		if (auto_lock_target != null && auto_lock_target.transform != null)
		{
			Vector2 vector = main_camera.GetComponent<Camera>().WorldToScreenPoint(auto_lock_target.LockPosition);
			auto_lock_target.screenPos = tui_camera.GetComponent<Camera>().ScreenToWorldPoint(vector);
		}
		if (cur_auto_lock_time >= auto_lock_time_interval)
		{
			cur_auto_lock_time = 0f;
			if (auto_lock_target != null && auto_lock_target.transform != null)
			{
				Vector3 vector2 = main_camera.GetComponent<Camera>().WorldToScreenPoint(auto_lock_target.LockPosition);
				Vector3 vector3 = tui_camera.GetComponent<Camera>().ScreenToWorldPoint(vector2);
				if (vector2.z < 0f || !Auto_Lock_Rect.PtInControl(vector3) || CheckBlockBetween(auto_lock_target.LockPosition, main_camera.transform.position))
				{
					auto_lock_target = null;
				}
			}
			if (auto_lock_target == null)
			{
				float num = 99999f;
				foreach (EnemyController value in Enemy_Set.Values)
				{
					if (value.Enemy_State.GetStateType() != EnemyStateType.Dead)
					{
						Vector3 vector4 = main_camera.GetComponent<Camera>().WorldToScreenPoint(value.centroid);
						if (vector4.z >= 0f)
						{
							Vector3 vector5 = tui_camera.GetComponent<Camera>().ScreenToWorldPoint(vector4);
							if (Auto_Lock_Rect.PtInControl(vector5))
							{
								float magnitude = (value.centroid - main_camera.transform.position).magnitude;
								if (magnitude < num && !CheckBlockBetween(value.centroid, main_camera.transform.position))
								{
									num = magnitude;
									auto_lock_target = new NearestTargetInfo();
									auto_lock_target.type = NearestTargetInfo.NearestTargetType.Enemy;
									auto_lock_target.transform = value.transform;
									auto_lock_target.screenPos = vector5;
									auto_lock_target.target_obj = value;
								}
							}
						}
					}
				}
				foreach (GameObject item in wood_box_list)
				{
					WoodBoxController component = item.GetComponent<WoodBoxController>();
					if (!(component == null) && !component.Broken)
					{
						Vector3 vector6 = main_camera.GetComponent<Camera>().WorldToScreenPoint(component.centroid);
						if (vector6.z >= 0f)
						{
							Vector3 vector7 = tui_camera.GetComponent<Camera>().ScreenToWorldPoint(vector6);
							if (Auto_Lock_Rect.PtInControl(vector7))
							{
								float magnitude2 = (component.centroid - main_camera.transform.position).magnitude;
								if (magnitude2 < num && !CheckBlockBetween(component.centroid, main_camera.transform.position))
								{
									num = magnitude2;
									auto_lock_target = new NearestTargetInfo();
									auto_lock_target.type = NearestTargetInfo.NearestTargetType.Box;
									auto_lock_target.transform = component.transform;
									auto_lock_target.screenPos = vector7;
									auto_lock_target.target_obj = component;
								}
							}
						}
					}
				}
			}
		}
		if (auto_lock_target == null)
		{
			SightBead.transform.localPosition = Vector3.zero;
			SightBead.SetUnLockColor();
		}
		else
		{
			SightBead.transform.localPosition = new Vector3(auto_lock_target.screenPos.x, auto_lock_target.screenPos.y, 0f);
			SightBead.SetLockColor();
		}
	}

	// 0xe1904
	public void ResetAutoLock()
	{
		cur_auto_lock_time = 0f;
		auto_lock_target = null;
	}

	// 0xe1954
	public void OnGamePause()
	{
		HidePanels();
		game_pause_panel.Show();
		((GamePausePanelController)game_pause_panel).ResetButtonState();
		TAudioManager.instance.musicVolume = 0f;
		Time.timeScale = 0f;
	}

	// 0xe1a48
	public void OnGameResume()
	{
		HidePanels();
		game_main_panel.Show();
		Screen.lockCursor = true;
		TAudioManager.instance.musicVolume = 1f;
		Time.timeScale = 1f;
	}

	// 0xe1aec
	public void OnGameQuit()
	{
		Time.timeScale = 1f;
		TAudioManager.instance.musicVolume = 1f;
		GameData.Instance.loading_to_scene = "UIMain";
		SceneManager.LoadScene("Loading");
	}

	// 0xe1ba4
	public bool EnableControll()
	{
		if (Instance.player_controller == null)
		{
			return false;
		}
		return player_controller.EnableControll();
	}

	// 0xe1c14
	public void OnAddBulletButton()
	{
		if (player_controller.CurPrimaryWeapon.weapon_data.BuyBulletBattle())
		{
			player_controller.UpdateWeaponUIShow();
		}
	}

	// 0xe1c80
	public void UpdateAddBulletButton(bool state)
	{
		game_main_panel.ShowAddBulletButton(state);
	}

	// 0xe1cc8
	public void FatCookSummon()
	{
		if (mission_controller.mission_type == MissionType.Boss)
		{
			StartCoroutine(((BossMissionController)mission_controller).FatcookSummon());
		}
		else
		{
			UnityEngine.Debug.LogWarning("fatcook summon disenable.");
		}
	}

	// 0xe1d98
	public void OnStartConvoyed()
	{
		NPCConvoyMissionController nPCConvoyMissionController = mission_controller as NPCConvoyMissionController;
		if (nPCConvoyMissionController != null)
		{
			nPCConvoyMissionController.StartSpawnEnemy();
			UnityEngine.Debug.Log("On start npc convoy! Monster come out!");
		}
	}

	// 0xe1e44
	public void OnStartTakeRes()
	{
		NPCResourcesMissionController nPCResourcesMissionController = mission_controller as NPCResourcesMissionController;
		if (nPCResourcesMissionController != null)
		{
			nPCResourcesMissionController.StartSpawnEnemy();
		}
	}

	// 0xe1edc
	public void ResetMissionDifficulty()
	{
		enemy_standard_level = Mathf.Max(player_controller.avatar_data.level, player_controller.CurPrimaryWeapon.weapon_data.level * 3);
		enemy_standard_reward = GameData.Instance.GetSideEnemyStandardReward();
		enemy_standard_reward_total = GameData.Instance.GetSideEnemyStandardRewardTotal();
		if (!GameData.Instance.cur_quest_info.is_side_quest)
		{
			enemy_standard_hp = GameConfig.Instance.Main_Quest_Difficulty_Set[GameData.Instance.main_mission_level].killTime * (GameConfig.Instance.Main_Quest_Difficulty_Set[GameData.Instance.main_mission_level].playerDps + GameConfig.Instance.Main_Quest_Difficulty_Set[GameData.Instance.main_mission_level].weaponDps) * GameConfig.Instance.Main_Quest_Difficulty_Set[GameData.Instance.main_mission_level].comboVal;
			enemy_standard_dps = GameConfig.Instance.Main_Quest_Difficulty_Set[GameData.Instance.main_mission_level].playerHp / GameConfig.Instance.Main_Quest_Difficulty_Set[GameData.Instance.main_mission_level].deathTime;
			enemy_standard_reward = GameConfig.Instance.Main_Quest_Difficulty_Set[GameData.Instance.main_mission_level].reward / enemy_standard_reward_total * enemy_standard_reward;
		}
		else
		{
			enemy_standard_level = player_controller.avatar_data.level;
			int num = 0;
			int num2 = 0;
			float num3 = 0f;
			float num4 = 0f;
			if (GameData.Instance.cur_quest_info.mission_type == MissionType.Daily)
			{
				int day_level = GameData.Instance.day_level;
				foreach (int key in GameConfig.Instance.Daily_Quest_Hp_Difficulty_Set.Keys)
				{
					if (key <= day_level)
					{
						num = key;
					}
				}
				num2 = GameConfig.Instance.Daily_Quest_Hp_Difficulty_Set[num].hp_n;
				num3 = GameConfig.Instance.Daily_Quest_Hp_Difficulty_Set[num].hpParaA;
				num4 = GameConfig.Instance.Daily_Quest_Hp_Difficulty_Set[num].hpParaB;
			}
			else
			{
				int day_level = GameData.Instance.day_level;
				foreach (int key2 in GameConfig.Instance.Side_Quest_Hp_Difficulty_Set.Keys)
				{
					if (key2 <= day_level)
					{
						num = key2;
					}
				}
				num2 = GameConfig.Instance.Side_Quest_Hp_Difficulty_Set[num].hp_n;
				num3 = GameConfig.Instance.Side_Quest_Hp_Difficulty_Set[num].hpParaA;
				num4 = GameConfig.Instance.Side_Quest_Hp_Difficulty_Set[num].hpParaB;
			}
			enemy_standard_hp = num3 + num4 * (float)(GameData.Instance.day_level - num2);
			float num5 = 0f;
			float num6 = 0f;
			int num7 = 0;
			int day_level2 = GameData.Instance.day_level;
			if (GameData.Instance.cur_quest_info.mission_type == MissionType.Daily)
			{
				foreach (int key3 in GameConfig.Instance.Daily_Quest_Dmg_Difficulty_Set.Keys)
				{
					if (key3 <= day_level2)
					{
						num = key3;
					}
				}
				num3 = GameConfig.Instance.Daily_Quest_Dmg_Difficulty_Set[num].dmgParaA;
				num4 = GameConfig.Instance.Daily_Quest_Dmg_Difficulty_Set[num].dmgParaB;
				num7 = GameConfig.Instance.Daily_Quest_Dmg_Difficulty_Set[num].dmg_n;
				AvatarData avatarData = GameData.Instance.AvatarData_Set[AvatarType.Human];
				num5 = avatarData.GetVatarHpWithLv(player_controller.avatar_data.level);
				num6 = 1f;
			}
			else
			{
				foreach (int key4 in GameConfig.Instance.Side_Quest_Dmg_Difficulty_Set.Keys)
				{
					if (key4 <= day_level2)
					{
						num = key4;
					}
				}
				num3 = GameConfig.Instance.Side_Quest_Dmg_Difficulty_Set[num].dmgParaA;
				num4 = GameConfig.Instance.Side_Quest_Dmg_Difficulty_Set[num].dmgParaB;
				num7 = GameConfig.Instance.Side_Quest_Dmg_Difficulty_Set[num].dmg_n;
				num5 = player_controller.avatar_data.hp_capacity;
				num6 = player_controller.avatar_data.config.fix_val;
			}
			enemy_standard_dps = num5 / (num3 + num4 * (float)(day_level2 - num7)) * num6;
			if (GameData.Instance.cur_quest_info.mission_type == MissionType.Daily)
			{
				if (GameData.Instance.is_crazy_daily)
				{
					enemy_standard_reward *= GameConfig.Instance.Mission_Enemy_Reward_Info.daily_ratio_b;
				}
				else
				{
					enemy_standard_reward *= GameConfig.Instance.Mission_Enemy_Reward_Info.daily_ratio_a;
				}
			}
			else
			{
				enemy_standard_reward *= GameConfig.Instance.Mission_Enemy_Reward_Info.side_ratio;
			}
		}
		UnityEngine.Debug.Log("enemy_standard_reward total:" + enemy_standard_reward_total);
		UnityEngine.Debug.Log("enemy_standard_reward:" + enemy_standard_reward);
		UnityEngine.Debug.Log("enemy_standard_hp:" + enemy_standard_hp);
		UnityEngine.Debug.Log("enemy_standard_dps:" + enemy_standard_dps);
		UnityEngine.Debug.Log("mission lv:" + MissionLevel);
	}

	// 0xe2df0
	public float GetStandardWeaponDps(int weapon_lv)
	{
		int key = 0;
		foreach (int key2 in GameConfig.Instance.Standard_Weapon_Dps_Set.Keys)
		{
			if (key2 <= weapon_lv)
			{
				key = key2;
			}
		}
		return GameConfig.Instance.Standard_Weapon_Dps_Set[key].base_val + GameConfig.Instance.Standard_Weapon_Dps_Set[key].para_val * (float)(weapon_lv - key);
	}

	// 0xe3004
	public virtual void OnEnemySpawn(EnemyData enemy_data)
	{
		if (mission_controller.mission_type == MissionType.Cleaner)
		{
			((CleanerMissionController)mission_controller).mission_life -= enemy_data.exp;
		}
		else if (mission_controller.mission_type == MissionType.Daily)
		{
			((DailyMissionController)mission_controller).mission_life -= enemy_data.exp;
		}
	}

	// 0xe3138
	public void GoShopScene()
	{
		GameData.Instance.loading_to_scene = "UIMain";
		SceneManager.LoadScene("Loading");
	}

	// 0xe31a0
	public void UpdateSecondaryWeaponFrame(string frame)
	{
		game_main_panel.UpdateSecondaryWeaponFrame(frame);
	}

	// 0xe31e8
	public void SetComboBarStar(int star_count)
	{
		game_main_panel.SetComboBarStar(star_count);
	}

	// 0xe3230
	public void OnGameCgStart()
	{
		HidePanels();
		cg_panel.Show();
	}

	// 0xe327c
	public void OnGameCgEnd()
	{
		HidePanels();
		game_main_panel.Show();
		GamePlayingState = PlayingState.Gaming;
	}

	// 0xe32cc
	public void StartCameraRoam()
	{
		OnGameCgStart();
		string text = "SceneRoamPath";
		switch (GameData.Instance.cur_quest_info.mission_type)
		{
		case MissionType.Npc_Resources:
			text += "_Res";
			break;
		case MissionType.Boss:
			text += "_Boss";
			break;
		}
		roam_order = GameObject.Find(text).transform.Find("CameraRoamOrder").gameObject.GetComponent<RoamOrder>();
		roam_order.OnShow(main_camera.GetComponent<Camera>(), true);
	}

	// 0xe3420
	public void StopCameraRoam()
	{
		is_skip_cg = true;
		roam_order.OnEnd();
		Instance.enable_boss_spawn = true;
		Invoke("OnGameCgEnd", 1f);
	}

	// 0xe34b4
	public void OnBossMissionOver()
	{
		game_main_panel.boss_panel.SetContent(1 + " / " + 1);
		CleanSceneEnemy();
		HidePanels();
		((GameCgPanelController)cg_panel).HideSkipButton();
		cg_panel.Show();
	}

	// 0xe35e0
	public void CleanSceneEnemy()
	{
		foreach (EnemyController value in Instance.Enemy_Set.Values)
		{
			value.OnMissionOverDead(player_controller, value.centroid, Vector3.down);
		}
	}

	// 0xe37a4
	public void ShowUnlockWeaponPanel()
	{
		UnityEngine.Debug.Log("ShowUnlockWeaponPanel weapon:" + unlock_new_weapon_name);
		HidePanels();
		unlock_panel.Show();
		GameObject gameObject = Object.Instantiate(Resources.Load("Prefabs/UIWeapon/" + unlock_new_weapon_name)) as GameObject;
		GameObject gameObject2 = Object.Instantiate(gameObject.GetComponent<SinglePrefabReference>().Instance) as GameObject;
		ItemRotateScript itemRotateScript = gameObject2.AddComponent<ItemRotateScript>();
		itemRotateScript.enableUpandDown = false;
		((GameUnlockPanelController)unlock_panel).EnableCameraTexture(gameObject2);
		Invoke("GoShopScene", 5f);
	}
}
