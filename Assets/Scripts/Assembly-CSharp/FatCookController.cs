using CoMZ2;
using UnityEngine;

public class FatCookController : EnemyController
{
	// 0xbed48
	private string ani_injure00 = "FatDamage";

	private string ani_injure01 = "Damage01";

	private string ani_injure02 = "Damage02";

	private string ani_injure03 = "Damage03";

	private float injured_ani_val = 0.1f;

	public string ANI_SKILL_ATTACK = "SkillAttack01";

	public string ANI_SKILL_FOCUS = "Skill01_01";

	public string ANI_SKILL_COMBO = "Skill01_02";

	public string ANI_SKILL_COMBO_END = "Skill01_03";

	public string ANI_SKILL_REST = "Skill01_04";

	public string ANI_SKILL_SUMMON = "Skill02";

	protected Collider attackCollider;

	public EnemyState SKILL_ATTACK_STATE;

	public EnemyState SKILL_ATTACK_COMBO_STATE;

	public EnemyState SKILL_SUMMON_STATE;

	private float injured_val_state;

	private float injured_val_percent;

	private float damage_ratio_skill_attack = 1f;

	private float damage_ratio_combo = 1f;

	private Transform spine;

	private float cur_summon_time;

	private float summon_interval_time = 10f;

	public bool summon_enable;

	private GameObject eff_ring;

	private GameObject eff_combo1;

	private GameObject eff_combo2;

	private GameObject eff_summon;

	// 0xbeea4
	public override Vector3 centroid
	{
		get
		{
			return transform.position + Vector3.up * 1.6f;
		}
	}

	// 0xbef6c
	public override void Init()
	{
		ANI_IDLE = "Idle01";
		ANI_ATTACK = "Attack01";
		ANI_INJURED = "Damage01";
		ANI_DEAD = "Death01";
		ANI_RUN = "Run01";
		base.Init();
		SKILL_ATTACK_STATE = EnemyState.Create(EnemyStateType.FatCook_Skill_Attack, this);
		SKILL_ATTACK_COMBO_STATE = EnemyState.Create(EnemyStateType.FatCook_Combo, this);
		SKILL_SUMMON_STATE = EnemyState.Create(EnemyStateType.FatCook_Summon, this);
		attackCollider = transform.Find("Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm/Bip01 R Hand/Bip01 Prop1").gameObject.GetComponent<Collider>();
		if (attackCollider == null)
		{
			Debug.LogError("attack collider not founded!");
		}
		spine = transform.Find("Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Dummy Head00");
		if (spine == null)
		{
			Debug.LogError("fatcook spine not founded!");
		}
		(SKILL_ATTACK_COMBO_STATE as FatCookComboState).combo_time = (float)enemy_data.config.Ex_conf["comboAttackTime"];
		(SKILL_ATTACK_COMBO_STATE as FatCookComboState).combo_rest_time = (float)enemy_data.config.Ex_conf["comboRestTime"];
		summon_interval_time = (float)enemy_data.config.Ex_conf["summonCDTime"];
		injured_val_percent = (float)enemy_data.config.Ex_conf["injuredPercent"];
		damage_ratio_skill_attack = (float)enemy_data.config.Ex_conf["damageRatioSkillAttack"];
		damage_ratio_combo = (float)enemy_data.config.Ex_conf["damageRatioCombo"];
		GetComponent<Animation>()[ani_injure00].layer = 1;
		GetComponent<Animation>()[ani_injure00].AddMixingTransform(spine);
		eff_ring = transform.Find("fatcook_skill01_ring_01").gameObject;
		eff_ring.GetComponent<ParticleSystem>().Stop();
		eff_combo1 = transform.Find("light_01").gameObject;
		eff_combo1.SetActive(false);
		eff_combo2 = transform.Find("light_04").gameObject;
		eff_combo2.SetActive(false);
		eff_summon = transform.Find("fatcook_skill02_04").gameObject;
		eff_summon.SetActive(false);
		SetState(SHOW_STATE);
	}

	// 0xbf584
	public override void CheckHit()
	{
		if (enemyState == SKILL_SUMMON_STATE)
		{
			GameSceneController.Instance.FatCookSummon();
			return;
		}
		float damage = enemy_data.damage_val;
		if (enemyState == SKILL_ATTACK_STATE)
		{
			damage *= damage_ratio_skill_attack;
		}
		else if (enemyState == SKILL_ATTACK_COMBO_STATE)
		{
			damage *= damage_ratio_combo;
		}
		foreach (PlayerController value in GameSceneController.Instance.Player_Set.Values)
		{
			Collider collider = value.gameObject.GetComponent<Collider>();
			if (collider != null && attackCollider.bounds.Intersects(collider.bounds))
			{
				value.OnHit(damage, null, this, value.centroid, Vector3.up);
			}
		}
		foreach (NPCController value2 in GameSceneController.Instance.NPC_Set.Values)
		{
			Collider collider2 = value2.gameObject.GetComponent<Collider>();
			if (collider2 != null && attackCollider.bounds.Intersects(collider2.bounds))
			{
				value2.OnHit(damage, null, this, value2.centroid, Vector3.up);
			}
		}
	}

	// 0xbfae0
	public void ResetInjureAni(Vector3 hit_point)
	{
		Vector3 vector = transform.InverseTransformPoint(hit_point);
		if (vector.x > injured_ani_val)
		{
			ANI_INJURED = ani_injure02;
		}
		else if (vector.x < -injured_ani_val)
		{
			ANI_INJURED = ani_injure01;
		}
		else
		{
			ANI_INJURED = ani_injure03;
		}
	}

	// 0xbfbc8
	public override void Fire()
	{
		ANI_CUR_ATTACK = ANI_ATTACK;
		AnimationUtil.CrossAnimate(gameObject, ANI_ATTACK, WrapMode.ClampForever);
	}

	// 0xbfc10
	public override void EnterAttack()
	{
		Fire();
	}

	// 0xbfc50
	public override void OnDead(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		base.OnDead(damage, weapon, player, hit_point, hit_normal);
		Object.Destroy(GetComponent<Collider>());
		StartCoroutine(RemoveOnTime(3f));
	}

	// 0xbfd48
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
	}

	// 0xbfdfc
	public override void DetermineNormalState()
	{
		CheckTargetPlayer();
		if (target_player == null)
		{
			SetState(IDLE_STATE);
		}
		else if (CouldEnterAttackState())
		{
			int num = Random.Range(0, 100);
			if (enemy_data.cur_hp / enemy_data.hp_capacity < 0.5f)
			{
				if (num < 20)
				{
					SetState(SKILL_ATTACK_STATE);
				}
				else if (num < 50)
				{
					SetState(SHOOT_STATE);
				}
				else
				{
					SetState(SKILL_ATTACK_COMBO_STATE);
				}
			}
			else if (num < 70)
			{
				SetState(SHOOT_STATE);
			}
			else
			{
				SetState(SKILL_ATTACK_STATE);
			}
		}
		else if (CouldEnterSummonState())
		{
			SetState(SKILL_SUMMON_STATE);
		}
		else
		{
			SetState(CATCHING_STATE);
		}
	}

	// 0xbff90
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
		hatred_set[player] += damage;
		if (enemy_data.OnInjured(damage))
		{
			GameSceneController.Instance.UpdateEnemyDeathInfo(enemy_data.enemy_type, 1);
			OnDead(damage, weapon, player, hit_point, hit_normal);
			SetState(DEAD_STATE);
		}
		else if (enemyState.GetStateType() == SKILL_ATTACK_STATE.GetStateType())
		{
			injured_val_state += damage;
			if (injured_val_state / enemy_data.hp_capacity >= injured_val_percent)
			{
				Debug.Log("Fat Cook Enter Injured State!!");
				if (enemyState.GetStateType() != EnemyStateType.Injured)
				{
					ANI_INJURED = ani_injure01;
					if (!AnimationUtil.IsPlayingAnimation(gameObject, ANI_INJURED))
					{
						AnimationUtil.CrossAnimate(gameObject, ANI_INJURED, WrapMode.ClampForever);
					}
				}
				SetState(INJURED_STATE);
			}
		}
		else if (enemyState.GetStateType() == CATCHING_STATE.GetStateType())
		{
			ANI_INJURED = ani_injure00;
			AnimationUtil.Stop(gameObject, ani_injure00);
			AnimationUtil.PlayAnimate(gameObject, ani_injure00, WrapMode.Once);
		}
		CreateInjuredBloodEff(hit_point, hit_normal);
	}

	// 0xc0318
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

	// 0xc03b4
	public bool CouldEnterSummonState()
	{
		if (summon_enable && base.SqrDistanceFromPlayer < 100f)
		{
			return true;
		}
		return false;
	}

	// 0xc042c
	public void PlayEffRing()
	{
		eff_ring.SetActive(true);
		eff_ring.GetComponent<ParticleSystem>().Play();
	}

	// 0xc0490
	public void PlayEffCombo1()
	{
		eff_combo1.SetActive(true);
		AnimationUtil.PlayAnimate(eff_combo1, "light_01", WrapMode.Once);
		Invoke("StopEffCombo1", eff_combo1.GetComponent<Animation>()["light_01"].length);
	}

	// 0xc055c
	public void StopEffCombo1()
	{
		eff_combo1.SetActive(false);
	}

	// 0xc05a0
	public void PlayEffCombo2()
	{
		eff_combo2.SetActive(true);
		AnimationUtil.PlayAnimate(eff_combo2, "light_04", WrapMode.Once);
		Invoke("StopEffCombo2", eff_combo2.GetComponent<Animation>()["light_04"].length);
	}

	// 0xc066c
	public void StopEffCombo2()
	{
		eff_combo2.SetActive(false);
	}

	// 0xc06b0
	public void PlayEffSummon()
	{
		eff_summon.SetActive(true);
		eff_summon.GetComponent<ParticleSystem>().Play();
		eff_summon.GetComponent<EffectAudioBehaviour>().PlayEffect();
	}

	// 0xc0738
	public override bool OnChaisawSpecialHit(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		return false;
	}

	// 0xc07a4
	public override void OnChaisawInjuredResease(ObjectController player)
	{
	}

	// 0xc07d4
	public override void OnChaisawSkillDead(ObjectController player)
	{
	}
}
