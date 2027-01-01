using System.Collections.Generic;
using CoMZ2;
using UnityEngine;

public class HaokeController : EnemyController
{
	// 0xc0804
	private string ani_summon = "Attack03";

	private string ani_attack = "Attack01";

	private string ani_damage_run = "Damage01";

	private string ani_damage_big = "Damage02";

	public string ANI_RUSH_01 = "Attack02_a";

	public string ANI_RUSH_02 = "Attack02_b";

	public string ANI_RUSH_03 = "Attack02_c1";

	public string ANI_RUSH_04 = "Attack02_c2";

	public string ANI_TANK_01 = "Attack04_a";

	public string ANI_TANK_02 = "Attack04_b";

	public string ANI_TANK_03 = "Attack04_c1";

	public string ANI_TANK_04 = "Attack04_c2";

	protected Collider attackCollider_L;

	protected Collider attackCollider_R;

	protected Collider attackCollider_C;

	public EnemyState SKILL_RUSH_STATE;

	public EnemyState SKILL_SUMMON_STATE;

	public EnemyState SKILL_TANK_STATE;

	private float injured_val_state;

	private float injured_val_percent;

	private float summon_range = 10f;

	private float cur_summon_time;

	private float summon_interval_time = 6f;

	private float summon_dmg_ratio = 1f;

	public bool summon_enable = true;

	private float rush_speed_ratio = 5f;

	private float rush_range = 10f;

	private float cur_rush_time;

	private float rush_interval_time = 8f;

	private float rush_dmg_ratio = 1f;

	public bool rush_enable = true;

	private float tank_range = 10f;

	private float cur_tank_time;

	private float tank_interval_time = 10f;

	private float tank_dmg_ratio = 1f;

	public bool tank_enable;

	private Vector3 fire_target = Vector3.zero;

	private Vector3 rush_target = Vector3.zero;

	private Vector3 tank_target = Vector3.zero;

	private Transform left_hand;

	private GameObject summon_obj;

	private bool is_summon_ready;

	private HaokeRushTriger rush_triger;

	private HaokeRushTriger tank_triger;

	private GameObject eff_attack;

	private GameObject eff_rush_ready1;

	private GameObject eff_rush_ready2;

	private GameObject eff_rush;

	private GameObject eff_summon;

	private GameObject eff_tank;

	private GameObject eff_run;

	// 0xc0a94
	public override Vector3 centroid
	{
		get
		{
			return base.transform.position + Vector3.up * 1.6f;
		}
	}

	// 0xc0b5c
	public override void Init()
	{
		ANI_IDLE = "Idle01";
		ANI_ATTACK = "Attack01";
		ANI_INJURED = "Damage01";
		ANI_DEAD = "Death01";
		ANI_RUN = "Run01";
		ANI_SHOW = "Show02";
		base.Init();
		SKILL_RUSH_STATE = EnemyState.Create(EnemyStateType.Haoke_Rush, this);
		SKILL_SUMMON_STATE = EnemyState.Create(EnemyStateType.Haoke_Summon, this);
		SKILL_TANK_STATE = EnemyState.Create(EnemyStateType.Haoke_Tank, this);
		attackCollider_L = base.transform.Find("Dummy03/Dummy02/Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Dummy_Head_P/Bip01 Neck/Bip01 L Clavicle/Bip01 L UpperArm/Bip01 L Forearm/Bip01 L Hand").gameObject.GetComponent<Collider>();
		left_hand = attackCollider_L.gameObject.transform;
		rush_triger = attackCollider_L.GetComponent<HaokeRushTriger>();
		rush_triger.on_rushed = OnHaokeRushTarget;
		if (attackCollider_L == null)
		{
			Debug.LogError("attack_l collider not founded!");
		}
		attackCollider_R = base.transform.Find("Dummy03/Dummy02/Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Dummy_Head_P/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm/Bip01 R Hand").gameObject.GetComponent<Collider>();
		if (attackCollider_R == null)
		{
			Debug.LogError("attack_r collider not founded!");
		}
		attackCollider_C = base.transform.Find("Dummy01").gameObject.GetComponent<Collider>();
		tank_triger = attackCollider_C.GetComponent<HaokeRushTriger>();
		tank_triger.on_rushed = OnHaokeTankTarget;
		if (attackCollider_C == null)
		{
			Debug.LogError("attackCollider_C collider not founded!");
		}
		summon_range = (float)enemy_data.config.Ex_conf["summonRange"];
		summon_interval_time = (float)enemy_data.config.Ex_conf["summonCDTime"];
		summon_dmg_ratio = (float)enemy_data.config.Ex_conf["summonDmgRatio"];
		rush_speed_ratio = (float)enemy_data.config.Ex_conf["rushSpeedRatio"];
		rush_range = (float)enemy_data.config.Ex_conf["rushRange"];
		rush_interval_time = (float)enemy_data.config.Ex_conf["rushCDTime"];
		rush_dmg_ratio = (float)enemy_data.config.Ex_conf["rushDmgRatio"];
		tank_range = (float)enemy_data.config.Ex_conf["tankRange"];
		tank_interval_time = (float)enemy_data.config.Ex_conf["tankCDTime"];
		tank_dmg_ratio = (float)enemy_data.config.Ex_conf["tankDmgRatio"];
		injured_val_percent = (float)enemy_data.config.Ex_conf["injuredPercent"];
		GetComponent<Animation>()[ANI_TANK_02].speed = 2f;
		eff_attack = base.transform.Find("haoke_attack_01_01").gameObject;
		eff_attack.SetActive(false);
		eff_rush_ready1 = base.transform.Find("haoke_attack_02_a_01").gameObject;
		eff_rush_ready1.SetActive(false);
		eff_rush_ready2 = base.transform.Find("haoke_attack_02_a_02").gameObject;
		eff_rush_ready2.SetActive(false);
		eff_rush = base.transform.Find("haoke_attack_02_b/haoke_attack_02_b_01_01").gameObject;
		eff_rush.SetActive(false);
		eff_summon = base.transform.Find("haoke_attack_03").gameObject;
		eff_summon.SetActive(false);
		eff_tank = base.transform.Find("haoke_attack_04_a_01").gameObject;
		eff_tank.SetActive(false);
		eff_run = base.transform.Find("haoke_run").gameObject;
		eff_run.SetActive(false);
		SetState(SHOW_STATE);
	}

	// 0xc1580
	public override void CheckHit()
	{
		if (enemyState == SKILL_SUMMON_STATE)
		{
			summon_obj.transform.parent = null;
			Vector3 vector = fire_target - summon_obj.transform.position;
			float magnitude = vector.magnitude;
			float num = 12f;
			float num2 = magnitude / num;
			float num3 = (0f - 0.5f * Physics.gravity.y * num2 * num2) / num2;
			Vector3 vector2 = Vector3.up * num3 + vector.normalized * num;
			HaokeProjectile component = summon_obj.GetComponent<HaokeProjectile>();
			component.launch_dir = vector2;
			component.launch_speed = vector2;
			component.explode_radius = 2f;
			component.damage = enemy_data.damage_val * summon_dmg_ratio;
			component.object_controller = this;
			component.is_ready = true;
		}
		else
		{
			if (enemyState != SHOOT_STATE)
			{
				return;
			}
			foreach (PlayerController value in GameSceneController.Instance.Player_Set.Values)
			{
				Collider component2 = value.gameObject.GetComponent<Collider>();
				if (component2 != null && attackCollider_R.bounds.Intersects(component2.bounds))
				{
					value.OnHit(enemy_data.damage_val, null, this, value.centroid, Vector3.up);
				}
			}
			foreach (NPCController value2 in GameSceneController.Instance.NPC_Set.Values)
			{
				Collider component3 = value2.gameObject.GetComponent<Collider>();
				if (component3 != null && attackCollider_R.bounds.Intersects(component3.bounds))
				{
					value2.OnHit(enemy_data.damage_val, null, this, value2.centroid, Vector3.up);
				}
			}
		}
	}

	// 0xc1d30
	public void ResetInjureAni(Vector3 hit_point)
	{
	}

	// 0xc1d68
	public override void FireUpdate(float deltaTime)
	{
		if (AnimationUtil.IsPlayingAnimation(base.gameObject, ani_attack))
		{
			AlwaysLookAtTarget();
		}
		else if (AnimationUtil.IsPlayingAnimation(base.gameObject, ani_summon) && !is_summon_ready)
		{
			AlwaysLookAtTarget();
		}
		if (AnimationUtil.IsAnimationPlayedPercentage(base.gameObject, ANI_ATTACK, 1f))
		{
			is_summon_ready = false;
			SetState(AFTER_SHOOT_STATE);
		}
	}

	// 0xc1e48
	public override void Fire()
	{
		ANI_ATTACK = ani_attack;
		ANI_CUR_ATTACK = ani_attack;
		AnimationUtil.CrossAnimate(base.gameObject, ANI_ATTACK, WrapMode.ClampForever);
		PlayEffAttack();
	}

	// 0xc1ea0
	public override void EnterAttack()
	{
		Fire();
	}

	// 0xc1ee0
	public void EnterSummonAttack()
	{
		summon_enable = false;
		ANI_ATTACK = ani_summon;
		ANI_CUR_ATTACK = ani_summon;
		AnimationUtil.CrossAnimate(base.gameObject, ANI_ATTACK, WrapMode.ClampForever);
		PlayEffSummon();
	}

	// 0xc1f40
	public override void OnDead(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		base.OnDead(damage, weapon, player, hit_point, hit_normal);
		Object.Destroy(GetComponent<Collider>());
		StartCoroutine(RemoveOnTime(3f));
	}

	// 0xc2038
	protected override void OnDestroy()
	{
		base.OnDestroy();
		rush_triger.on_rushed = null;
		tank_triger.on_rushed = null;
	}

	// 0xc2084
	public override void Dologic(float deltaTime)
	{
		base.Dologic(deltaTime);
		if (!summon_enable)
		{
			cur_summon_time += deltaTime;
			if (cur_summon_time >= summon_interval_time)
			{
				cur_summon_time = 0f;
				summon_enable = true;
			}
		}
		if (!rush_enable)
		{
			cur_rush_time += deltaTime;
			if (cur_rush_time >= rush_interval_time)
			{
				cur_rush_time = 0f;
				rush_enable = true;
			}
		}
		if (!tank_enable)
		{
			cur_tank_time += deltaTime;
			if (cur_tank_time >= tank_interval_time)
			{
				cur_tank_time = 0f;
				tank_enable = true;
			}
		}
	}

	// 0xc2208
	public override void DetermineNormalState()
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
		else if (CouldEnterRushState())
		{
			SetState(SKILL_RUSH_STATE);
		}
		else if (CouldEnterSummonState())
		{
			SetState(SKILL_SUMMON_STATE);
		}
		else if (CouldEnterTankState())
		{
			SetState(SKILL_TANK_STATE);
		}
		else
		{
			SetState(CATCHING_STATE);
		}
		if (enemyState.GetStateType() == EnemyStateType.Catching)
		{
			eff_run.SetActive(true);
		}
		else
		{
			eff_run.SetActive(false);
		}
	}

	// 0xc2370
	public override void OnHit(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		if (enemyState == SHOW_STATE || enemyState == SKILL_TANK_STATE || enemyState == DEAD_STATE || GetComponent<Rigidbody>().useGravity)
		{
			return;
		}
		injured_time = Time.time;
		if (!hatred_set.ContainsKey(player))
		{
			hatred_set.Add(player, 0f);
		}
		Dictionary<ObjectController, float> dictionary = hatred_set;
		ObjectController key = player;
		dictionary[key] += damage;
		if (enemy_data.OnInjured(damage))
		{
			GameSceneController.Instance.UpdateEnemyDeathInfo(enemy_data.enemy_type, 1);
			OnDead(damage, weapon, player, hit_point, hit_normal);
			SetState(DEAD_STATE);
		}
		else
		{
			injured_val_state += damage;
			if (injured_val_state / enemy_data.hp_capacity >= injured_val_percent && enemyState.GetStateType() == EnemyStateType.Catching)
			{
				if (enemyState.GetStateType() != EnemyStateType.Injured)
				{
					int num = Random.Range(0, 100);
					if (num < 50)
					{
						ANI_INJURED = ani_damage_big;
					}
					else
					{
						ANI_INJURED = ani_damage_run;
					}
					if (!AnimationUtil.IsPlayingAnimation(base.gameObject, ANI_INJURED))
					{
						AnimationUtil.CrossAnimate(base.gameObject, ANI_INJURED, WrapMode.ClampForever);
					}
				}
				SetState(INJURED_STATE);
			}
		}
		CreateInjuredBloodEff(hit_point, hit_normal);
	}

	// 0xc26c8
	public bool CouldEnterSummonState()
	{
		if (summon_enable && base.SqrDistanceFromPlayer <= summon_range * summon_range && base.SqrDistanceFromPlayer > enemy_data.attack_range * enemy_data.attack_range && !GameSceneController.CheckBlockBetween(centroid, target_player.centroid))
		{
			return true;
		}
		return false;
	}

	// 0xc27d4
	public bool CouldEnterRushState()
	{
		if (rush_enable && base.SqrDistanceFromPlayer <= rush_range * rush_range && base.SqrDistanceFromPlayer > enemy_data.attack_range * enemy_data.attack_range && !GameSceneController.CheckBlockBetween(centroid, target_player.centroid))
		{
			return true;
		}
		return false;
	}

	// 0xc28e0
	public bool CouldEnterTankState()
	{
		if (tank_enable && base.SqrDistanceFromPlayer < tank_range * tank_range && base.SqrDistanceFromPlayer > enemy_data.attack_range * enemy_data.attack_range && !GameSceneController.CheckBlockBetween(centroid, target_player.centroid))
		{
			return true;
		}
		return false;
	}

	// 0xc29ec
	public void OnHaokeRushReady()
	{
		if (nav_pather != null)
		{
			rush_target = target_player.transform.position;
			nav_pather.SetTargetPosition(rush_target);
			nav_pather.SetSpeed(enemy_data.move_speed * rush_speed_ratio);
		}
		JustRushTo(true);
		SetPathCatchState(true);
		rush_triger.enable_triger = true;
	}

	// 0xc2b0c
	public void OnHaokeTankReady()
	{
		if (nav_pather != null)
		{
			OnStopJump();
			tank_target = target_player.transform.position;
			nav_pather.SetTargetPosition(tank_target);
			nav_pather.SetSpeed(enemy_data.move_speed * rush_speed_ratio);
		}
		JustRushTo(true);
		SetPathCatchState(true);
		tank_triger.enable_triger = true;
		PlayEffTank();
	}

	// 0xc2c3c
	public void OnHaokeTankStart()
	{
		if (nav_pather != null)
		{
			OnStartJump();
			GetComponent<Rigidbody>().AddForceAtPosition(Vector3.up * 10f, base.transform.position, ForceMode.VelocityChange);
		}
	}

	// 0xc2d24
	private void FixedUpdate()
	{
	}

	// 0xc2d50
	public void OnHaokeRushTarget(PlayerController player)
	{
		rush_triger.enable_triger = false;
		player.OnHit(enemy_data.damage_val * rush_dmg_ratio, null, this, player.centroid, Vector3.up);
	}

	// 0xc2e1c
	public void OnHaokeTankTarget(PlayerController player)
	{
		tank_triger.enable_triger = false;
		player.OnHit(enemy_data.damage_val * tank_dmg_ratio, null, this, player.centroid, Vector3.up);
	}

	// 0xc2ee8
	public void OnHaokeRushEnd()
	{
		if (nav_pather != null)
		{
			nav_pather.SetSpeed(enemy_data.move_speed);
		}
		JustRushTo(false);
		rush_triger.enable_triger = false;
		StopEffRush();
	}

	// 0xc2f78
	public void OnHaokeTankEnd()
	{
		if (nav_pather != null)
		{
			OnStopJump();
			nav_pather.SetSpeed(enemy_data.move_speed);
		}
		JustRushTo(false);
		tank_triger.enable_triger = false;
		StopEffTank();
	}

	// 0xc3010
	public void OnHaokeSummonReady()
	{
		summon_obj = Object.Instantiate(m_accessory[0], left_hand.transform.position, Quaternion.identity) as GameObject;
		summon_obj.transform.parent = left_hand;
		summon_obj.transform.localPosition = Vector3.zero;
		summon_obj.transform.localRotation = Quaternion.identity;
		fire_target = target_player.centroid;
		is_summon_ready = true;
	}

	// 0xc31dc
	public bool OnRushUpdate(float deltaTime)
	{
		return (rush_target - base.transform.position).sqrMagnitude < 1f;
	}

	// 0xc32c4
	public bool OnTankUpdate(float deltaTime)
	{
		return (tank_target - base.transform.position).sqrMagnitude < 1f;
	}

	// 0xc33ac
	public override void SetState(EnemyState state)
	{
		if (enemyState != null && enemyState.GetStateType() != state.GetStateType())
		{
			enemyState.OnExitState();
			enemyState = state;
			state.OnEnterState();
			injured_val_state = 0f;
		}
	}

	// 0xc3448
	public void OnStartJump()
	{
		nav_pather.StopNavMeshAgent();
		GetComponent<Rigidbody>().useGravity = true;
		GetComponent<Rigidbody>().isKinematic = false;
	}

	// 0xc34b4
	public void OnStopJump()
	{
		nav_pather.PlayNavMeshAgent();
		GetComponent<Rigidbody>().useGravity = false;
		GetComponent<Rigidbody>().isKinematic = true;
	}

	// 0xc3520
	public void OnTankSkillOver()
	{
		OnStartJump();
		SetPathCatchState(false);
		GetComponent<Rigidbody>().AddForceAtPosition(-base.transform.forward * 5f + Vector3.up * 7f, base.transform.position, ForceMode.VelocityChange);
		StopEffTank();
	}

	// 0xc3698
	public void PlayEffAttack()
	{
		eff_attack.SetActive(true);
		eff_attack.GetComponent<ParticleSystem>().Play();
		eff_attack.GetComponent<EffectAudioBehaviour>().PlayEffect();
	}

	// 0xc3720
	public void PlayEffRushReady()
	{
		eff_rush_ready1.SetActive(true);
		eff_rush_ready1.GetComponent<ParticleSystem>().Play();
		eff_rush_ready1.GetComponent<EffectAudioBehaviour>().PlayEffect();
		eff_rush_ready2.SetActive(true);
		eff_rush_ready2.GetComponent<ParticleSystem>().Play();
		eff_rush_ready2.GetComponent<EffectAudioBehaviour>().PlayEffect();
	}

	// 0xc3804
	public void PlayEffRush()
	{
		eff_rush.SetActive(true);
		eff_rush.GetComponent<ParticleSystem>().Play();
		eff_rush.GetComponent<EffectAudioBehaviour>().PlayEffect();
		Debug.Log("PlayEffRush");
	}

	// 0xc38a0
	public void StopEffRush()
	{
		eff_rush.GetComponent<ParticleSystem>().Stop();
		Invoke("CleanEffRush", 0.2f);
	}

	// 0xc3920
	public void PlayEffSummon()
	{
		eff_summon.SetActive(true);
		eff_summon.GetComponent<ParticleSystem>().Play();
		eff_summon.GetComponent<EffectAudioBehaviour>().PlayEffect();
	}

	// 0xc39a8
	public void StopEffSummon()
	{
		eff_summon.GetComponent<ParticleSystem>().Stop();
		eff_summon.SetActive(false);
	}

	// 0xc3a0c
	public void PlayEffTank()
	{
		eff_tank.SetActive(true);
		eff_tank.GetComponent<ParticleSystem>().Play();
		eff_tank.GetComponent<EffectAudioBehaviour>().PlayEffect();
	}

	// 0xc3a94
	public void StopEffTank()
	{
		eff_tank.GetComponent<ParticleSystem>().Stop();
		Invoke("CleanEffTank", 0.2f);
	}

	// 0xc3b14
	private void CleanEffRush()
	{
		eff_rush.GetComponent<ParticleSystem>().Clear();
		eff_rush.SetActive(false);
	}

	// 0xc3b78
	private void CleanEffTank()
	{
		eff_tank.GetComponent<ParticleSystem>().Clear();
		eff_tank.SetActive(false);
	}

	// 0xc3bdc
	public override bool OnChaisawSpecialHit(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		return false;
	}

	// 0xc3c48
	public override void OnChaisawInjuredResease(ObjectController player)
	{
	}

	// 0xc3c78
	public override void OnChaisawSkillDead(ObjectController player)
	{
	}
}
