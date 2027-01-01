using UnityEngine;

public class RPGController : WeaponController
{
	protected Transform fire_ori;

	// 0x12cea0
	protected string ani_interval = string.Empty;

	protected bool fireable;

	protected GameObject projectile;

	public GameObject fire_line_obj;

	public GameObject fire_smoke_obj;

	private float explode_radius;

	// 0x12ceec
	private void Awake()
	{
		weapon_type = WeaponType.RocketLauncher;
		projectile = base.transform.Find("Projectile_RPG").gameObject;
		if (projectile == null)
		{
			Debug.LogError("weapon:" + weapon_type + " can't find Projectile_RPG!");
		}
	}

	// 0x12cfc0
	private void Start()
	{
		fire_ori = base.transform.Find("fire_ori");
		if (fire_ori == null)
		{
			Debug.LogError("weapon:" + weapon_type + " can't find fire_ori!");
		}
		fire_line_obj = Object.Instantiate(Accessory[1]) as GameObject;
		fire_line_obj.transform.parent = fire_ori;
		fire_line_obj.transform.localPosition = Vector3.zero;
		fire_line_obj.transform.localRotation = Quaternion.identity;
		fire_line_obj.GetComponent<ParticleSystem>().Stop();
		fire_smoke_obj = Object.Instantiate(Accessory[2]) as GameObject;
		fire_smoke_obj.GetComponent<ParticleSystem>().Stop();
		explode_radius = (float)weapon_data.config.Ex_conf["explodeRange"];
	}

	// 0x12d290
	public override void Update()
	{
		base.Update();
	}

	// 0x12d2c4
	public override void ResetFireInterval()
	{
		fire_interval = 9999f;
		projectile.GetComponent<Renderer>().enabled = render_obj.GetComponent<Renderer>().enabled;
	}

	// 0x12d34c
	public override void SetWeaponAni(GameObject player, Transform spine)
	{
		if (weapon_data.weapon_name == "RPG")
		{
			ANI_IDLE_RUN = "RPG_UpperBody_Run01";
			ANI_IDLE_SHOOT = "RPG_UpperBody_Idle01";
			ANI_SHOOT = "RPG_UpperBody_Shooting01";
			ANI_RELOAD = "RPG_UpperBody_Reload01";
			ANI_SHIFT_WEAPON = "RPG_UpperBody_Shiftweapon01";
			ANI_IDLE_DOWN = "RPG_LowerBody_Idle01";
			ANI_SHOOT_DOWN = "RPG_LowerBody_Shooting01";
			ANI_RELOAD_DOWN = "RPG_LowerBody_Reload01";
		}
		player.GetComponent<Animation>()[ANI_IDLE_RUN].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_IDLE_SHOOT].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_SHOOT].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_RELOAD].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_SHIFT_WEAPON].AddMixingTransform(spine);
		ResetReloadAniSpeed(player);
		ResetFireAniSpeed(player);
		render_obj = base.gameObject;
		base.SetWeaponAni(player, spine);
	}

	// 0x12d578
	public override void SetShopWeaponAni(GameObject player, Transform spine)
	{
		render_obj = base.gameObject;
	}

	// 0x12d5c0
	public override void FireUpdate(PlayerController player, float deltaTime)
	{
		if (GameSceneController.Instance.main_camera != null)
		{
			GameSceneController.Instance.main_camera.ZoomIn(deltaTime);
		}
		base.FireUpdate(player, deltaTime);
	}

	// 0x12d678
	public override void Fire(PlayerController player, float deltaTime)
	{
		if (weapon_data.EnableFire())
		{
			base.Fire(player, deltaTime);
			fireable = true;
			AnimationUtil.Stop(player.gameObject, player.GetFireStateAnimation(player.MoveState, player.FireState));
			AnimationUtil.PlayAnimate(player.gameObject, player.GetFireStateAnimation(player.MoveState, player.FireState), WrapMode.ClampForever);
			if (player.avatar_data.avatar_type == AvatarType.Cowboy)
			{
				AnimationUtil.Stop(player.CowboyCap);
				AnimationUtil.PlayAnimate(player.CowboyCap, "RPG_Shooting01", WrapMode.Once);
			}
		}
	}

	// 0x12d79c
	public override void CheckHit(ObjectController controller)
	{
		if (!fireable)
		{
			return;
		}
		fireable = false;
		weapon_data.OnFire();
		projectile.GetComponent<Renderer>().enabled = false;
		fire_line_obj.GetComponent<ParticleSystem>().Stop();
		fire_smoke_obj.transform.position = base.transform.position;
		fire_smoke_obj.transform.rotation = base.transform.rotation;
		fire_smoke_obj.GetComponent<ParticleSystem>().Stop();
		fire_smoke_obj.GetComponent<ParticleSystem>().Play();
		GameSceneController.Instance.SightBead.Stretch(weapon_data.config.recoil);
		Vector3 sightScreenPos = GameSceneController.Instance.GetSightScreenPos();
		Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(sightScreenPos.x, sightScreenPos.y, 100f));
		RaycastHit hitInfo;
		if (Physics.Raycast(Camera.main.transform.position, (vector - Camera.main.transform.position).normalized, out hitInfo, 100f, (1 << PhysicsLayer.ENEMY) | (1 << PhysicsLayer.NPC) | (1 << PhysicsLayer.WALL) | (1 << PhysicsLayer.FLOOR) | (1 << PhysicsLayer.DYNAMIC_SCENE) | (1 << PhysicsLayer.ANIMATION_SCENE) | (1 << PhysicsLayer.WALL_METAL) | (1 << PhysicsLayer.WALL_WOOD) | (1 << PhysicsLayer.WOOD_BOX)))
		{
			vector = hitInfo.point;
		}
		Vector3 normalized = (vector - fire_ori.position).normalized;
		GameObject gameObject = Object.Instantiate(Accessory[0], base.transform.position, Quaternion.LookRotation(normalized)) as GameObject;
		RPGProjectile component = gameObject.GetComponent<RPGProjectile>();
		component.launch_dir = normalized;
		component.fly_speed = 30f;
		component.explode_radius = explode_radius;
		component.life = 3f;
		component.damage = weapon_data.damage_val;
		component.object_controller = controller;
		component.weapon_controller = this;
	}

	// 0x12dec4
	private void OnDrawGizmos()
	{
		Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2, Screen.height / 2, 100f));
		Gizmos.color = Color.red;
		Gizmos.DrawRay(Camera.main.transform.position, vector - Camera.main.transform.position);
	}

	// 0x12e07c
	public override void GunOn()
	{
		base.GunOn();
		if (HaveBullets())
		{
			projectile.GetComponent<Renderer>().enabled = true;
		}
		else
		{
			projectile.GetComponent<Renderer>().enabled = false;
		}
	}

	// 0x12e10c
	public override void GunOff()
	{
		base.GunOff();
		projectile.GetComponent<Renderer>().enabled = false;
	}

	// 0x12e164
	public override GameObject WeaponBulletItem()
	{
		return Accessory[3];
	}
}
