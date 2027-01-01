using UnityEngine;

public class ShieldController : WeaponController
{
	// 0x12e1a8
	private string ani_shield_run = "Shield_UpperBody_Run01";

	private string ani_shield_stay = "Shidle_Idle01";

	// 0x12e204
	private void Awake()
	{
		weapon_type = WeaponType.Shield;
	}

	// 0x12e23c
	private void Start()
	{
	}

	// 0x12e268
	public override void Update()
	{
		base.Update();
	}

	// 0x12e29c
	public override void SetWeaponAni(GameObject player, Transform spine)
	{
		ANI_IDLE_RUN = ani_shield_stay;
		ANI_IDLE_SHOOT = ani_shield_stay;
		ANI_SHOOT = ani_shield_run;
		ANI_RELOAD = ani_shield_stay;
		ANI_SHIFT_WEAPON = "Shield_UpperBody_ShiftWeapon01";
		ANI_IDLE_DOWN = "Shidle_LowerBody_Idle01";
		ANI_SHOOT_DOWN = "Shidle_LowerBody_Idle01";
		ANI_RELOAD_DOWN = "Shidle_LowerBody_Idle01";
		player.GetComponent<Animation>()[ANI_IDLE_RUN].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_IDLE_SHOOT].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_SHOOT].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_RELOAD].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_SHIFT_WEAPON].AddMixingTransform(spine);
		render_obj = base.gameObject;
		base.SetWeaponAni(player, spine);
	}

	// 0x12e44c
	public override void SetShopWeaponAni(GameObject player, Transform spine)
	{
		render_obj = base.gameObject;
	}

	// 0x12e494
	public override void FireUpdate(PlayerController player, float deltaTime)
	{
		if (GameSceneController.Instance.main_camera != null)
		{
			GameSceneController.Instance.main_camera.ZoomOut(deltaTime);
		}
		Fire(player, deltaTime);
	}

	// 0x12e558
	public override void Fire(PlayerController player, float deltaTime)
	{
		if (player.MoveState == player.IDLE_STATE)
		{
			ANI_SHOOT = ani_shield_stay;
		}
		else
		{
			ANI_SHOOT = ani_shield_run;
		}
		if (!AnimationUtil.IsPlayingAnimation(player.gameObject, ANI_SHOOT))
		{
			AnimationUtil.CrossAnimate(player.gameObject, ANI_SHOOT, WrapMode.Loop);
		}
	}

	// 0x12e5e8
	private void OnDrawGizmos()
	{
		Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2, Screen.height / 2, 100f));
		Gizmos.color = Color.red;
		Gizmos.DrawRay(Camera.main.transform.position, vector - Camera.main.transform.position);
	}

	// 0x12e7a0
	public override void OnWeaponReload()
	{
	}

	// 0x12e7cc
	public float OnDefense(float damage)
	{
		float num = 0f;
		if (weapon_data.clip_bullet_count - (int)damage <= 0)
		{
			num = Mathf.Abs(weapon_data.clip_bullet_count - (int)damage);
			weapon_data.clip_bullet_count = 0;
			weapon_data.total_bullet_count = 0;
			Debug.Log(string.Concat("Shield break, damage:", damage, " val:", num));
		}
		else
		{
			weapon_data.clip_bullet_count -= (int)damage;
			weapon_data.total_bullet_count -= (int)damage;
			Debug.Log("Shield Defense, damage:" + damage);
		}
		GameSceneController.Instance.player_controller.UpdateWeaponUIShow();
		return num;
	}

	// 0x12ea44
	public bool EnableDefense()
	{
		return weapon_data.clip_bullet_count > 0;
	}
}
