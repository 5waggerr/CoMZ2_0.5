using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class EnemyController : ObjectController
{
	// 0xba684
	public string ANI_SHOW = "Show01";

	public string ANI_IDLE = "Idle01";

	public string ANI_RUN = "Run";

	public string ANI_ATTACK = "Attack01";

	public string ANI_INJURED = "Damage01";

	public string ANI_DEAD = "Death01";

	public string ANI_RAIL = string.Empty;

	public string ANI_PERCEIVE = string.Empty;

	public string ANI_CHAISAW_INJURED = "Damage_OT01";

	public string ANI_CUR_ATTACK = "Attack01";

	public EnemyState SHOW_STATE;

	public EnemyState IDLE_STATE;

	public EnemyState PATROL_STATE;

	public EnemyState PERCEIVE_STATE;

	public EnemyState RAIL_STATE;

	public EnemyState CATCHING_STATE;

	public EnemyState SHOOT_STATE;

	public EnemyState AFTER_SHOOT_STATE;

	public EnemyState INJURED_STATE;

	public EnemyState DEAD_STATE;

	public EnemyState CHAISAW_INJURED_STATE;

	protected EnemyState enemyState;

	public EnemyData enemy_data;

	public ObjectController target_player;

	public ControllerNavPath nav_pather;

	protected float fire_interval = 9999f;

	protected float injured_time;

	public float check_target_rate = 2f;

	protected float check_target_time;

	protected int enemy_id = -1;

	protected bool check_with_block;

	protected List<GameObject> m_accessory;

	protected bool is_partol;

	protected bool is_railing;

	protected bool is_rail_enable;

	public EnemyRailController cur_rail;

	public bool is_traped;

	public SceneTrapController trap_controller;

	public Transform perceive_trans;

	protected Vector3 patrol_posion = Vector3.zero;

	protected Vector3 born_posion = Vector3.zero;

	protected bool patrol_home;

	protected Dictionary<ObjectController, float> hatred_set = new Dictionary<ObjectController, float>();

	protected TAudioController autio_controller;

	protected GameObject head_ori;

	protected GameObject neck_ori;

	protected GameObject body_ori;

	protected GameObject head_broken;

	protected GameObject body_eff_prefab;

	protected GameObject body_eff;

	protected int chaisaw_skill_percent = 20;

	protected int head_broken_percent = 50;

	protected int body_broken_percent = 50;

	protected bool is_boss;

	public EnemyState Enemy_State
	{
		// 0xba844
		get
		{
			return enemyState;
		}
	}

	public float LastInjuredTime
	{
		// 0xba878
		get
		{
			return injured_time;
		}
	}

	public float LastCheckTargetTime
	{
		// 0xba8b8
		get
		{
			return check_target_time;
		}
	}

	public int EnemyID
	{
		// 0xba8f8
		get
		{
			return enemy_id;
		}
		// 0xba92c
		set
		{
			enemy_id = value;
		}
	}

	public bool WithoutBlockCheck
	{
		// 0xba968
		get
		{
			return check_with_block;
		}
		// 0xba99c
		set
		{
			check_with_block = value;
		}
	}

	public List<GameObject> Accessory
	{
		// 0xba9d8
		get
		{
			return m_accessory;
		}
		// 0xbaa0c
		set
		{
			m_accessory = value;
		}
	}

	public bool IsPartol
	{
		// 0xbaa48
		get
		{
			return is_partol;
		}
		// 0xbaa7c
		set
		{
			is_partol = value;
		}
	}

	public bool IsRail
	{
		// 0xbaab8
		get
		{
			return is_railing;
		}
		// 0xbaaec
		set
		{
			is_railing = value;
		}
	}

	public bool RailEnable
	{
		// 0xbab28
		get
		{
			return is_rail_enable;
		}
	}

	public bool AutioController
	{
		// 0xbab5c
		get
		{
			return autio_controller;
		}
	}

	public bool IsBoss
	{
		// 0xbab94
		get
		{
			return is_boss;
		}
		// 0xbabc8
		set
		{
			is_boss = value;
		}
	}

	public float SqrDistanceFromPlayer
	{
		// 0xbcc80
		get
		{
			if (target_player != null)
			{
				return (target_player.transform.position - base.transform.position).sqrMagnitude;
			}
			return 9999f;
		}
	}

	public float SqrDistanceToPatrol
	{
		// 0xbdbe4
		get
		{
			return (patrol_posion - base.transform.position).sqrMagnitude;
		}
	}

	public float SqrDistanceToBorn
	{
		// 0xbdca4
		get
		{
			return (born_posion - base.transform.position).sqrMagnitude;
		}
	}

	// 0xbac04
	protected override void Start()
	{
		nav_pather = GetComponent<ControllerNavPath>();
		Init();
	}

	// 0xbac5c
	protected override void Update()
	{
		if (Time.deltaTime != 0f && Time.timeScale != 0f)
		{
			Dologic(Time.deltaTime);
		}
	}

	// 0xbad08
	protected override void OnDestroy()
	{
		if (body_eff != null)
		{
			Object.Destroy(body_eff);
		}
		if (head_broken != null)
		{
			Object.Destroy(head_broken);
		}
	}

	// 0xbad6c
	public virtual void Init()
	{
		SHOW_STATE = EnemyState.Create(EnemyStateType.Show, this);
		IDLE_STATE = EnemyState.Create(EnemyStateType.Idle, this);
		PATROL_STATE = EnemyState.Create(EnemyStateType.Patrol, this);
		CATCHING_STATE = EnemyState.Create(EnemyStateType.Catching, this);
		SHOOT_STATE = EnemyState.Create(EnemyStateType.Shoot, this);
		PERCEIVE_STATE = EnemyState.Create(EnemyStateType.Perceive, this);
		RAIL_STATE = EnemyState.Create(EnemyStateType.Rail, this);
		INJURED_STATE = EnemyState.Create(EnemyStateType.Injured, this);
		DEAD_STATE = EnemyState.Create(EnemyStateType.Dead, this);
		AFTER_SHOOT_STATE = EnemyState.Create(EnemyStateType.AfterShoot, this);
		CHAISAW_INJURED_STATE = EnemyState.Create(EnemyStateType.ChaisawInjured, this);
		enemyState = IDLE_STATE;
		check_with_block = false;
		perceive_trans = base.transform.Find("Bip01/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Dummy_Head");
		if (perceive_trans == null)
		{
		}
		autio_controller = GetComponent<TAudioController>();
		born_posion = base.transform.position;
		patrol_posion = base.transform.position + base.transform.forward * 10f;
		StartCoroutine(ChangMotorSpeed());
	}

	// 0xbafb4
	public virtual void Dologic(float deltaTime)
	{
		if (enemyState != null)
		{
			enemyState.DoStateLogic(deltaTime);
			DetermineState();
		}
	}

	// 0xbb028
	public virtual void DetermineState()
	{
		if (enemyState.GetStateType() == EnemyStateType.Dead || enemyState.GetStateType() == EnemyStateType.Injured || enemyState.GetStateType() == EnemyStateType.Show || enemyState.GetStateType() == EnemyStateType.Perceive || enemyState.GetStateType() == EnemyStateType.Rail || enemyState.GetStateType() == EnemyStateType.Shoot || enemyState.GetStateType() == EnemyStateType.AfterShoot || enemyState.GetStateType() == EnemyStateType.ChaisawInjured || enemyState.GetStateType() == EnemyStateType.FatCook_Skill_Attack || enemyState.GetStateType() == EnemyStateType.FatCook_Combo || enemyState.GetStateType() == EnemyStateType.FatCook_Summon || enemyState.GetStateType() == EnemyStateType.NurseSkill || enemyState.GetStateType() == EnemyStateType.Haoke_Rush || enemyState.GetStateType() == EnemyStateType.Haoke_Summon || enemyState.GetStateType() == EnemyStateType.Haoke_Tank)
		{
			return;
		}
		if (is_railing)
		{
			SetState(RAIL_STATE);
		}
		else if (is_partol)
		{
			DeterminePatrolState();
		}
		else
		{
			DetermineNormalState();
		}
	}

	// 0xbb210
	public virtual void DeterminePatrolState()
	{
		CheckTargetPlayer();
		if (target_player == null)
		{
			SetState(IDLE_STATE);
		}
		else if (is_partol)
		{
			if (CouldEnterAttackState())
			{
				SetState(SHOOT_STATE);
			}
			else if (CouldEnterCatchState())
			{
				SetState(CATCHING_STATE);
			}
			else
			{
				SetState(PATROL_STATE);
			}
		}
	}

	// 0xbb2f8
	public virtual void DetermineNormalState()
	{
		CheckTargetPlayer();
		if (target_player == null)
		{
			SetState(IDLE_STATE);
		}
		else if (CouldEnterAttackState())
		{
			SetState(SHOOT_STATE);
		}
		else
		{
			SetState(CATCHING_STATE);
		}
	}

	// 0xbb3a4
	public virtual void FindTargetPlayer()
	{
		float num = 9999f;
		if (enemy_data.attack_priority == EnemyAttackPriority.Player)
		{
			foreach (PlayerController value in GameSceneController.Instance.Player_Set.Values)
			{
				if (Vector3.Distance(value.transform.position, base.transform.position) < num)
				{
					target_player = value;
					num = Vector3.Distance(target_player.transform.position, base.transform.position);
				}
			}
			if (target_player == null)
			{
				foreach (NPCController value2 in GameSceneController.Instance.NPC_Set.Values)
				{
					if (Vector3.Distance(value2.transform.position, base.transform.position) < num)
					{
						target_player = value2;
						num = Vector3.Distance(target_player.transform.position, base.transform.position);
					}
				}
			}
			SetTargetPlayer();
		}
		else if (enemy_data.attack_priority == EnemyAttackPriority.Hostage)
		{
			foreach (NPCController value3 in GameSceneController.Instance.NPC_Set.Values)
			{
				if (Vector3.Distance(value3.transform.position, base.transform.position) < num)
				{
					target_player = value3;
					num = Vector3.Distance(target_player.transform.position, base.transform.position);
				}
			}
			if (target_player == null)
			{
				foreach (PlayerController value4 in GameSceneController.Instance.Player_Set.Values)
				{
					if (Vector3.Distance(value4.transform.position, base.transform.position) < num)
					{
						target_player = value4;
						num = Vector3.Distance(target_player.transform.position, base.transform.position);
					}
				}
			}
			SetTargetPlayer();
		}
	}

	// 0xbbcc8
	public virtual void FindTargetPlayerWithoutBlock()
	{
		float num = 9999f;
		if (enemy_data.attack_priority == EnemyAttackPriority.Player)
		{
			foreach (PlayerController value in GameSceneController.Instance.Player_Set.Values)
			{
				if (Vector3.Distance(value.transform.position, base.transform.position) < num && !IsBlocked(value.transform))
				{
					target_player = value;
					num = Vector3.Distance(target_player.transform.position, base.transform.position);
				}
			}
			if (target_player == null)
			{
				foreach (NPCController value2 in GameSceneController.Instance.NPC_Set.Values)
				{
					if (Vector3.Distance(value2.transform.position, base.transform.position) < num && !IsBlocked(value2.transform))
					{
						target_player = value2;
						num = Vector3.Distance(target_player.transform.position, base.transform.position);
					}
				}
			}
			SetTargetPlayer();
		}
		else if (enemy_data.attack_priority == EnemyAttackPriority.Hostage)
		{
			foreach (NPCController value3 in GameSceneController.Instance.NPC_Set.Values)
			{
				if (Vector3.Distance(value3.transform.position, base.transform.position) < num && !IsBlocked(value3.transform))
				{
					target_player = value3;
					num = Vector3.Distance(target_player.transform.position, base.transform.position);
				}
			}
			if (target_player == null)
			{
				foreach (PlayerController value4 in GameSceneController.Instance.Player_Set.Values)
				{
					if (Vector3.Distance(value4.transform.position, base.transform.position) < num && !IsBlocked(value4.transform))
					{
						target_player = value4;
						num = Vector3.Distance(target_player.transform.position, base.transform.position);
					}
				}
			}
			SetTargetPlayer();
		}
	}

	// 0xbc670
	public virtual void CheckTargetPlayer()
	{
		if (hatred_set.Count == 0)
		{
			if (target_player == null && Time.time - check_target_time >= check_target_rate)
			{
				if (check_with_block)
				{
					FindTargetPlayerWithoutBlock();
				}
				else
				{
					FindTargetPlayer();
				}
				check_target_time = Time.time;
			}
		}
		else
		{
			if (!(Time.time - check_target_time >= check_target_rate))
			{
				return;
			}
			check_target_time = Time.time;
			ObjectController objectController = target_player;
			foreach (ObjectController key in hatred_set.Keys)
			{
				if (objectController == null)
				{
					objectController = key;
				}
				if (objectController != null && key != null && hatred_set[key] > hatred_set[objectController])
				{
					objectController = key;
				}
			}
			if (objectController != target_player)
			{
				target_player = objectController;
				SetTargetPlayer();
			}
		}
	}

	// 0xbc950
	public virtual void SetTargetPlayer()
	{
		if (!is_partol && target_player != null && nav_pather != null)
		{
			nav_pather.SetTarget(target_player.transform);
			if (!hatred_set.ContainsKey(target_player))
			{
				hatred_set.Add(target_player, 0f);
			}
		}
	}

	// 0xbca28
	public virtual void JustRushTo(bool status)
	{
		if (nav_pather != null)
		{
			nav_pather.just_rush_to = status;
		}
	}

	// 0xbca80
	public virtual void SetState(EnemyState state)
	{
		if (enemyState != null && enemyState.GetStateType() != state.GetStateType())
		{
			enemyState.OnExitState();
			enemyState = state;
			state.OnEnterState();
		}
	}

	// 0xbcb04
	public void SetStateWithType(EnemyStateType type)
	{
		switch (type)
		{
		case EnemyStateType.Idle:
			SetState(IDLE_STATE);
			break;
		case EnemyStateType.Patrol:
			SetState(PATROL_STATE);
			break;
		case EnemyStateType.Catching:
			SetState(CATCHING_STATE);
			break;
		case EnemyStateType.Shoot:
			SetState(SHOOT_STATE);
			break;
		case EnemyStateType.Injured:
			SetState(INJURED_STATE);
			break;
		case EnemyStateType.Dead:
			SetState(DEAD_STATE);
			break;
		}
	}

	// 0xbcbfc
	public virtual void SetEnemyData(EnemyData data)
	{
		enemy_data = data;
	}

	// 0xbcc38, 0x16f438
	[DebuggerHidden]
	public IEnumerator ChangMotorSpeed()
	{
		while (nav_pather == null)
		{
			yield return 1;
		}
		nav_pather.SetSpeed(enemy_data.move_speed);
	}

	// 0xbcd78
	public virtual bool CouldEnterAttackState()
	{
		return SqrDistanceFromPlayer <= enemy_data.attack_range * enemy_data.attack_range;
	}

	// 0xbcdec
	public virtual bool CouldEnterCatchState()
	{
		return SqrDistanceFromPlayer < enemy_data.view_range * enemy_data.view_range;
	}

	// 0xbce60
	public virtual void FireUpdate(float deltaTime)
	{
		if (target_player != null)
		{
			base.transform.LookAt(target_player.transform);
		}
		if (AnimationUtil.IsAnimationPlayedPercentage(base.gameObject, ANI_ATTACK, 0.9f))
		{
			SetState(AFTER_SHOOT_STATE);
		}
	}

	// 0xbcf1c
	public virtual void AfterFireUpdate(float deltaTime)
	{
		if (target_player != null)
		{
			base.transform.LookAt(target_player.transform);
		}
		if (!AnimationUtil.IsPlayingAnimation(base.gameObject, ANI_CUR_ATTACK))
		{
			SetState(IDLE_STATE);
		}
	}

	// 0xbcfbc
	public virtual void Fire()
	{
	}

	// 0xbcfe8
	public virtual void CheckHit()
	{
	}

	// 0xbd014
	public virtual void CheckHitAfter()
	{
	}

	// 0xbd040
	public override void OnHit(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		if (enemyState == SHOW_STATE || enemyState == DEAD_STATE)
		{
			return;
		}
		injured_time = Time.time;
		if (!hatred_set.ContainsKey(player))
		{
			hatred_set.Add(player, 0f);
		}
		Dictionary<ObjectController, float> dictionary = hatred_set;
		dictionary[player] = dictionary[player] + damage;
		OnHitSound(weapon);
		if (enemy_data.OnInjured(damage))
		{
			GameSceneController.Instance.UpdateEnemyDeathInfo(enemy_data.enemy_type, 1);
			OnDead(damage, weapon, player, hit_point, hit_normal);
			SetState(DEAD_STATE);
		}
		else
		{
			AnimationUtil.Stop(base.gameObject);
			AnimationUtil.PlayAnimate(base.gameObject, ANI_INJURED, WrapMode.ClampForever);
			SetState(INJURED_STATE);
		}
	}

	// 0xbd2a4
	public override void OnDead(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		if (player != null && player.GetComponent<PlayerController>() != null)
		{
			player.GetComponent<PlayerController>().AddExp(enemy_data.exp);
		}
		GameSceneController.Instance.LootCash(enemy_data.loot_cash);
		if (cur_rail != null)
		{
			cur_rail.RemoveEnemy(this);
		}
	}

	// 0xbd3d8
	public virtual bool FinishedInjuredCD()
	{
		return Time.time - injured_time >= GetComponent<Animation>()[ANI_INJURED].clip.length;
	}

	// 0xbd48c, 0x16f634
	[DebuggerHidden]
	public IEnumerator RemoveOnTime(float time)
	{
		yield return 1;
		GameSceneController.Instance.Enemy_Set.Remove(enemy_id);
		if (is_traped)
		{
			trap_controller.RemoveEnemy(this);
		}
		yield return new WaitForSeconds(time);
		Object.Destroy(base.gameObject);
	}

	// 0xbd4f8
	public virtual void EnterAttack()
	{
		Fire();
	}

	// 0xbd538
	public virtual void SetPathCatchState(bool status)
	{
		if (nav_pather != null && nav_pather.GetCatchingState() != status)
		{
			nav_pather.Catching(status);
		}
	}

	// 0xbd5b0
	public bool IsBlocked(Transform target)
	{
		return Physics.Raycast(base.transform.position, (target.position - base.transform.position).normalized, (target.position - base.transform.position).magnitude, (1 << PhysicsLayer.WALL) | (1 << PhysicsLayer.FLOOR) | (1 << PhysicsLayer.WALL_METAL) | (1 << PhysicsLayer.WALL_WOOD));
	}

	// 0xbd7bc
	public void CreateInjuredBloodEff(Vector3 pos, Vector3 normal)
	{
		Quaternion rotation = Quaternion.LookRotation(normal);
		ObjectPool component = GameSceneController.Instance.blood_pool.GetComponent<ObjectPool>();
		component.CreateObject(pos, rotation);
	}

	// 0xbd894
	public virtual void DoSpecialCatching(float deltaTime)
	{
	}

	// 0xbd8c4
	public virtual void OnAttackInterval()
	{
	}

	// 0xbd8f0
	public virtual bool FinishAttackAni()
	{
		if (AnimationUtil.IsPlayingAnimation(base.gameObject, ANI_ATTACK) && AnimationUtil.IsAnimationPlayedPercentage(base.gameObject, ANI_ATTACK, 0.85f))
		{
			return true;
		}
		return false;
	}

	// 0xbd974
	public virtual void StartRailing()
	{
		is_railing = true;
		SetState(RAIL_STATE);
	}

	// 0xbd9bc
	public virtual void EndRailing()
	{
		is_railing = false;
		SetState(IDLE_STATE);
	}

	// 0xbda04
	public virtual void DoPatrol(float deltaTime)
	{
		if (patrol_home)
		{
			if (SqrDistanceToBorn < 1.44f)
			{
				nav_pather.SetTargetPosition(patrol_posion);
				patrol_home = false;
			}
		}
		else if (SqrDistanceToPatrol < 1.44f)
		{
			nav_pather.SetTargetPosition(born_posion);
			patrol_home = true;
		}
		SetPathCatchState(true);
	}

	// 0xbdb38
	public virtual void EnterPatrol()
	{
		if (patrol_home)
		{
			nav_pather.SetTargetPosition(born_posion);
		}
		else
		{
			nav_pather.SetTargetPosition(patrol_posion);
		}
	}

	// 0xbdd64
	public virtual bool OnChaisawSpecialHit(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		if (enemyState == DEAD_STATE)
		{
			return false;
		}
		if (Random.Range(0, 100) <= chaisaw_skill_percent)
		{
			injured_time = Time.time;
			if (!hatred_set.ContainsKey(player))
			{
				hatred_set.Add(player, 0f);
			}
			Dictionary<ObjectController, float> dictionary = hatred_set;
			dictionary[player] = dictionary[player] + damage;
			enemy_data.OnInjured(damage);
			SetState(CHAISAW_INJURED_STATE);
			return true;
		}
		return false;
	}

	// 0xbdf08
	public virtual void OnChaisawInjuredResease(ObjectController player)
	{
		if (enemy_data.cur_hp <= 0f)
		{
			GameSceneController.Instance.UpdateEnemyDeathInfo(enemy_data.enemy_type, 1);
			OnChaisawSkillDead(player);
			SetState(DEAD_STATE);
		}
		else
		{
			SetState(IDLE_STATE);
		}
	}

	// 0xbdfd0
	public virtual void OnChaisawSkillDead(ObjectController player)
	{
		OnDead(0f, null, player, Vector3.up, Vector3.up);
		OnBodyCrashed();
		HeadBrokenCrash(base.transform.forward * 0.3f, base.transform.forward);
		BodyBrokenCrash();
		Object.Destroy(GetComponent<Collider>());
		StartCoroutine(RemoveOnTime(3f));
	}

	// 0xbe170
	public virtual void OnBodyCrashed()
	{
		if (autio_controller != null)
		{
			autio_controller.PlayAudio("BulletBustBody01");
		}
	}

	// 0xbe1d8
	public virtual void OnShowUnderGround()
	{
		if (autio_controller != null)
		{
			autio_controller.PlayAudio("BrokenRock01");
		}
	}

	// 0xbe240
	public virtual void OnHitSound(WeaponController weapon)
	{
		if (autio_controller != null)
		{
			if (weapon != null && (weapon.weapon_type == WeaponType.AssaultRifle || weapon.weapon_type == WeaponType.Pistol || weapon.weapon_type == WeaponType.ShotGun || weapon.weapon_type == WeaponType.MachineGun))
			{
				autio_controller.PlayAudio("BulletHitBody01");
			}
			else if (weapon != null && weapon.weapon_type == WeaponType.Baseball)
			{
				autio_controller.PlayAudio("BluntHitBody01");
			}
		}
	}

	// 0xbe328
	public virtual void AlwaysLookAtTarget()
	{
		if (target_player != null)
		{
			base.transform.LookAt(target_player.transform);
		}
	}

	// 0xbe398
	public virtual void HeadBrokenCrash(Vector3 hit_point, Vector3 hit_normal)
	{
		if (head_broken != null)
		{
			head_broken.SetActive(true);
			head_broken.transform.parent = null;
			head_broken.GetComponent<Rigidbody>().mass = 1f;
			head_broken.GetComponent<Rigidbody>().linearDamping = 1.5f;
			head_broken.GetComponent<Rigidbody>().angularDamping = 0f;
			head_broken.GetComponent<Rigidbody>().useGravity = true;
			head_broken.GetComponent<Rigidbody>().isKinematic = false;
			head_broken.GetComponent<Rigidbody>().AddForceAtPosition((-hit_normal + Vector3.up).normalized * 25f, hit_point, ForceMode.Impulse);
			AdditionalGravity additionalGravity = head_broken.AddComponent<AdditionalGravity>();
			additionalGravity.force_val = 100f;
		}
		if (head_ori != null)
		{
			head_ori.GetComponent<Renderer>().enabled = false;
		}
		if (neck_ori != null)
		{
			neck_ori.GetComponent<Renderer>().enabled = false;
		}
	}

	// 0xbe6bc
	public virtual bool RandomHeadBrokenCrash(Vector3 hit_point, Vector3 hit_normal)
	{
		bool flag = Random.Range(0, 100) > head_broken_percent;
		if (flag)
		{
			HeadBrokenCrash(hit_point, hit_normal);
		}
		return flag;
	}

	// 0xbe764
	public virtual void BodyBrokenCrash()
	{
		if (body_ori != null)
		{
			body_ori.GetComponent<Renderer>().enabled = false;
			body_eff = Object.Instantiate(body_eff_prefab) as GameObject;
			body_eff.transform.position = base.transform.position;
			body_eff.transform.rotation = base.transform.rotation;
			HideShadow();
		}
		else
		{
			UnityEngine.Debug.LogError("BodyBrokenCrash error!");
		}
	}

	// 0xbe8dc
	public virtual bool RandomBodyBrokenCrash()
	{
		bool flag = Random.Range(0, 100) > body_broken_percent;
		if (flag)
		{
			BodyBrokenCrash();
		}
		return flag;
	}

	// 0xbe93c
	public virtual void OnMissionOverDead(ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		if (enemyState != DEAD_STATE)
		{
			OnDead(enemy_data.hp_capacity, null, player, hit_point, hit_normal);
			SetState(DEAD_STATE);
		}
	}

	// 0xbea18
	public virtual void OnBossDead()
	{
		Transform parent = base.transform.Find("cg_view");
		Camera.main.transform.parent = parent;
		Camera.main.transform.localPosition = Vector3.zero;
		Camera.main.transform.localRotation = Quaternion.identity;
		GameSceneController.Instance.main_camera.camera_pause = true;
		Time.timeScale = 0.3f;
		GameSceneController.Instance.OnBossMissionOver();
	}

	// 0xbeb74
	public virtual void OnBossDeadHalf()
	{
		Time.timeScale = 1f;
	}

	// 0xbebc0
	public virtual void OnBossDeadEnd()
	{
		GameSceneController.Instance.main_camera.camera_pause = false;
		Camera.main.transform.parent = null;
		GameSceneController.Instance.HidePanels();
		GameSceneController.Instance.game_main_panel.Show();
	}

	// 0xbec74
	public void HideShadow()
	{
		Transform transform = base.transform.Find("shadow");
		if (transform != null)
		{
			transform.GetComponent<Renderer>().enabled = false;
		}
	}

	// 0xbecf8
	public void RemovePather()
	{
		if (nav_pather == null)
		{
			Object.Destroy(nav_pather);
		}
	}
}
