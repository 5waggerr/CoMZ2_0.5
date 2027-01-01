using System.Collections.Generic;
using CoMZ2;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
	public enum FireReady
	{
		None = 0,
		Readying = 1,
		Finished = 2
	}

	public WeaponType weapon_type;

	public WeaponData weapon_data;

	public List<GameObject> Accessory;

	// 0x134598
	protected float fire_interval = 9999f;

	// 0x134598
	protected string ANI_SHIFT_WEAPON = "AK_UpperBody_Run01";

	// 0x134598
	protected string ANI_IDLE_RUN = "AK_UpperBody_Run01";

	// 0x134598
	protected string ANI_IDLE_SHOOT = "AK_UpperBody_Idle01";

	// 0x134598
	protected string ANI_SHOOT = "AK_UpperBody_Shooting01";

	// 0x134598
	protected string ANI_RELOAD = "AK_UpperBody_Reload01";

	// 0x134598
	protected string ANI_DEATH = "Death01";

	// 0x134598
	protected string ANI_INJURED = "A_UP_Idle01";

	// 0x134598
	protected string ANI_FIRE_READY = "AK_UpperBody_Shooting01";

	// 0x134598
	protected string ANI_IDLE_DOWN = "LowerBody_Idle01";

	// 0x134598
	protected string ANI_SHOOT_DOWN = "LowerBody_Idle01";

	// 0x134598
	protected string ANI_RELOAD_DOWN = "LowerBody_Idle01";

	// 0x134598
	protected string ANI_SWITCH_DOWN = "LowerBody_Idle01";

	protected GameObject render_obj;

	// 0x134598
	public Vector3 ori_pos = Vector3.zero;

	protected FireReady ready_fire;

	// 0x134598
	protected float ready_fire_time = 0.2f;

	protected float cur_ready_fire_time;

	public bool switch_ready_fire;

	// 0x134598
	protected float combo_fire_rate_ratio = 1f;

	public float ComboRateRatio
	{
		// 0x134728
		get
		{
			return combo_fire_rate_ratio;
		}
		// 0x134768
		set
		{
			combo_fire_rate_ratio = value;
		}
	}

	public float FireRate
	{
		// 0x1347ac
		get
		{
			return weapon_data.frequency_val / combo_fire_rate_ratio;
		}
	}

	// 0x1347fc
	private void Awake()
	{
		weapon_type = WeaponType.NoGun;
		render_obj = base.gameObject;
	}

	// 0x13483c
	private void Start()
	{
	}

	// 0x134868
	public virtual void Update()
	{
		fire_interval += Time.deltaTime;
	}

	// 0x1348c4
	public virtual void Reset(Transform trans)
	{
		base.transform.position = trans.position + ori_pos;
		base.transform.parent = trans;
		base.transform.localRotation = Quaternion.identity;
		GunOff();
	}

	// 0x1349dc
	public virtual void OnWeaponEquip()
	{
	}

	// 0x134a08
	public virtual void UpdateWeaponFrame()
	{
		GameSceneController.Instance.UpdateWeaponFrame("Gameui_" + weapon_data.weapon_name);
	}

	// 0x134a80
	public virtual void ResetFireInterval()
	{
		fire_interval = 9999f;
	}

	// 0x134ac8
	public virtual void SetWeaponData(WeaponData data)
	{
		weapon_data = data;
		data.ResetData();
		weapon_data.Reload();
	}

	// 0x134b1c
	public virtual void SetWeaponAni(GameObject player, Transform spine)
	{
		player.GetComponent<Animation>()[ANI_IDLE_DOWN].layer = -1;
		player.GetComponent<Animation>()[ANI_SHOOT_DOWN].layer = -1;
		player.GetComponent<Animation>()[ANI_RELOAD_DOWN].layer = -1;
		player.GetComponent<Animation>()[ANI_SWITCH_DOWN].layer = -1;
	}

	// 0x134c10
	public virtual void SetShopWeaponAni(GameObject player, Transform spine)
	{
	}

	// 0x134c44
	public virtual void FireUpdate(PlayerController player, float deltaTime)
	{
		if (CouldMakeNextShoot())
		{
			Fire(player, deltaTime);
		}
		else
		{
			player.FireLight(false, deltaTime);
		}
	}

	// 0x134ce0
	public virtual bool CouldMakeNextShoot()
	{
		return fire_interval >= weapon_data.frequency_val / combo_fire_rate_ratio;
	}

	// 0x134d58
	public virtual void Fire(PlayerController player, float deltaTime)
	{
		fire_interval = 0f;
		player.FireLight(true, deltaTime);
	}

	// 0x134dcc
	public virtual void StopFire(PlayerController player)
	{
	}

	// 0x134dfc
	public virtual void GunOn()
	{
		render_obj.GetComponent<Renderer>().enabled = true;
		OnWeaponEquip();
	}

	// 0x134e58
	public virtual void GunOff()
	{
		render_obj.GetComponent<Renderer>().enabled = false;
	}

	// 0x134ea8
	public virtual void CheckHit(ObjectController controller)
	{
	}

	// 0x134ed8
	public virtual string GetFireStateAnimation(PlayerStateType run_type, PlayerStateType fire_type)
	{
		string result = string.Empty;
		switch (fire_type)
		{
		case PlayerStateType.IdleShoot:
			result = ((run_type != PlayerStateType.Run) ? ANI_IDLE_SHOOT : ANI_IDLE_RUN);
			break;
		case PlayerStateType.Shoot:
			result = ANI_SHOOT;
			break;
		case PlayerStateType.Reload:
			result = ANI_RELOAD;
			break;
		case PlayerStateType.GotHit:
			result = ANI_INJURED;
			break;
		case PlayerStateType.Dead:
			result = ANI_DEATH;
			break;
		case PlayerStateType.SwitchWeapon:
			result = ANI_SHIFT_WEAPON;
			break;
		}
		return result;
	}

	// 0x134f90
	public virtual string GetMoveIdleAnimation(PlayerStateType fire_type)
	{
		string empty = string.Empty;
		switch (fire_type)
		{
		case PlayerStateType.IdleShoot:
			return ANI_IDLE_DOWN;
		case PlayerStateType.Shoot:
			return ANI_SHOOT_DOWN;
		case PlayerStateType.AfterShoot:
			return ANI_IDLE_DOWN;
		case PlayerStateType.Reload:
			return ANI_RELOAD_DOWN;
		case PlayerStateType.SwitchWeapon:
			return ANI_SWITCH_DOWN;
		default:
			return ANI_IDLE_DOWN;
		}
	}

	// 0x135030
	public virtual bool HaveBullets()
	{
		return weapon_data.clip_bullet_count > 0;
	}

	// 0x13507c
	public virtual float GetDamageValWithAvatar(PlayerController player, AvatarData avatar)
	{
		return (weapon_data.damage_val + avatar.damage_val * weapon_data.frequency_val) * player.ComboDamageRatio;
	}

	// 0x135108
	public virtual void OnWeaponReload()
	{
	}

	// 0x135134
	public virtual void ResetFireAniSpeed(GameObject player)
	{
		if (weapon_data.frequency_val / combo_fire_rate_ratio < player.GetComponent<Animation>()[ANI_SHOOT].length)
		{
			player.GetComponent<Animation>()[ANI_SHOOT].speed = player.GetComponent<Animation>()[ANI_SHOOT].length / (weapon_data.frequency_val / combo_fire_rate_ratio) * 1f;
		}
	}

	// 0x13528c
	public virtual void ResetReloadAniSpeed(GameObject player)
	{
		if (player.GetComponent<PlayerController>() != null)
		{
			player.GetComponent<Animation>()[ANI_RELOAD].speed = player.GetComponent<PlayerController>().avatar_data.reload_speed_val;
		}
	}

	// 0x13535c
	public string GetShopIdleAni()
	{
		return ANI_IDLE_SHOOT;
	}

	// 0x135390
	public void ResetWeaponFireReadyState()
	{
		ready_fire = FireReady.None;
		cur_ready_fire_time = 0f;
	}

	// 0x1353e0
	public virtual bool OnReadyFire(PlayerController player, float deltaTime)
	{
		if (ready_fire == FireReady.None)
		{
			AnimationUtil.CrossAnimate(player.gameObject, ANI_FIRE_READY, WrapMode.ClampForever, ready_fire_time);
			cur_ready_fire_time = 0f;
			ready_fire = FireReady.Readying;
			return false;
		}
		if (ready_fire == FireReady.Readying)
		{
			cur_ready_fire_time += deltaTime;
			if (cur_ready_fire_time < ready_fire_time)
			{
				return false;
			}
			ready_fire = FireReady.Finished;
		}
		return true;
	}

	// 0x1354d4
	public virtual void OnEnterAfterFire(PlayerController player)
	{
	}

	// 0x135504
	public virtual float GetAfterFireTime()
	{
		return weapon_data.config.afterFireTime;
	}

	// 0x13554c
	public virtual bool FinishFireAni(PlayerController player)
	{
		if (AnimationUtil.IsPlayingAnimation(player.gameObject, ANI_SHOOT) && !AnimationUtil.AnimationEnds(player.gameObject, ANI_SHOOT))
		{
			return false;
		}
		return true;
	}

	// 0x1355c8
	public virtual void OnFireRelease(PlayerController player)
	{
	}

	// 0x1355f8
	public virtual GameObject WeaponBulletItem()
	{
		return null;
	}
}
