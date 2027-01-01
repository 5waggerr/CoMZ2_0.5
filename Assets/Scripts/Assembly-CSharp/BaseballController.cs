using UnityEngine;

public class BaseballController : WeaponController
{
	private PlayerController m_player;

	private bool fire_consume;

	// 0x11c4e0
	private void Awake()
	{
		weapon_type = WeaponType.Baseball;
	}

	// 0x11c518
	private void Start()
	{
	}

	// 0x11c544
	public override void Update()
	{
		base.Update();
	}

	// 0x11c578
	public override void Reset(Transform trans)
	{
		base.transform.position = trans.position + ori_pos;
		base.transform.parent = trans;
		GunOff();
	}

	// 0x11c650
	public override void SetWeaponAni(GameObject player, Transform spine)
	{
		ANI_IDLE_RUN = "Baseball_bat_UpperBody_Idle01";
		ANI_IDLE_SHOOT = "Baseball_bat_UpperBody_Idle01";
		ANI_SHOOT = "Baseball_bat_UpperBody_Attack01";
		ANI_RELOAD = "Baseball_bat_UpperBody_Idle01";
		ANI_SHIFT_WEAPON = "Baseball_bat_UpperBody_ShiftWeapon01";
		ANI_IDLE_DOWN = "Baseball_bat_LowerBody_Idle01";
		ANI_SHOOT_DOWN = "Baseball_bat_LowerBody_Attack01";
		ANI_SWITCH_DOWN = "Baseball_bat_LowerBody_ShiftWeapon01";
		player.GetComponent<Animation>()[ANI_IDLE_RUN].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_IDLE_SHOOT].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_SHOOT].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_RELOAD].AddMixingTransform(spine);
		player.GetComponent<Animation>()[ANI_SHIFT_WEAPON].AddMixingTransform(spine);
		render_obj = base.gameObject;
		ResetFireAniSpeed(player);
		base.SetWeaponAni(player, spine);
	}

	// 0x11c844
	public override void SetShopWeaponAni(GameObject player, Transform spine)
	{
		render_obj = base.gameObject;
	}

	// 0x11c88c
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
				m_player = player;
				fire_consume = false;
				player.GetMoveIdleAnimation(player.FireState);
				AnimationUtil.CrossAnimate(player.gameObject, player.GetFireStateAnimation(player.MoveState, player.FireState), WrapMode.Once);
				player.PlayBaseBallEff();
			}
		}
	}

	// 0x11ca28
	public override void CheckHit(ObjectController controller)
	{
	}

	// 0x11ca58
	private void OnTriggerEnter(Collider other)
	{
		if (m_player == null || !AnimationUtil.IsPlayingAnimation(m_player.gameObject, "Baseball_bat_UpperBody_Attack01"))
		{
			return;
		}
		bool flag = false;
		Vector3 down = Vector3.down;
		if (other.gameObject.layer == PhysicsLayer.ENEMY)
		{
			EnemyController component = other.gameObject.GetComponent<EnemyController>();
			if (component != null && component.Enemy_State.GetStateType() != CoMZ2.EnemyStateType.Dead)
			{
				flag = true;
				down = m_player.centroid - component.centroid;
				component.OnHit(GetDamageValWithAvatar(m_player, m_player.avatar_data), this, m_player, component.centroid, down);
			}
		}
		if (other.gameObject.layer == PhysicsLayer.WOOD_BOX)
		{
			WoodBoxController component2 = other.gameObject.GetComponent<WoodBoxController>();
			if (component2 != null)
			{
				flag = true;
				component2.OnHit(GetDamageValWithAvatar(m_player, m_player.avatar_data), this, m_player, component2.centroid, Vector3.up);
			}
		}
		if (flag && !fire_consume)
		{
			fire_consume = true;
			weapon_data.OnFire();
			m_player.AddComboValue(weapon_data.config.combo_base);
		}
	}

	// 0x11cdf0
	public override void OnEnterAfterFire(PlayerController player)
	{
		player.StopBaseBallEff();
	}
}
