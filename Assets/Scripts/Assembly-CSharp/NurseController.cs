using CoMZ2;
using UnityEngine;

public class NurseController : EnemyController
{
	// 0xc3ca8
	private string ani_run01 = "Forward01";

	private string ani_run02 = "Forward02";

	private string ani_injure01 = "Damage01";

	private string ani_injure02 = "Damage02";

	private string ani_injure03 = "Damage03";

	private string ani_dead01 = "Death01";

	private string ani_dead02 = "Death02";

	private string ani_dead03 = "Death03";

	private string ani_dead04 = "Death04";

	public string ani_skill01 = "Attack02_01";

	public string ani_skill02 = "Attack02_02";

	public string ani_skill03 = "Attack02_03";

	private string ani_attack00 = "Attack00";

	private string ani_attack01 = "Attack01";

	public EnemyState NURSE_SKILL_STATE;

	protected GameObject head_eff;

	protected Transform mouth_trans;

	protected GameObject Saliva_Eff;

	private float injured_ani_val = 0.1f;

	private Vector3 fire_target = Vector3.zero;

	private bool is_firing;

	// 0xc3e30
	public override void Init()
	{
		ANI_IDLE = "Idle01";
		ANI_ATTACK = "Attack01";
		ANI_INJURED = "Damage01";
		ANI_DEAD = "Death01";
		RandomRunAnimation();
		base.Init();
		NURSE_SKILL_STATE = EnemyState.Create(EnemyStateType.NurseSkill, this);
		head_ori = transform.Find("Zombie_Nurse_Head_High").gameObject;
		if (head_ori == null)
		{
			Debug.LogError("head_ori not found!");
		}
		neck_ori = transform.Find("Zombie_Nurse_Neck_High").gameObject;
		if (neck_ori == null)
		{
			Debug.LogError("neck_ori not founded!");
		}
		mouth_trans = transform.Find("Bip01/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Dummy_Head/Bip01 Head/Bip01 Jaw/Mouth02");
		if (mouth_trans == null)
		{
			Debug.LogError("mouth_trans not found!");
		}
		body_ori = transform.Find("Zombie_Nurse_Body_High").gameObject;
		if (body_ori == null)
		{
			Debug.LogError("body_ori not founded!");
		}
		head_broken = transform.Find("Zombie_Nurse_Break").gameObject;
		if (head_broken == null)
		{
			Debug.LogError("head_broken not founded!");
		}
		head_broken.SetActive(false);
		body_eff_prefab = m_accessory[3];
		Saliva_Eff = Object.Instantiate(m_accessory[2], mouth_trans.transform.position, Quaternion.identity) as GameObject;
		Saliva_Eff.transform.parent = mouth_trans;
		Saliva_Eff.transform.localPosition = Vector3.zero;
		Saliva_Eff.GetComponent<ParticleSystem>().Stop();
		SetState(SHOW_STATE);
	}

	// 0xc4204
	protected void RandomRunAnimation()
	{
		int num = Random.Range(0, 10);
		if (num < 5)
		{
			ANI_RUN = ani_run01;
		}
		else
		{
			ANI_RUN = ani_run02;
		}
	}

	// 0xc4258
	public override void CheckHit()
	{
		Vector3 vector = fire_target - mouth_trans.position;
		float magnitude = vector.magnitude;
		float num = 12f;
		float num2 = magnitude / num;
		float num3 = (0f - 0.5f * Physics.gravity.y * num2 * num2) / num2;
		Vector3 vector2 = Vector3.up * num3 + vector.normalized * num;
		GameObject gameObject = Object.Instantiate(m_accessory[1], mouth_trans.position, Quaternion.LookRotation(vector2)) as GameObject;
		ProjectileController component = gameObject.GetComponent<ProjectileController>();
		component.launch_dir = vector2;
		component.launch_speed = vector2;
		component.explode_radius = 2f;
		component.damage = enemy_data.damage_val;
		component.object_controller = this;
		Saliva_Eff.GetComponent<ParticleSystem>().Play();
		Saliva_Eff.GetComponent<EffectAudioBehaviour>().PlayEffect();
	}

	// 0xc4618
	public override void CheckHitAfter()
	{
		is_firing = false;
	}

	// 0xc4650
	public void ResetInjureAni(Vector3 hit_point)
	{
		Vector3 vector = transform.InverseTransformPoint(hit_point);
		if (vector.x > injured_ani_val)
		{
			ANI_INJURED = ani_injure01;
		}
		else if (vector.x < 0f - injured_ani_val)
		{
			ANI_INJURED = ani_injure03;
		}
		else
		{
			ANI_INJURED = ani_injure02;
		}
	}

	// 0xc4738
	public override void OnHit(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		if (enemyState.GetStateType() != EnemyStateType.Injured)
		{
			ResetInjureAni(hit_point);
		}
		base.OnHit(damage, weapon, player, hit_point, hit_normal);
		CreateInjuredBloodEff(hit_point, hit_normal);
	}

	// 0xc484c
	public override void FireUpdate(float deltaTime)
	{
		if (target_player != null && !is_firing)
		{
			Quaternion to = Quaternion.LookRotation(target_player.transform.position - transform.position, Vector3.up);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, to, deltaTime * 180f);
		}
		if (AnimationUtil.IsAnimationPlayedPercentage(gameObject, ANI_ATTACK, 0.9f))
		{
			SetState(AFTER_SHOOT_STATE);
		}
	}

	// 0xc4a58
	public override void Fire()
	{
		if (target_player != null)
		{
			transform.LookAt(target_player.transform);
		}
		is_firing = true;
		RandomAttackAnimation();
		ANI_CUR_ATTACK = ANI_ATTACK;
		AnimationUtil.CrossAnimate(gameObject, ANI_ATTACK, WrapMode.ClampForever);
		fire_target = target_player.centroid;
	}

	// 0xc4b28
	public override bool CouldEnterAttackState()
	{
		if (base.CouldEnterAttackState())
		{
			return !GameSceneController.CheckBlockBetween(centroid, target_player.centroid);
		}
		return false;
	}

	// 0xc4bd8
	public override void OnDead(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		base.OnDead(damage, weapon, player, hit_point, hit_normal);
		int num = Random.Range(0, 100) % 4;
		if (num == 0)
		{
			ANI_DEAD = ani_dead01;
		}
		else if (num == 1)
		{
			ANI_DEAD = ani_dead02;
		}
		else if (num == 2)
		{
			ANI_DEAD = ani_dead03;
		}
		else if (num == 3)
		{
			ANI_DEAD = ani_dead04;
		}
		if (RandomHeadBrokenCrash(hit_point, hit_normal))
		{
			RandomBodyBrokenCrash();
		}
		Object.Destroy(GetComponent<Collider>());
		StartCoroutine(RemoveOnTime(3f));
	}

	// 0xc4d80
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (head_eff != null)
		{
			Object.Destroy(head_eff);
		}
	}

	// 0xc4dd0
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
			if (num < 80)
			{
				SetState(SHOOT_STATE);
			}
			else
			{
				SetState(NURSE_SKILL_STATE);
			}
		}
		else
		{
			SetState(CATCHING_STATE);
		}
	}

	// 0xc4ea8
	public void DoSkillAttack(float deltaTime)
	{
		if (target_player != null)
		{
			transform.LookAt(target_player.transform);
		}
	}

	// 0xc4f1c
	protected void RandomAttackAnimation()
	{
		int num = Random.Range(0, 100) % 2;
		if (num == 0)
		{
			ANI_ATTACK = ani_attack00;
		}
		else if (num == 1)
		{
			ANI_ATTACK = ani_attack01;
		}
	}
}
