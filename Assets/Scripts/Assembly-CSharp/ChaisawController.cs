using UnityEngine;

public class ChaisawController : WeaponController
{
	// 0x11ce34
	protected string ani_shoot1 = "Electric_saw_UpperBody_Attack01";

	protected string ani_shoot2 = "Electric_saw_UpperBody_Attack02";

	protected string ani_shoot1_down = "Electric_saw_LowerBody_Attack01";

	protected string ani_shoot2_down = "Electric_saw_LowerBody_Attack02";

	protected GameObject chaisaw_blood;

	// 0x11ceb8
	private void Awake()
	{
		weapon_type = WeaponType.Saw;
		chaisaw_blood = transform.Find("ChainsawBlood").gameObject;
		chaisaw_blood.SetActive(false);
	}

	// 0x11cf34
	private void Start()
	{
		AnimationUtil.PlayAnimate(gameObject, "cycle", WrapMode.Loop);
	}

	// 0x11cf80
	public override void Update()
	{
		base.Update();
	}

	// 0x11cfb4
	public override void Reset(Transform trans)
	{
		transform.position = trans.position + ori_pos;
		transform.parent = trans;
		transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		GunOff();
	}

	// 0x11d120
	public override void SetWeaponAni(GameObject player, Transform spine)
	{
		ANI_IDLE_RUN = "Electric_saw_UpperBody_Run01";
		ANI_IDLE_SHOOT = "Electric_saw_UpperBody_Idle01";
		ANI_SHOOT = "Electric_saw_UpperBody_Attack02";
		ANI_RELOAD = "AK_UpperBody_Reload01";
		ANI_SHIFT_WEAPON = "Electric_saw_UpperBody_ShiftWeapon01";
		ANI_IDLE_DOWN = "Electric_saw_LowerBody_Idle01";
		ANI_SHOOT_DOWN = "Electric_saw_LowerBody_Attack01";
		ANI_SWITCH_DOWN = "Electric_saw_LowerBody_ShiftWeapon01";
		player.GetComponent<Animation>()[ANI_IDLE_RUN].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_IDLE_SHOOT].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_SHOOT].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_RELOAD].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_SHIFT_WEAPON].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ani_shoot1].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ani_shoot2].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ani_shoot1_down].layer = -1;
		player.GetComponent<Animation>()[ani_shoot2_down].layer = -1;
		if (weapon_data.weapon_name == "Chainsaw")
		{
			render_obj = transform.Find("Saw_Root").gameObject;
		}
		else
		{
			render_obj = gameObject;
		}
		ResetFireAniSpeed(player);
		base.SetWeaponAni(player, spine);
	}

	// 0x11d434
	public override void SetShopWeaponAni(GameObject player, Transform spine)
	{
		if (weapon_data.weapon_name == "Chainsaw")
		{
			render_obj = transform.Find("Saw_Root").gameObject;
		}
		else
		{
			render_obj = gameObject;
		}
	}

	// 0x11d4d4
	public override void FireUpdate(PlayerController player, float deltaTime)
	{
		if (GameSceneController.Instance.main_camera != null)
		{
			GameSceneController.Instance.main_camera.ZoomOut(deltaTime);
		}
		if (weapon_data.EnableFire())
		{
			if (!AnimationUtil.IsPlayingAnimation(player.gameObject, player.GetFireStateAnimation(player.MoveState, player.FireState)) || AnimationUtil.AnimationEnds(player.gameObject, player.GetFireStateAnimation(player.MoveState, player.FireState)))
			{
				RandomAttackAnimation();
				player.GetMoveIdleAnimation(player.FireState);
				AnimationUtil.CrossAnimate(player.gameObject, player.GetFireStateAnimation(player.MoveState, player.FireState), WrapMode.Once);
			}
		}
	}

	// 0x11d660
	public void RandomAttackAnimation()
	{
		if (ANI_SHOOT == ani_shoot1)
		{
			ANI_SHOOT = ani_shoot2;
			ANI_SHOOT_DOWN = ani_shoot2_down;
		}
		else
		{
			ANI_SHOOT = ani_shoot1;
			ANI_SHOOT_DOWN = ani_shoot1_down;
		}
	}

	// 0x11d6c4
	public override void ResetFireAniSpeed(GameObject player)
	{
		if (weapon_data.frequency_val / combo_fire_rate_ratio < player.GetComponent<Animation>()[ani_shoot1].length)
		{
			player.GetComponent<Animation>()[ani_shoot1].speed = player.GetComponent<Animation>()[ani_shoot1].length / (weapon_data.frequency_val / combo_fire_rate_ratio) * 1f;
		}
		if (weapon_data.frequency_val / combo_fire_rate_ratio < player.GetComponent<Animation>()[ani_shoot2].length)
		{
			player.GetComponent<Animation>()[ani_shoot2].speed = player.GetComponent<Animation>()[ani_shoot2].length / (weapon_data.frequency_val / combo_fire_rate_ratio) * 1f;
		}
	}

	// 0x11d944
	public override void CheckHit(ObjectController controller)
	{
		PlayerController playerController = controller as PlayerController;
		playerController.chaisaw_target_enemy = null;
		bool flag = false;
		Vector3 hit_normal = Vector3.down;
		foreach (EnemyController value in GameSceneController.Instance.Enemy_Set.Values)
		{
			Collider collider = value.gameObject.GetComponent<Collider>();
			if (collider != null && GetComponent<Collider>().bounds.Intersects(collider.bounds))
			{
				hit_normal = playerController.centroid - value.centroid;
				if (value.OnChaisawSpecialHit(GetDamageValWithAvatar(playerController, playerController.avatar_data), this, controller, value.centroid, hit_normal))
				{
					flag = true;
					playerController.chaisaw_target_enemy = value;
					break;
				}
				flag = true;
				value.OnHit(GetDamageValWithAvatar(playerController, playerController.avatar_data), this, controller, value.centroid, hit_normal);
			}
		}
		foreach (GameObject item in GameSceneController.Instance.wood_box_list)
		{
			WoodBoxController component = item.GetComponent<WoodBoxController>();
			Collider collider2 = component.GetComponent<Collider>();
			if (component != null && collider2 != null && GetComponent<Collider>().bounds.Intersects(collider2.bounds))
			{
				flag = true;
				component.OnHit(GetDamageValWithAvatar(playerController, playerController.avatar_data), this, controller, component.centroid, Vector3.up);
			}
		}
		if (flag)
		{
			weapon_data.OnFire();
			playerController.AddComboValue(weapon_data.config.combo_base);
			if (playerController.chaisaw_target_enemy != null)
			{
				EnableChaisawBlood(true);
				playerController.SetFireState(playerController.CHAISAW_SKILL_STATE);
				Ray ray = new Ray(playerController.chaisaw_pos.position, Vector3.down);
				float num = 10000f;
				RaycastHit hitInfo;
				if (Physics.Raycast(ray, out hitInfo, 100f, (1 << PhysicsLayer.FLOOR) | (1 << PhysicsLayer.WALL) | (1 << PhysicsLayer.WALL_METAL) | (1 << PhysicsLayer.WALL_WOOD)))
				{
					num = hitInfo.point.y;
					playerController.chaisaw_target_enemy.transform.position = new Vector3(playerController.chaisaw_pos.position.x, num + 0.1f, playerController.chaisaw_pos.position.z);
					playerController.chaisaw_target_enemy.transform.LookAt(playerController.transform);
				}
			}
		}
	}

	// 0x11e398
	public void EnableChaisawBlood(bool status)
	{
		chaisaw_blood.SetActive(status);
	}
}
