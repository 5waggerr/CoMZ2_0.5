using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class PlayerController : ObjectController
{
	public enum ComboBuffType
	{
		None = 1,
		Fast = 2,
		Strong = 3,
		SuperMan = 4
	}

	public int player_id;

	// 0x1041b0
	public string ANI_MOVE_IDLE_ORI = "LowerBody_Idle01";

	public string ANI_MOVE_IDLE = "LowerBody_Idle01";

	public string ANI_MOVE_RUN = "Lower_body_Run01";

	public string ANI_MOVE_RUN_FORWORD = "Lower_body_Run01";

	public string ANI_MOVE_RUN_LEFT = "Lower_body_Run03";

	public string ANI_MOVE_RUN_RIGHT = "Lower_body_Run04";

	public string ANI_MOVE_RUN_BACK = "Lower_body_Run02";

	public string ANI_SHIELD_BREAK = "Shield_UpperBody_BreakRun01";

	public string ANI_CHAISAW_SKILL = "Electric_saw_OT01";

	public PlayerState IDLE_STATE;

	public PlayerState RUN_STATE;

	public PlayerState IDLE_SHOOT_STATE;

	public PlayerState SHOOT_STATE;

	public PlayerState AFTER_SHOOT_STATE;

	public PlayerState RELOAD_STATE;

	public PlayerState SWITCH_WEAPON_STATE;

	public PlayerState GOTHIT_STATE;

	public PlayerState DEAD_STATE;

	public PlayerState SHIELD_BREAK_STATE;

	public PlayerState CHAISAW_SKILL_STATE;

	protected PlayerState move_state;

	protected PlayerState fire_state;

	protected PlayerState last_fire_state;

	protected SimpleCharacterMotor character_motor;

	public AvatarData avatar_data;

	protected List<WeaponController> primary_weapon = new List<WeaponController>();

	protected WeaponController secondary_weapon;

	protected WeaponController cur_weapon;

	protected WeaponController cur_primary_weapon;

	public Transform spine;

	public Transform head_spine;

	public Quaternion spine_ori_rot = Quaternion.identity;

	public Quaternion head_spine_ori_rot = Quaternion.identity;

	protected float angle_v_spine;

	protected float angle_h_spine;

	protected float angle_v_head_spine;

	protected float angle_h_head_spine;

	protected float spine_rot_speed = 60f;

	public float fire_light_wall_decay = 10f;

	public float fire_light_wall_limit = 1.5f;

	public float fire_light_player_decay = 10f;

	public float fire_light_player_limit = 1.5f;

	public Light Fire_Light_Wall;

	public Light Fire_Light_Player;

	protected int last_fire_input;

	protected int cur_fire_input;

	protected bool could_enter_after_fire;

	protected ComboBuffType cur_combo_type = ComboBuffType.None;

	protected float cur_combo_val;

	protected float last_combo_val = 1f;

	protected float combo_fire_damage_ratio = 1f;

	protected float combo_fire_rate_ratio = 1f;

	protected float combo_limit_fast = 10f;

	protected float combo_limit_strong = 20f;

	protected float combo_limit_super = 30f;

	protected float combo_limit_max = 40f;

	protected float cur_combo_limit = 10f;

	public EnemyController chaisaw_target_enemy;

	public Transform chaisaw_view;

	public Transform chaisaw_pos;

	protected float cur_combo_update_time;

	protected float combo_update_rate = 0.25f;

	public GameObject combo_buff_obj;

	public GameObject eff_base_ball;

	protected TAudioController Taudio_controller;

	protected GameObject cowboy_cap;

	public PlayerState MoveState
	{
		// 0x104478
		get
		{
			return move_state;
		}
	}

	public PlayerState FireState
	{
		// 0x1044ac
		get
		{
			return fire_state;
		}
	}

	public PlayerState LastFireState
	{
		// 0x1044e0
		get
		{
			return last_fire_state;
		}
	}

	public WeaponController CurSecondaryWeapon
	{
		// 0x104514
		get
		{
			return secondary_weapon;
		}
	}

	public WeaponController CurWeapon
	{
		// 0x104548
		get
		{
			return cur_weapon;
		}
	}

	public WeaponController CurPrimaryWeapon
	{
		// 0x10457c
		get
		{
			return cur_primary_weapon;
		}
	}

	public int LastFireInput
	{
		// 0x1045b0
		get
		{
			return last_fire_input;
		}
	}

	public int CurFireInput
	{
		// 0x1045e4
		get
		{
			return cur_fire_input;
		}
	}

	public bool CouldEnterAfterFire
	{
		// 0x104618
		get
		{
			return could_enter_after_fire;
		}
		// 0x10464c
		set
		{
			could_enter_after_fire = value;
		}
	}

	public ComboBuffType ComboType
	{
		// 0x104688
		get
		{
			return cur_combo_type;
		}
	}

	public float ComboDamageRatio
	{
		// 0x1046bc
		get
		{
			return combo_fire_damage_ratio;
		}
	}

	public float ComboRateRatio
	{
		// 0x1046fc
		get
		{
			return combo_fire_rate_ratio;
		}
	}

	public GameObject CowboyCap
	{
		// 0x10473c
		get
		{
			return cowboy_cap;
		}
	}

	// 0x104770
	private void Awake()
	{
		IDLE_STATE = PlayerState.Create(PlayerStateType.Idle, this);
		RUN_STATE = PlayerState.Create(PlayerStateType.Run, this);
		IDLE_SHOOT_STATE = PlayerState.Create(PlayerStateType.IdleShoot, this);
		SHOOT_STATE = PlayerState.Create(PlayerStateType.Shoot, this);
		AFTER_SHOOT_STATE = PlayerState.Create(PlayerStateType.AfterShoot, this);
		RELOAD_STATE = PlayerState.Create(PlayerStateType.Reload, this);
		SWITCH_WEAPON_STATE = PlayerState.Create(PlayerStateType.SwitchWeapon, this);
		GOTHIT_STATE = PlayerState.Create(PlayerStateType.GotHit, this);
		DEAD_STATE = PlayerState.Create(PlayerStateType.Dead, this);
		SHIELD_BREAK_STATE = PlayerState.Create(PlayerStateType.ShieldBreak, this);
		CHAISAW_SKILL_STATE = PlayerState.Create(PlayerStateType.ChaisawSkill, this);
		SetMoveState(IDLE_STATE);
		SetFireState(IDLE_SHOOT_STATE);
		ResetAnimationLayer();
		character_motor = GetComponent<SimpleCharacterMotor>();
		GetComponent<PlayerAnimationEvent>().SetController(this);
		if (spine != null)
		{
			spine_ori_rot = spine.localRotation;
		}
		if (head_spine != null)
		{
			head_spine_ori_rot = head_spine.localRotation;
		}
		if (head_spine != null)
		{
			head_spine_ori_rot = head_spine.localRotation;
		}
		combo_buff_obj.SetActive(false);
		StopBaseBallEff();
	}

	// 0x1049c0
	protected override void Start()
	{
		GameSceneController.Instance.player_controller = this;
		GameSceneController.Instance.Player_Set.Add(player_id, this);
		Fire_Light_Wall.enabled = false;
		Fire_Light_Player.enabled = false;
	}

	// 0x104a58
	protected override void Update()
	{
		if (Time.deltaTime == 0f || Time.timeScale == 0f)
		{
			return;
		}
		ResetFireInput();
		if (GameSceneController.Instance.GamePlayingState == PlayingState.Lose || GameSceneController.Instance.GamePlayingState == PlayingState.Win)
		{
			SetMoveState(IDLE_STATE);
			move_state.DoStateLogic(Time.deltaTime);
			fire_state.DoStateLogic(Time.deltaTime);
			DetermineFireState();
		}
		else if (!(spine == null))
		{
			if (cur_weapon != null)
			{
				DoAutoLock(Time.deltaTime, cur_weapon);
			}
			if (fire_state != null)
			{
				fire_state.DoStateLogic(Time.deltaTime);
				DetermineFireState();
			}
			if (move_state != null && (fire_state == null || fire_state.GetStateType() != CHAISAW_SKILL_STATE.GetStateType()))
			{
				move_state.DoStateLogic(Time.deltaTime);
				DetermineMoveState();
			}
			if (character_motor != null && fire_state != DEAD_STATE)
			{
				character_motor.DoLogic();
			}
			ComboDologic(Time.deltaTime);
		}
	}

	// 0x104d2c
	public void CheckFireWeapon()
	{
		if (!EnableControll())
		{
			return;
		}
		if (GameSceneController.Instance.input_controller.PrimaryFire)
		{
			if (cur_weapon != cur_primary_weapon)
			{
				ChangeCurWeapon(cur_primary_weapon);
			}
		}
		else if (GameSceneController.Instance.input_controller.SecondaryFire && cur_weapon != secondary_weapon && CouldUseSecondaryWeapon())
		{
			ChangeCurWeapon(secondary_weapon);
		}
	}

	// 0x104e1c
	public void ResetFireWeapon()
	{
		if (cur_weapon != cur_primary_weapon)
		{
			ChangeCurWeapon(cur_primary_weapon);
		}
	}

	// 0x104e68
	public void FireLight(bool state, float time)
	{
		if (state)
		{
			Fire_Light_Wall.enabled = state;
			Fire_Light_Wall.intensity = fire_light_wall_limit;
		}
		else
		{
			Fire_Light_Wall.intensity -= time * fire_light_wall_decay;
			if (Fire_Light_Wall.intensity <= 0.1f)
			{
				Fire_Light_Wall.enabled = false;
			}
		}
		if (state)
		{
			Fire_Light_Player.enabled = state;
			Fire_Light_Player.intensity = fire_light_player_limit;
		}
		else
		{
			Fire_Light_Player.intensity -= time * fire_light_player_decay;
			if (Fire_Light_Player.intensity <= 0.1f)
			{
				Fire_Light_Player.enabled = false;
			}
		}
	}

	// 0x10506c
	public void Fire(PlayerStateType state_type, float deltaTime)
	{
		CheckFireWeapon();
		if (!GameSceneController.Instance.input_controller.SecondaryFire || CouldUseSecondaryWeapon())
		{
			cur_weapon.FireUpdate(this, Time.deltaTime);
		}
		else
		{
			UnityEngine.Debug.Log("secondary weapon can not fire.");
		}
	}

	// 0x10513c
	public void StopFire()
	{
		if (cur_weapon != null)
		{
			cur_weapon.StopFire(this);
		}
		Fire_Light_Wall.enabled = false;
		Fire_Light_Player.enabled = false;
	}

	// 0x1051bc
	public virtual void SetMoveState(PlayerState state)
	{
		if (move_state == null)
		{
			move_state = state;
			state.OnEnterState();
		}
		else if (move_state != null && move_state.GetStateType() != state.GetStateType())
		{
			move_state.OnExitState();
			move_state = state;
			state.OnEnterState();
		}
	}

	// 0x105268
	public virtual void SetFireState(PlayerState state)
	{
		if (fire_state == null)
		{
			last_fire_state = state;
			fire_state = state;
			state.OnEnterState();
		}
		else if (fire_state != null && fire_state.GetStateType() != state.GetStateType())
		{
			last_fire_state = fire_state;
			fire_state.OnExitState();
			fire_state = state;
			state.OnEnterState();
		}
	}

	// 0x105320
	public void SetAvatarData(AvatarData data)
	{
		avatar_data = data;
		data.ResetData();
		GameSceneController.Instance.SetExpBar((float)avatar_data.cur_exp.GetIntVal() / (float)avatar_data.next_level_exp.GetIntVal());
		GameSceneController.Instance.SetHpBar(1f);
		GameSceneController.Instance.SetLevelLabel(avatar_data.level);
		StartCoroutine(ChangMotorSpeed());
		StartCoroutine(InitWeapon());
		if (avatar_data.avatar_type == AvatarType.Cowboy)
		{
			cowboy_cap = base.transform.Find("Bip01/Spine_00/Bip01 Spine/Spine_0/Bip01 Spine1/Bip01 Neck/Head_0/Bip01 Head/Cowboy01_Low").gameObject;
		}
	}

	// 0x1054d8, 0x17a2dc
	[DebuggerHidden]
	public IEnumerator ChangMotorSpeed()
	{
		while (character_motor == null)
		{
			yield return 1;
		}
		character_motor.maxForwardSpeed = avatar_data.move_speed;
		character_motor.maxSidewaysSpeed = avatar_data.move_speed * 0.8f;
		character_motor.maxBackwardsSpeed = avatar_data.move_speed * 0.5f;
		character_motor.maxVelocityChange = avatar_data.move_speed * 2f;
	}

	// 0x105520
	public void ResetMotorSpeed()
	{
		if (!(cur_weapon == null))
		{
			character_motor.maxForwardSpeed = avatar_data.move_speed - cur_weapon.weapon_data.config.moveSpeedDrag;
			character_motor.maxSidewaysSpeed = character_motor.maxForwardSpeed * 0.8f;
			character_motor.maxBackwardsSpeed = character_motor.maxForwardSpeed * 0.5f;
			character_motor.maxVelocityChange = character_motor.maxForwardSpeed * 2f;
		}
	}

	// 0x105614, 0x17a564
	[DebuggerHidden]
	public IEnumerator InitWeapon()
	{
		while (spine == null)
		{
			yield return 1;
		}
		for (int i = 0; i < 1; i++)
		{
			if (avatar_data.primary_equipment != "None")
			{
				WeaponController weaponController = WeaponFactory.CreateWeapon(avatar_data.primary_equipment);
				weaponController.SetWeaponAni(base.gameObject, spine);
				if (weaponController.weapon_type == WeaponType.Shield || weaponController.weapon_type == WeaponType.Medicine)
				{
					weaponController.Reset(base.transform.Find("Bip01/Spine_00/Bip01 Spine/Spine_0/Bip01 Spine1/Bip01 Neck/Bip01 L Clavicle/Bip01 L UpperArm/Bip01 L Forearm/Bip01 Prop2"));
				}
				else
				{
					weaponController.Reset(base.transform.Find("Bip01/Spine_00/Bip01 Spine/Spine_0/Bip01 Spine1/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm/Bip01 Prop1"));
				}
				primary_weapon.Add(weaponController);
			}
		}
		if (avatar_data.secondary_equipment != "None")
		{
			secondary_weapon = WeaponFactory.CreateWeapon(avatar_data.secondary_equipment);
			secondary_weapon.SetWeaponAni(base.gameObject, spine);
			if (secondary_weapon.weapon_type == WeaponType.Shield || secondary_weapon.weapon_type == WeaponType.Medicine)
			{
				secondary_weapon.Reset(base.transform.Find("Bip01/Spine_00/Bip01 Spine/Spine_0/Bip01 Spine1/Bip01 Neck/Bip01 L Clavicle/Bip01 L UpperArm/Bip01 L Forearm/Bip01 Prop2"));
			}
			else
			{
				secondary_weapon.Reset(base.transform.Find("Bip01/Spine_00/Bip01 Spine/Spine_0/Bip01 Spine1/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm/Bip01 Prop1"));
			}
		}
		cur_primary_weapon = primary_weapon[0];
		ChangeCurWeapon(cur_primary_weapon);
	}

	// 0x10565c
	public bool ChangePrimaryWeapon(WeaponController weapon_desired)
	{
		foreach (WeaponController item in primary_weapon)
		{
			if (item.weapon_data.weapon_name == weapon_desired.weapon_data.weapon_name)
			{
				cur_primary_weapon = item;
				if (cur_weapon != secondary_weapon)
				{
					ChangeCurWeapon(cur_primary_weapon);
				}
				return true;
			}
		}
		return false;
	}

	// 0x1057ec
	public void ChangeNextPrimaryWeapon()
	{
		if (primary_weapon.Count <= 1 || !(cur_primary_weapon != null))
		{
			return;
		}
		int num = 0;
		foreach (WeaponController item in primary_weapon)
		{
			if (item.weapon_data.weapon_name == cur_primary_weapon.weapon_data.weapon_name)
			{
				ChangePrimaryWeapon(primary_weapon[(num + 1) % primary_weapon.Count]);
				break;
			}
			num++;
		}
	}

	// 0x1059bc
	public void ChangeCurWeapon(WeaponController weapon)
	{
		bool flag = cur_weapon != null;
		if (flag)
		{
			StopFire();
			cur_weapon.GunOff();
		}
		if (fire_state != null && fire_state.GetStateType() == SWITCH_WEAPON_STATE.GetStateType())
		{
			SetFireState(IDLE_SHOOT_STATE);
		}
		cur_weapon = weapon;
		weapon.GunOn();
		if (flag)
		{
			SetFireState(SWITCH_WEAPON_STATE);
		}
		UpdateWeaponUIShow();
		GameSceneController.Instance.SetSightBeadMaxStretch(cur_weapon.weapon_data.stretch_max);
		GetMoveIdleAnimation(fire_state);
		if (move_state.GetStateType() == PlayerStateType.Idle)
		{
			ResetSightOriPos();
		}
		else if (move_state.GetStateType() == PlayerStateType.Run)
		{
			ResetSightOriPosRun();
		}
		ResetSightTexture();
		ResetMotorSpeed();
		GameSceneController.Instance.ResetAutoLock();
		GameSceneController.Instance.SetComboLabel(cur_combo_type.ToString());
	}

	// 0x105bf8
	public void UpdateWeaponUIShow()
	{
		if (GameSceneController.Instance.input_controller.Fire && GameSceneController.Instance.input_controller.SecondaryFire && !secondary_weapon.HaveBullets() && !secondary_weapon.weapon_data.EnableReload())
		{
			secondary_weapon.UpdateWeaponFrame();
			GameSceneController.Instance.UpdateBulletLabel(secondary_weapon.weapon_data.clip_bullet_count + "/" + (secondary_weapon.weapon_data.total_bullet_count - secondary_weapon.weapon_data.clip_bullet_count));
			GameSceneController.Instance.UpdateAddBulletButton(false);
			return;
		}
		if (cur_weapon == secondary_weapon)
		{
			GameSceneController.Instance.UpdateBulletLabel(cur_weapon.weapon_data.clip_bullet_count.ToString());
			GameSceneController.Instance.UpdateAddBulletButton(false);
		}
		else
		{
			GameSceneController.Instance.UpdateBulletLabel(cur_weapon.weapon_data.clip_bullet_count + "/" + (cur_weapon.weapon_data.total_bullet_count - cur_weapon.weapon_data.clip_bullet_count));
			if (cur_weapon.weapon_data.total_bullet_count < 1)
			{
				GameSceneController.Instance.UpdateAddBulletButton(true);
			}
			else
			{
				GameSceneController.Instance.UpdateAddBulletButton(false);
			}
		}
		cur_weapon.UpdateWeaponFrame();
	}

	// 0x105f54
	public virtual bool CouldUseSecondaryWeapon()
	{
		if (!secondary_weapon.HaveBullets() && !secondary_weapon.weapon_data.EnableReload())
		{
			return false;
		}
		return true;
	}

	// 0x105fcc
	public void ResetFireInterval()
	{
		cur_weapon.ResetFireInterval();
	}

	// 0x106010
	public override void OnHit(float damage, WeaponController weapon, ObjectController controller, Vector3 hit_point, Vector3 hit_normal)
	{
		if (GameSceneController.Instance.GamePlayingState != PlayingState.Gaming || !EnableControll())
		{
			return;
		}
		if (cur_weapon.weapon_type == WeaponType.Shield && ((ShieldController)cur_weapon).EnableDefense())
		{
			damage = ((ShieldController)cur_weapon).OnDefense(damage);
			if (damage == 0f)
			{
				return;
			}
		}
		if (avatar_data.cur_hp > 0f)
		{
			avatar_data.Injured(damage);
			if (avatar_data.cur_hp <= 0f)
			{
				avatar_data.cur_hp = 0f;
				OnDead(damage, weapon, controller, hit_point, hit_normal);
				SetFireState(DEAD_STATE);
			}
			UpdateHpBar();
			GameSceneController.Instance.screen_blood.OnInjured();
			EnemyController enemyController = controller as EnemyController;
			if (enemyController != null && enemyController.IsBoss)
			{
				GameSceneController.Instance.boss_screen_blood1.OnInjured();
				GameSceneController.Instance.boss_screen_blood2.OnInjured();
			}
		}
	}

	// 0x1063c0
	public override void OnDead(float damage, WeaponController weapon, ObjectController controller, Vector3 hit_point, Vector3 hit_normal)
	{
		GameSceneController.Instance.MissionFailed();
	}

	// 0x106448
	public virtual void CheckHit()
	{
		cur_weapon.CheckHit(this);
	}

	// 0x10648c
	public virtual void DetermineMoveState()
	{
		if (GameSceneController.Instance.input_controller.Moving)
		{
			SetMoveState(RUN_STATE);
		}
		else
		{
			SetMoveState(IDLE_STATE);
		}
	}

	// 0x106510
	public virtual void DetermineFireState()
	{
		if (fire_state.GetStateType() != PlayerStateType.Dead && fire_state.GetStateType() != PlayerStateType.GotHit && fire_state.GetStateType() != PlayerStateType.Reload && fire_state.GetStateType() != PlayerStateType.SwitchWeapon && fire_state.GetStateType() != PlayerStateType.Shoot && fire_state.GetStateType() != PlayerStateType.ShieldBreak && fire_state.GetStateType() != PlayerStateType.ChaisawSkill)
		{
			CalculateSetFireState();
		}
	}

	// 0x1065f4
	public virtual void ResetFireInput()
	{
		if (last_fire_input != cur_fire_input)
		{
			last_fire_input = cur_fire_input;
		}
		if (!GameSceneController.Instance.input_controller.Fire)
		{
			cur_fire_input = 0;
		}
		else if (GameSceneController.Instance.input_controller.PrimaryFire)
		{
			cur_fire_input = 1;
		}
		else if (GameSceneController.Instance.input_controller.SecondaryFire)
		{
			cur_fire_input = 2;
		}
	}

	// 0x1066dc
	public virtual void CalculateSetFireState()
	{
		if (GameSceneController.Instance.input_controller.Fire)
		{
			if (!GameSceneController.Instance.input_controller.SecondaryFire || CouldUseSecondaryWeapon())
			{
				if (cur_weapon.HaveBullets())
				{
					SetFireState(SHOOT_STATE);
				}
				else if (cur_weapon.weapon_data.EnableReload())
				{
					WeaponReload();
				}
				else
				{
					SetFireState(IDLE_SHOOT_STATE);
				}
			}
			else
			{
				SetFireState(IDLE_SHOOT_STATE);
			}
		}
		else if (could_enter_after_fire && fire_state.GetStateType() == SHOOT_STATE.GetStateType())
		{
			SetFireState(AFTER_SHOOT_STATE);
		}
		else if (fire_state.GetStateType() != AFTER_SHOOT_STATE.GetStateType())
		{
			SetFireState(IDLE_SHOOT_STATE);
		}
		if (last_fire_input != cur_fire_input)
		{
			UpdateWeaponUIShow();
		}
	}

	// 0x1068a4
	protected void ResetAnimationLayer()
	{
		GetComponent<Animation>()[ANI_MOVE_IDLE].layer = -1;
		GetComponent<Animation>()[ANI_MOVE_RUN_FORWORD].layer = -1;
		GetComponent<Animation>()[ANI_MOVE_RUN_BACK].layer = -1;
		GetComponent<Animation>()[ANI_MOVE_RUN_LEFT].layer = -1;
		GetComponent<Animation>()[ANI_MOVE_RUN_RIGHT].layer = -1;
	}

	// 0x1069ac
	public string GetFireStateAnimation(PlayerState run_state, PlayerState fire_state)
	{
		if (cur_weapon != null)
		{
			return cur_weapon.GetFireStateAnimation(run_state.GetStateType(), fire_state.GetStateType());
		}
		return ANI_MOVE_IDLE_ORI;
	}

	// 0x106a20
	public void GetMoveIdleAnimation(PlayerState fire_state)
	{
		if (cur_weapon != null)
		{
			ANI_MOVE_IDLE = cur_weapon.GetMoveIdleAnimation(fire_state.GetStateType());
		}
		else
		{
			ANI_MOVE_IDLE = ANI_MOVE_IDLE_ORI;
		}
	}

	// 0x106a8c
	public void WeaponReload()
	{
		if (EnableControll() && cur_weapon.weapon_data.Reload())
		{
			SetFireState(RELOAD_STATE);
		}
	}

	// 0x106af8
	public bool EnableReload()
	{
		return cur_weapon.weapon_data.EnableReload();
	}

	// 0x106b50
	public bool EnableWeaponUIProcess()
	{
		if (cur_weapon == secondary_weapon && fire_state.GetStateType() == PlayerStateType.Shoot)
		{
			return false;
		}
		return true;
	}

	// 0x106bb4
	public void ResetSpineRot(float deltaTime)
	{
		if (move_state != null && fire_state != null)
		{
			angle_h_spine = Mathf.MoveTowards(angle_h_spine, 0f, deltaTime * spine_rot_speed);
			angle_v_spine = Mathf.MoveTowards(angle_v_spine, 0f, deltaTime * spine_rot_speed);
			angle_h_head_spine = Mathf.MoveTowards(angle_h_head_spine, 0f, deltaTime * spine_rot_speed);
			angle_v_head_spine = Mathf.MoveTowards(angle_v_head_spine, 0f, deltaTime * spine_rot_speed);
			spine.transform.localRotation = spine_ori_rot;
			head_spine.transform.localRotation = head_spine_ori_rot;
			spine.transform.Rotate(base.transform.right, angle_v_spine, Space.World);
			spine.transform.Rotate(base.transform.up, angle_h_spine, Space.World);
		}
	}

	// 0x106f24
	public void ResetSpineRotFire()
	{
		if (!(spine == null) && move_state != null && fire_state != null && (fire_state == SHOOT_STATE || fire_state == AFTER_SHOOT_STATE))
		{
			spine.transform.localRotation = spine_ori_rot;
			head_spine.transform.localRotation = head_spine_ori_rot;
			angle_h_spine = 0f;
			angle_v_spine = 0f - GameSceneController.Instance.main_camera.AngleV;
			angle_h_head_spine = 0f;
			angle_v_head_spine = 0f;
			spine.transform.Rotate(base.transform.right, angle_v_spine, Space.World);
			spine.transform.Rotate(base.transform.up, angle_h_spine, Space.World);
			head_spine.transform.Rotate(base.transform.right, angle_v_head_spine, Space.World);
			head_spine.transform.Rotate(base.transform.up, angle_h_head_spine, Space.World);
		}
	}

	// 0x107298
	public void UpdateRunAni(float deltaTime)
	{
		Vector3 zero = Vector3.zero;
		if (character_motor != null)
		{
			float num = Vector3.Angle(base.transform.forward, character_motor.desiredMovementDirection);
			if (num <= 60f)
			{
				ANI_MOVE_RUN = ANI_MOVE_RUN_FORWORD;
				angle_h_spine = Mathf.MoveTowards(angle_h_spine, 0f, deltaTime * spine_rot_speed);
				angle_v_spine = Mathf.MoveTowards(angle_v_spine, 10f, deltaTime * spine_rot_speed);
				angle_h_head_spine = Mathf.MoveTowards(angle_h_head_spine, 0f, deltaTime * spine_rot_speed);
				angle_v_head_spine = Mathf.MoveTowards(angle_v_head_spine, -10f, deltaTime * spine_rot_speed);
			}
			else if (num >= 140f)
			{
				ANI_MOVE_RUN = ANI_MOVE_RUN_BACK;
				angle_h_spine = Mathf.MoveTowards(angle_h_spine, 0f, deltaTime * spine_rot_speed);
				angle_v_spine = Mathf.MoveTowards(angle_v_spine, -10f, deltaTime * spine_rot_speed);
				angle_h_head_spine = Mathf.MoveTowards(angle_h_head_spine, 0f, deltaTime * spine_rot_speed);
				angle_v_head_spine = Mathf.MoveTowards(angle_v_head_spine, 0f, deltaTime * spine_rot_speed);
			}
			else
			{
				zero = base.transform.InverseTransformDirection(character_motor.desiredMovementDirection);
				if (zero.x > 0f)
				{
					ANI_MOVE_RUN = ANI_MOVE_RUN_RIGHT;
					angle_h_spine = Mathf.MoveTowards(angle_h_spine, 10f, deltaTime * spine_rot_speed);
					angle_v_spine = Mathf.MoveTowards(angle_v_spine, 10f, deltaTime * spine_rot_speed);
					angle_h_head_spine = Mathf.MoveTowards(angle_h_head_spine, 0f, deltaTime * spine_rot_speed);
					angle_v_head_spine = Mathf.MoveTowards(angle_v_head_spine, -10f, deltaTime * spine_rot_speed);
				}
				else
				{
					ANI_MOVE_RUN = ANI_MOVE_RUN_LEFT;
					angle_h_spine = Mathf.MoveTowards(angle_h_spine, -20f, deltaTime * spine_rot_speed);
					angle_v_spine = Mathf.MoveTowards(angle_v_spine, 10f, deltaTime * spine_rot_speed);
					angle_h_head_spine = Mathf.MoveTowards(angle_h_head_spine, 0f, deltaTime * spine_rot_speed);
					angle_v_head_spine = Mathf.MoveTowards(angle_v_head_spine, -10f, deltaTime * spine_rot_speed);
				}
			}
			if (fire_state == SHOOT_STATE || fire_state == AFTER_SHOOT_STATE)
			{
				angle_h_spine = Mathf.MoveTowards(angle_h_spine, 0f, deltaTime * spine_rot_speed);
				angle_v_spine = Mathf.MoveTowards(angle_v_spine, 0f, deltaTime * spine_rot_speed);
				angle_h_head_spine = Mathf.MoveTowards(angle_h_head_spine, 0f, deltaTime * spine_rot_speed);
				angle_v_head_spine = Mathf.MoveTowards(angle_v_head_spine, 0f, deltaTime * spine_rot_speed);
			}
			spine.transform.localRotation = spine_ori_rot;
			head_spine.transform.localRotation = head_spine_ori_rot;
			spine.transform.Rotate(base.transform.right, angle_v_spine, Space.World);
			spine.transform.Rotate(base.transform.up, angle_h_spine, Space.World);
			head_spine.transform.Rotate(base.transform.right, angle_v_head_spine, Space.World);
			head_spine.transform.Rotate(base.transform.up, angle_h_head_spine, Space.World);
		}
	}

	// 0x107ee4
	public void OnWeaponReload()
	{
		cur_weapon.OnWeaponReload();
		if (avatar_data.avatar_type == AvatarType.Cowboy && (cur_weapon.weapon_type == WeaponType.RocketLauncher || cur_weapon.weapon_type == WeaponType.PGM))
		{
			AnimationUtil.Stop(cowboy_cap);
			AnimationUtil.PlayAnimate(cowboy_cap, "RPG_Reload01", WrapMode.Once);
		}
	}

	// 0x107f78
	public void ResetWeaponFireReadyState()
	{
		if (cur_weapon != null)
		{
			cur_weapon.ResetWeaponFireReadyState();
		}
	}

	// 0x107fec
	public void OnEnterAfterFire()
	{
		if (cur_weapon != null)
		{
			cur_weapon.OnEnterAfterFire(this);
		}
	}

	// 0x108044
	public void SetAfterFireTime()
	{
		((PlayerAfterShootState)AFTER_SHOOT_STATE).interval_time = cur_weapon.GetAfterFireTime();
	}

	// 0x1080e0
	public void Recover(float hp)
	{
		avatar_data.cur_hp += hp;
		avatar_data.cur_hp = Mathf.Clamp(avatar_data.cur_hp, 0f, avatar_data.hp_capacity);
		UpdateHpBar();
	}

	// 0x1081a4
	public void UpdateHpBar()
	{
		GameSceneController.Instance.SetHpBar(avatar_data.cur_hp / avatar_data.hp_capacity);
	}

	// 0x10821c
	public void AddExp(int exp)
	{
		if (avatar_data.AddExp(exp))
		{
			UpdateHpBar();
			GameSceneController.Instance.SetLevelLabel(avatar_data.level);
			GameObject gameObject = GameSceneController.Instance.level_up_pool.GetComponent<ObjectPool>().CreateObject(base.transform.position, Quaternion.identity);
			gameObject.transform.parent = base.transform;
		}
		GameSceneController.Instance.SetExpBar((float)avatar_data.cur_exp.GetIntVal() / (float)avatar_data.next_level_exp.GetIntVal());
	}

	// 0x1083e8
	public void FinishSwitchWeaponFire()
	{
		if (cur_weapon != null)
		{
			cur_weapon.switch_ready_fire = true;
			could_enter_after_fire = true;
		}
	}

	// 0x10843c
	public virtual bool FinishFireAni()
	{
		return cur_weapon.FinishFireAni(this);
	}

	// 0x108480
	public void EnterAfterFire()
	{
		if (!cur_weapon.HaveBullets() && cur_weapon.weapon_data.EnableReload())
		{
			WeaponReload();
		}
		else if (could_enter_after_fire)
		{
			SetFireState(AFTER_SHOOT_STATE);
		}
		else if (fire_state.GetStateType() != AFTER_SHOOT_STATE.GetStateType())
		{
			SetFireState(IDLE_SHOOT_STATE);
		}
	}

	// 0x108550
	public void CheckFireEndState()
	{
		if (!GameSceneController.Instance.input_controller.SecondaryFire || CouldUseSecondaryWeapon())
		{
			if (cur_weapon.HaveBullets())
			{
				SetFireState(SHOOT_STATE);
			}
			else if (cur_weapon.weapon_data.EnableReload())
			{
				WeaponReload();
			}
			else
			{
				SetFireState(IDLE_SHOOT_STATE);
			}
		}
		else if (cur_weapon.weapon_type == WeaponType.Shield)
		{
			UnityEngine.Debug.Log("Enter Shield Break State.");
			SetFireState(SHIELD_BREAK_STATE);
		}
		else
		{
			SetFireState(IDLE_SHOOT_STATE);
		}
	}

	// 0x108684
	public void ResetSightOriPos()
	{
		if (cur_weapon != null)
		{
			GameSceneController.Instance.SightBead.SetSightOriPos(Mathf.Min(cur_weapon.weapon_data.config.stretchRangeOffset, cur_weapon.weapon_data.stretch_max));
		}
	}

	// 0x10874c
	public void ResetSightOriPosRun()
	{
		if (cur_weapon != null)
		{
			GameSceneController.Instance.SightBead.SetSightOriPos(Mathf.Min(cur_weapon.weapon_data.config.stretchRangeRunOffset, cur_weapon.weapon_data.stretch_max));
		}
	}

	// 0x108814
	public void ResetSightTexture()
	{
		Quaternion rot = Quaternion.identity;
		if (!(cur_weapon == null))
		{
			string texture_name = "zhunxin-1";
			if (cur_weapon.weapon_type == WeaponType.RocketLauncher || cur_weapon.weapon_type == WeaponType.PGM || cur_weapon.weapon_type == WeaponType.LaserGun)
			{
				rot = Quaternion.identity;
				texture_name = "zhunxin-2";
			}
			else if (cur_weapon.weapon_type == WeaponType.ShotGun || cur_weapon.weapon_type == WeaponType.Gatling)
			{
				rot = Quaternion.Euler(new Vector3(0f, 0f, 45f));
				texture_name = "zhunxin-3";
			}
			else
			{
				rot = Quaternion.identity;
			}
			GameSceneController.Instance.SightBead.ResetSightTexture(texture_name, rot);
		}
	}

	// 0x108a10
	public void DoAutoLock(float deltaTime, WeaponController weapon)
	{
		GameSceneController.Instance.DoAutoLock(deltaTime, weapon);
	}

	// 0x108a7c
	protected void ComboDologic(float deltaTime)
	{
		cur_combo_val -= deltaTime * 0.75f * (float)cur_combo_type;
		if (cur_combo_val <= 0f)
		{
			cur_combo_val = 0f;
			if (cur_combo_type != ComboBuffType.None)
			{
				cur_combo_type = ComboBuffType.None;
				OnComboBuffStop();
			}
		}
		cur_combo_update_time += deltaTime;
		if (cur_combo_update_time >= combo_update_rate)
		{
			if (cur_combo_val != last_combo_val)
			{
				GameSceneController.Instance.SetComboBar(cur_combo_val / cur_combo_limit);
			}
			last_combo_val = cur_combo_val;
			cur_combo_update_time = 0f;
		}
	}

	// 0x108c0c
	public void AddComboValue(float value)
	{
		cur_combo_val += value;
		if (cur_combo_val > combo_limit_max)
		{
			cur_combo_val = combo_limit_max;
		}
		if (cur_combo_val >= combo_limit_super)
		{
			if ((int)cur_combo_type < 4)
			{
				cur_combo_type = ComboBuffType.SuperMan;
				OnComboBuffSuperman();
			}
		}
		else if (cur_combo_val >= combo_limit_strong)
		{
			if ((int)cur_combo_type < 3)
			{
				cur_combo_type = ComboBuffType.Strong;
				OnComboBuffStrong();
			}
		}
		else if (cur_combo_val >= combo_limit_fast && (int)cur_combo_type < 2)
		{
			cur_combo_type = ComboBuffType.Fast;
			OnComboBuffFast();
		}
	}

	// 0x108d44
	public void ResetWeaponsComboRate()
	{
		if (secondary_weapon != null)
		{
			secondary_weapon.ComboRateRatio = combo_fire_rate_ratio;
			secondary_weapon.ResetFireAniSpeed(base.gameObject);
		}
		foreach (WeaponController item in primary_weapon)
		{
			if (item != null)
			{
				item.ComboRateRatio = combo_fire_rate_ratio;
				item.ResetFireAniSpeed(base.gameObject);
			}
		}
	}

	// 0x108f28
	protected void OnComboBuffFast()
	{
		combo_fire_rate_ratio = GameConfig.Instance.Player_Combo_Buff_Info[1].rate_ratio;
		combo_fire_damage_ratio = GameConfig.Instance.Player_Combo_Buff_Info[1].damage_ratio;
		ResetWeaponsComboRate();
		cur_combo_limit = combo_limit_strong;
		GameSceneController.Instance.SetComboLabel(cur_combo_type.ToString());
		GameSceneController.Instance.SetComboBarStar(1);
		GameObject gameObject = GameSceneController.Instance.combo_get_pool.GetComponent<ObjectPool>().CreateObject(base.transform.position, Quaternion.identity);
		gameObject.transform.parent = base.transform;
	}

	// 0x109130
	protected void OnComboBuffStrong()
	{
		combo_fire_rate_ratio = GameConfig.Instance.Player_Combo_Buff_Info[2].rate_ratio;
		combo_fire_damage_ratio = GameConfig.Instance.Player_Combo_Buff_Info[2].damage_ratio;
		ResetWeaponsComboRate();
		cur_combo_limit = combo_limit_super;
		GameSceneController.Instance.SetComboLabel(cur_combo_type.ToString());
		GameSceneController.Instance.SetComboBarStar(2);
		GameObject gameObject = GameSceneController.Instance.combo_get_pool.GetComponent<ObjectPool>().CreateObject(base.transform.position, Quaternion.identity);
		gameObject.transform.parent = base.transform;
	}

	// 0x109338
	protected void OnComboBuffSuperman()
	{
		combo_fire_rate_ratio = GameConfig.Instance.Player_Combo_Buff_Info[3].rate_ratio;
		combo_fire_damage_ratio = GameConfig.Instance.Player_Combo_Buff_Info[3].damage_ratio;
		ResetWeaponsComboRate();
		cur_combo_limit = combo_limit_max;
		GameSceneController.Instance.SetComboLabel(cur_combo_type.ToString());
		GameSceneController.Instance.SetComboBarStar(3);
		GameObject gameObject = GameSceneController.Instance.combo_get_pool.GetComponent<ObjectPool>().CreateObject(base.transform.position, Quaternion.identity);
		gameObject.transform.parent = base.transform;
		combo_buff_obj.SetActive(true);
	}

	// 0x109554
	protected void OnComboBuffStop()
	{
		combo_fire_rate_ratio = 1f;
		combo_fire_damage_ratio = 1f;
		ResetWeaponsComboRate();
		cur_combo_limit = combo_limit_fast;
		GameSceneController.Instance.SetComboLabel(cur_combo_type.ToString());
		GameSceneController.Instance.SetComboBarStar(0);
		combo_buff_obj.SetActive(false);
	}

	// 0x109664
	public void ReleaseChaisawTarget()
	{
		if (chaisaw_target_enemy != null)
		{
			chaisaw_target_enemy.OnChaisawInjuredResease(this);
		}
		ChaisawController chaisawController = cur_weapon as ChaisawController;
		if (chaisawController != null)
		{
			chaisawController.EnableChaisawBlood(false);
		}
	}

	// 0x109728
	public bool EnableControll()
	{
		return fire_state.GetStateType() != PlayerStateType.ChaisawSkill;
	}

	// 0x10977c
	public virtual void OnFireRelease()
	{
		cur_weapon.OnFireRelease(this);
	}

	// 0x1097c0
	public virtual void OnGetItem(GameItemController item)
	{
		UnityEngine.Debug.Log("player get item:" + item.item_type);
		if (item.item_type == ItemType.Gold)
		{
			GameData.Instance.total_cash += item.item_val;
			GameData.Instance.total_cash = new GameDataInt(Mathf.Clamp(GameData.Instance.total_cash.GetIntVal(), 0, 99999999));
			GameObject gameObject = Object.Instantiate(GameSceneController.Instance.Eff_Accessory[12], base.transform.position, Quaternion.identity) as GameObject;
			gameObject.transform.parent = base.transform;
			RemoveTimerScript removeTimerScript = gameObject.AddComponent<RemoveTimerScript>();
			removeTimerScript.life = 3f;
		}
		else if (item.item_type == ItemType.Hp)
		{
			Recover(item.item_val);
			GameObject gameObject2 = Object.Instantiate(GameSceneController.Instance.Eff_Accessory[5], base.transform.position, Quaternion.identity) as GameObject;
			gameObject2.transform.parent = base.transform;
			RemoveTimerScript removeTimerScript2 = gameObject2.AddComponent<RemoveTimerScript>();
			removeTimerScript2.life = 3f;
		}
		else if (item.item_type == ItemType.Bullet_PrimaryWeapon)
		{
			UnityEngine.Debug.Log("add bullet:" + item.item_val);
			cur_primary_weapon.weapon_data.AddBullet(item.item_val);
			GameObject gameObject3 = Object.Instantiate(GameSceneController.Instance.Eff_Accessory[11], base.transform.position, Quaternion.identity) as GameObject;
			gameObject3.transform.parent = base.transform;
			RemoveTimerScript removeTimerScript3 = gameObject3.AddComponent<RemoveTimerScript>();
			removeTimerScript3.life = 3f;
			UpdateWeaponUIShow();
		}
	}

	// 0x109d54
	public virtual void PlayBaseBallEff()
	{
		if (eff_base_ball != null)
		{
			eff_base_ball.SetActive(true);
			AnimationUtil.PlayAnimate(eff_base_ball, "klight_C", WrapMode.Once);
		}
	}

	// 0x109dc4
	public virtual void StopBaseBallEff()
	{
		if (eff_base_ball != null)
		{
			AnimationUtil.Stop(eff_base_ball);
			eff_base_ball.SetActive(false);
		}
	}

	// 0x109e20
	public virtual void PlayPlayerAudio(string audio_name)
	{
		if (Taudio_controller == null)
		{
			Taudio_controller = GetComponent<TAudioController>();
		}
		Taudio_controller.PlayAudio(audio_name);
	}

	// 0x109e94
	public virtual void StopPlayerAudio(string audio_name)
	{
		if (Taudio_controller == null)
		{
			Taudio_controller = GetComponent<TAudioController>();
		}
		Taudio_controller.StopAudio(audio_name);
	}
}
