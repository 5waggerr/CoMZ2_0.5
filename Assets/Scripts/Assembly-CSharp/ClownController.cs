using CoMZ2;
using UnityEngine;

public class ClownController : EnemyController
{
	// 0xb6fc0
	private string ani_attack01 = "Attack01";

	private string ani_attack02 = "Attack02";

	private string ani_injure01 = "damage01";

	private string ani_injure02 = "damage02";

	private string ani_injure03 = "damage03";

	private string ani_dead01 = "Death01";

	private string ani_dead02 = "Death02";

	private string ani_dead03 = "Death03";

	private string ani_dead04 = "Death04";

	private float injured_ani_val = 0.1f;

	protected Collider attackCollider;

	protected Transform mouth_trans;

	private float special_attack_range = 5f;

	private float damageRatio = 1f;

	private bool is_enter_special_attack;

	private Vector3 fire_target = Vector3.zero;

	private bool is_firing;

	// 0xb7114
	public override void Init()
	{
		ANI_IDLE = "Walk01";
		ANI_ATTACK = "Attack02";
		ANI_INJURED = ani_injure01;
		ANI_DEAD = "Death01";
		ANI_RUN = "Walk01";
		ANI_CHAISAW_INJURED = "damage_OT01";
		base.Init();
		attackCollider = transform.Find("Bip01/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 Head").gameObject.GetComponent<Collider>();
		if (attackCollider == null)
		{
			Debug.LogError("attack collider not founded!");
		}
		mouth_trans = transform.Find("Bip01/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm");
		if (mouth_trans == null)
		{
			Debug.LogError("mouth_trans not found!");
		}
		head_ori = transform.Find("Zombie_Clown_Head_High").gameObject;
		if (head_ori == null)
		{
			Debug.LogError("head_ori not found!");
		}
		neck_ori = transform.Find("Zombie_Clown_Neck_High").gameObject;
		if (neck_ori == null)
		{
			Debug.LogError("neck_ori not founded!");
		}
		body_ori = transform.Find("Zombie_Clown_Body_High").gameObject;
		if (body_ori == null)
		{
			Debug.LogError("body_ori not founded!");
		}
		head_broken = transform.Find("Zombie_Clown_Head_Break_High").gameObject;
		if (head_broken == null)
		{
			Debug.LogError("head_broken not founded!");
		}
		head_broken.SetActive(false);
		body_eff_prefab = m_accessory[1];
		special_attack_range = (float)enemy_data.config.Ex_conf["specailAttackRange"];
		damageRatio = (float)enemy_data.config.Ex_conf["damageRatio"];
		SetState(SHOW_STATE);
	}

	// 0xb7504
	public override void CheckHit()
	{
		if (AnimationUtil.IsPlayingAnimation(gameObject, ani_attack01))
		{
			foreach (PlayerController value in GameSceneController.Instance.Player_Set.Values)
			{
				Collider component = value.gameObject.GetComponent<Collider>();
				if (component != null && attackCollider.bounds.Intersects(component.bounds))
				{
					value.OnHit(enemy_data.damage_val, null, this, value.centroid, Vector3.zero);
				}
			}
			foreach (NPCController value2 in GameSceneController.Instance.NPC_Set.Values)
			{
				Collider component2 = value2.gameObject.GetComponent<Collider>();
				if (component2 != null && attackCollider.bounds.Intersects(component2.bounds))
				{
					value2.OnHit(enemy_data.damage_val, null, this, value2.centroid, Vector3.zero);
				}
			}
		}
		else if (AnimationUtil.IsPlayingAnimation(gameObject, ani_attack02))
		{
			float num = 0f;
			Vector3 vector = fire_target - mouth_trans.transform.position;
			float magnitude = vector.magnitude;
			float num2 = 12f;
			float num3 = magnitude / num2;
			float num4 = (num - 0.5f * Physics.gravity.y * num3 * num3) / num3;
			Vector3 vector2 = Vector3.up * num4 + vector.normalized * num2;
			GameObject gameObject = Object.Instantiate(m_accessory[0], mouth_trans.transform.position, transform.rotation) as GameObject;
			ProjectileController component3 = gameObject.GetComponent<ProjectileController>();
			component3.launch_dir = vector2;
			component3.launch_speed = vector2;
			component3.explode_radius = 2f;
			component3.damage = enemy_data.damage_val * damageRatio;
			component3.object_controller = this;
		}
	}

	// 0xb7d74
	public override void OnHit(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		if (enemyState.GetStateType() != EnemyStateType.Injured)
		{
			ResetInjureAni(hit_point);
		}
		base.OnHit(damage, weapon, player, hit_point, hit_normal);
		CreateInjuredBloodEff(hit_point, hit_normal);
	}

	// 0xb7e88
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

	// 0xb7f70
	public override void FireUpdate(float deltaTime)
	{
		if (AnimationUtil.IsPlayingAnimation(gameObject, ani_attack01))
		{
			if (target_player != null)
			{
				transform.LookAt(target_player.transform);
			}
		}
		else if (AnimationUtil.IsPlayingAnimation(gameObject, ani_attack02) && target_player != null && !is_firing)
		{
			Quaternion to = Quaternion.LookRotation(target_player.transform.position - transform.position, Vector3.up);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, to, 360f * deltaTime);
		}
		if (AnimationUtil.IsAnimationPlayedPercentage(gameObject, ANI_ATTACK, 0.9f))
		{
			SetState(AFTER_SHOOT_STATE);
		}
	}

	// 0xb81f4
	public override void Fire()
	{
		ANI_CUR_ATTACK = ANI_ATTACK;
		AnimationUtil.CrossAnimate(gameObject, ANI_ATTACK, WrapMode.ClampForever);
		is_firing = true;
		if (target_player != null)
		{
			transform.LookAt(target_player.transform);
		}
		fire_target = target_player.centroid;
	}

	// 0xb82bc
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

	// 0xb8464
	public override void DetermineNormalState()
	{
		CheckTargetPlayer();
		if (target_player == null)
		{
			SetState(IDLE_STATE);
		}
		else if (!is_enter_special_attack)
		{
			if (CouldEnterAttackState())
			{
				ANI_ATTACK = ani_attack01;
				SetState(SHOOT_STATE);
				is_enter_special_attack = true;
			}
			else
			{
				SetState(CATCHING_STATE);
				is_enter_special_attack = false;
			}
		}
		else if (CouldEnterAttackState())
		{
			ANI_ATTACK = ani_attack01;
			SetState(SHOOT_STATE);
		}
		else if (CouldEnterSpecialAttackState())
		{
			ANI_ATTACK = ani_attack02;
			SetState(SHOOT_STATE);
		}
		else
		{
			SetState(CATCHING_STATE);
			is_enter_special_attack = false;
		}
	}

	// 0xb85bc
	public bool CouldEnterSpecialAttackState()
	{
		return SqrDistanceFromPlayer < special_attack_range * special_attack_range;
	}

	// 0xb8628
	public override void CheckHitAfter()
	{
		is_firing = false;
	}
}
