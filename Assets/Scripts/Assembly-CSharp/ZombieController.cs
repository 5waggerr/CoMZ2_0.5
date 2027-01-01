using CoMZ2;
using UnityEngine;

public class ZombieController : EnemyController
{
	// 0xc4f80
	private string ani_run01 = "Forward01";

	private string ani_run02 = "Forward02";

	private string ani_run03 = "Forward03";

	private string ani_run04 = "Forward_speedup01";

	private string ani_run05 = "Forward_speedup02";

	private string ani_injure01 = "Damage01";

	private string ani_injure02 = "Damage02";

	private string ani_injure03 = "Damage03";

	private string ani_dead01 = "Death01";

	private string ani_dead02 = "Death02";

	private string ani_dead03 = "Death03";

	private string ani_dead04 = "Death04";

	private string ani_attack01 = "Attack01";

	private string ani_attack02 = "Attack02";

	private string ani_attack03 = "Attack03";

	private string ani_rail01 = "weilan01";

	private string ani_rail02 = "weilan02";

	protected Collider attackCollider;

	protected GameObject head_eff1;

	protected GameObject head_eff2;

	private float injured_ani_val = 0.1f;

	protected float speed_up_ratio = 1f;

	// 0xc5138
	public override void Init()
	{
		ANI_IDLE = "Idle01";
		ANI_ATTACK = "Attack01";
		ANI_INJURED = "Damage01";
		ANI_DEAD = "Death01";
		ANI_RAIL = "weilan01";
		ANI_PERCEIVE = "TurnRound01";
		base.Init();
		speed_up_ratio = (float)enemy_data.config.Ex_conf["speedUpRatio"];
		RandomRunAnimation();
		RandomRailAnimation();
		is_rail_enable = true;
		attackCollider = base.transform.Find("Bip01/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Dummy_Head/Bip01 Head").gameObject.GetComponent<Collider>();
		if (attackCollider == null)
		{
			Debug.LogError("attack collider not founded!");
		}
		head_ori = base.transform.Find("Zombie_New_Head_High").gameObject;
		if (head_ori == null)
		{
			Debug.LogError("head_ori not founded!");
		}
		neck_ori = base.transform.Find("Zombie_New_Neck_High").gameObject;
		if (neck_ori == null)
		{
			Debug.LogError("neck_ori not founded!");
		}
		body_ori = base.transform.Find("Zombie_New_Body_High").gameObject;
		if (body_ori == null)
		{
			Debug.LogError("body_ori not founded!");
		}
		head_broken = base.transform.Find("Zombie_New_Head_Break_High").gameObject;
		if (head_broken == null)
		{
			Debug.LogError("head_broken not founded!");
		}
		head_broken.SetActive(false);
		body_eff_prefab = m_accessory[0];
		SetState(SHOW_STATE);
	}

	// 0xc5490
	protected void RandomRunAnimation()
	{
		int num = Random.Range(0, 100) % 5;
		if (num == 0)
		{
			ANI_RUN = ani_run01;
		}
		else if (num == 1)
		{
			ANI_RUN = ani_run02;
		}
		else if (num == 2)
		{
			ANI_RUN = ani_run03;
		}
		else if (num == 3)
		{
			ANI_RUN = ani_run04;
			nav_pather.SetSpeed(enemy_data.move_speed * speed_up_ratio);
		}
		else if (num == 4)
		{
			ANI_RUN = ani_run05;
			nav_pather.SetSpeed(enemy_data.move_speed * speed_up_ratio);
		}
	}

	// 0xc559c
	protected void RandomRailAnimation()
	{
		int num = Random.Range(0, 100) % 2;
		if (num == 0)
		{
			ANI_RAIL = ani_rail01;
		}
		else if (num == 1)
		{
			ANI_RAIL = ani_rail02;
		}
	}

	// 0xc5600
	protected void RandomAttackAnimation()
	{
		int num = Random.Range(0, 100) % 3;
		if (num == 0)
		{
			ANI_ATTACK = ani_attack01;
		}
		else if (num == 1)
		{
			ANI_ATTACK = ani_attack02;
		}
		else if (num == 2)
		{
			ANI_ATTACK = ani_attack03;
		}
	}

	// 0xc5678
	public override void CheckHit()
	{
		foreach (PlayerController value in GameSceneController.Instance.Player_Set.Values)
		{
			Collider component = value.gameObject.GetComponent<Collider>();
			if (component != null && attackCollider.bounds.Intersects(component.bounds))
			{
				value.OnHit(enemy_data.damage_val, null, this, value.centroid, Vector3.up);
			}
		}
		foreach (NPCController value2 in GameSceneController.Instance.NPC_Set.Values)
		{
			Collider component2 = value2.gameObject.GetComponent<Collider>();
			if (component2 != null && attackCollider.bounds.Intersects(component2.bounds))
			{
				value2.OnHit(enemy_data.damage_val, null, this, value2.centroid, Vector3.up);
			}
		}
	}

	// 0xc5b38
	public override void OnHit(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		if (enemyState.GetStateType() != EnemyStateType.Injured)
		{
			ResetInjureAni(hit_point);
		}
		base.OnHit(damage, weapon, player, hit_point, hit_normal);
		CreateInjuredBloodEff(hit_point, hit_normal);
	}

	// 0xc5c4c
	public void ResetInjureAni(Vector3 hit_point)
	{
		Vector3 vector = base.transform.InverseTransformPoint(hit_point);
		if (vector.x > injured_ani_val)
		{
			ANI_INJURED = ani_injure02;
		}
		else if (vector.x < 0f - injured_ani_val)
		{
			ANI_INJURED = ani_injure01;
		}
		else
		{
			ANI_INJURED = ani_injure03;
		}
	}

	// 0xc5d34
	public override void Fire()
	{
		RandomAttackAnimation();
		ANI_CUR_ATTACK = ANI_ATTACK;
		AnimationUtil.CrossAnimate(base.gameObject, ANI_ATTACK, WrapMode.ClampForever);
	}

	// 0xc5d84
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
}
