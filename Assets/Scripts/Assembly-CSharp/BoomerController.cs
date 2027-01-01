using CoMZ2;
using UnityEngine;

public class BoomerController : EnemyController
{
	// 0xb5eb4
	private string ani_run01 = "Forward01";

	private string ani_run02 = "Forward_SpeedUP01";

	protected float speed_up_ratio = 1f;

	// 0xb5f28
	public override void Init()
	{
		ANI_SHOW = "Show01";
		ANI_IDLE = "Forward01";
		ANI_ATTACK = "Explode01";
		ANI_INJURED = "Damage01";
		ANI_DEAD = "Death01";
		ANI_RUN = "Forward01";
		base.Init();
		speed_up_ratio = (float)enemy_data.config.Ex_conf["speedUpRatio"];
		RandomRunAnimation();
		head_ori = base.transform.Find("Zombie_Self_Destruction_Head_High").gameObject;
		if (head_ori == null)
		{
			Debug.LogError("head_ori not found!");
		}
		body_ori = base.transform.Find("Zombie_Self_Destruction_Body_High").gameObject;
		if (body_ori == null)
		{
			Debug.LogError("body_ori not founded!");
		}
		head_broken = base.transform.Find("Zombie_Self_Destruction_High_ HeadBreak").gameObject;
		if (head_broken == null)
		{
			Debug.LogError("head_broken not founded!");
		}
		head_broken.SetActive(false);
		body_eff_prefab = m_accessory[0];
		SetState(SHOW_STATE);
	}

	// 0xb61ac
	public override void CheckHit()
	{
		foreach (PlayerController value in GameSceneController.Instance.Player_Set.Values)
		{
			if ((value.centroid - centroid).sqrMagnitude < 4f && !GameSceneController.CheckBlockBetween(centroid, value.centroid))
			{
				value.OnHit(enemy_data.damage_val, null, this, value.centroid, Vector3.zero);
			}
		}
		foreach (NPCController value2 in GameSceneController.Instance.NPC_Set.Values)
		{
			if ((value2.centroid - centroid).sqrMagnitude < 4f && !GameSceneController.CheckBlockBetween(centroid, value2.centroid))
			{
				value2.OnHit(enemy_data.damage_val, null, this, value2.centroid, Vector3.zero);
			}
		}
		OnBoom();
		SetState(DEAD_STATE);
		ObjectPool component = GameSceneController.Instance.boom_m_pool.GetComponent<ObjectPool>();
		component.CreateObject(centroid, Quaternion.identity);
	}

	// 0xb67c4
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
		OnHitSound(weapon);
		if (enemy_data.OnInjured(damage))
		{
			GameSceneController.Instance.UpdateEnemyDeathInfo(enemy_data.enemy_type, 1);
			OnDead(damage, weapon, player, hit_point, hit_normal);
			SetState(DEAD_STATE);
		}
		else if (enemyState.GetStateType() != EnemyStateType.Shoot)
		{
			AnimationUtil.Stop(base.gameObject);
			AnimationUtil.PlayAnimate(base.gameObject, ANI_INJURED, WrapMode.ClampForever);
			SetState(INJURED_STATE);
		}
		CreateInjuredBloodEff(hit_point, hit_normal);
	}

	// 0xb6a6c
	public override void FireUpdate(float deltaTime)
	{
		if (target_player != null)
		{
			base.transform.LookAt(target_player.transform);
		}
		if (AnimationUtil.IsAnimationPlayedPercentage(base.gameObject, ANI_ATTACK, 0.95f))
		{
			CheckHit();
		}
	}

	// 0xb6b24
	public override void Fire()
	{
		ANI_CUR_ATTACK = ANI_ATTACK;
		AnimationUtil.CrossAnimate(base.gameObject, ANI_ATTACK, WrapMode.ClampForever);
	}

	// 0xb6b6c
	public override void OnDead(float damage, WeaponController weapon, ObjectController player, Vector3 hit_point, Vector3 hit_normal)
	{
		base.OnDead(damage, weapon, player, hit_point, hit_normal);
		RandomHeadBrokenCrash(hit_point, hit_normal);
		Object.Destroy(base.GetComponent<Collider>());
		StartCoroutine(RemoveOnTime(3f));
	}

	// 0xb6c98
	public void OnBoom()
	{
		Object.Destroy(base.GetComponent<Collider>());
		StartCoroutine(RemoveOnTime(0.1f));
	}

	// 0xb6d00
	public override bool FinishAttackAni()
	{
		return !AnimationUtil.IsPlayingAnimation(base.gameObject, ANI_ATTACK);
	}

	// 0xb6d54
	protected void RandomRunAnimation()
	{
		int num = Random.Range(0, 100) % 2;
		if (num == 0)
		{
			ANI_RUN = ani_run01;
		}
		else if (num == 1)
		{
			ANI_RUN = ani_run02;
			nav_pather.SetSpeed(enemy_data.move_speed * speed_up_ratio);
		}
	}
}
