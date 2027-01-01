using CoMZ2;
using UnityEngine;

public class AvatarShopController : MonoBehaviour
{
	// 0x1038d0
	public AvatarType avatar_type = AvatarType.None;

	public Transform camera_view_pos;

	public AvatarData avatar_data;

	public Transform spine;

	public WeaponController cur_weapon;

	public WeaponController secondary_weapon;

	public WeaponController primary_weapon;

	public float idle_time = 3f;

	public string ANI_IDLE = "Idle01";

	public string ANI_IDLE_AFTER = "Idle02";

	public string ANI_ONCLICK = "Idle03";

	public string ANI_ONWAIT = "Idle04";

	public ShopPlayerState IDLE_STATE;

	public ShopPlayerState IDLE_AFTER_STATE;

	public ShopPlayerState ONCLICK_STATE;

	public ShopPlayerState ONWAIT_STATE;

	protected ShopPlayerState player_state;

	public ShopPlayerStateType state_type;

	public ShopPlayerState PlayerState
	{
		// 0x103974
		get
		{
			return player_state;
		}
	}

	// 0x1039a8
	private void Start()
	{
		IDLE_STATE = ShopPlayerState.Create(ShopPlayerStateType.Idle, this);
		IDLE_AFTER_STATE = ShopPlayerState.Create(ShopPlayerStateType.IdleAfter, this);
		ONCLICK_STATE = ShopPlayerState.Create(ShopPlayerStateType.OnClick, this);
		ONWAIT_STATE = ShopPlayerState.Create(ShopPlayerStateType.OnWait, this);
		SetPlayerState(IDLE_STATE);
	}

	// 0x103a28
	private void Update()
	{
		if (player_state != null)
		{
			player_state.DoStateLogic(Time.deltaTime);
		}
	}

	// 0x103a9c
	public void InitAvatarData(AvatarData data)
	{
		avatar_data = data;
		InitWeapon();
	}

	// 0x103adc
	public void InitWeapon()
	{
		if (avatar_data != null)
		{
			ResetSecondaryWeapon();
			ResetPrimaryWeapon();
		}
	}

	// 0x103b24
	public void ChangeCurWeapon(WeaponController weapon)
	{
		if (cur_weapon != null)
		{
			cur_weapon.GunOff();
		}
		cur_weapon = weapon;
		weapon.GunOn();
	}

	// 0x103b94
	public void ResetAnimation()
	{
	}

	// 0x103bc0
	public void ResetPrimaryWeapon()
	{
		if (avatar_data != null)
		{
			if (primary_weapon != null)
			{
				Object.Destroy(primary_weapon.gameObject);
			}
			primary_weapon = WeaponFactory.CreateWeapon(avatar_data.primary_equipment);
			primary_weapon.SetShopWeaponAni(base.gameObject, spine);
			if (primary_weapon.weapon_type == WeaponType.Shield || primary_weapon.weapon_type == WeaponType.Medicine)
			{
				primary_weapon.Reset(base.transform.Find("Bip01/Spine_00/Bip01 Spine/Spine_0/Bip01 Spine1/Bip01 Neck/Bip01 L Clavicle/Bip01 L UpperArm/Bip01 L Forearm/Bip01 Prop2"));
			}
			else
			{
				primary_weapon.Reset(base.transform.Find("Bip01/Spine_00/Bip01 Spine/Spine_0/Bip01 Spine1/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm/Bip01 Prop1"));
			}
		}
	}

	// 0x103d0c
	public void ResetSecondaryWeapon()
	{
		if (avatar_data != null)
		{
			if (secondary_weapon != null)
			{
				Object.Destroy(secondary_weapon.gameObject);
			}
			if (avatar_data.secondary_equipment != "None")
			{
				secondary_weapon = WeaponFactory.CreateWeapon(avatar_data.secondary_equipment);
				secondary_weapon.SetShopWeaponAni(base.gameObject, spine);
				if (secondary_weapon.weapon_type == WeaponType.Shield || secondary_weapon.weapon_type == WeaponType.Medicine)
				{
					secondary_weapon.Reset(base.transform.Find("Bip01/Spine_00/Bip01 Spine/Spine_0/Bip01 Spine1/Bip01 Neck/Bip01 L Clavicle/Bip01 L UpperArm/Bip01 L Forearm/Bip01 Prop2"));
				}
				else
				{
					secondary_weapon.Reset(base.transform.Find("Bip01/Spine_00/Bip01 Spine/Spine_0/Bip01 Spine1/Bip01 Neck/Bip01 R Clavicle/Bip01 R UpperArm/Bip01 R Forearm/Bip01 Prop1"));
				}
			}
		}
	}

	// 0x103e7c
	public virtual void SetPlayerState(ShopPlayerState state)
	{
		if (player_state == null)
		{
			player_state = state;
			state.OnEnterState();
			state_type = state.GetStateType();
		}
		else if (player_state != null && player_state.GetStateType() != state.GetStateType())
		{
			player_state.OnExitState();
			player_state = state;
			state.OnEnterState();
			state_type = state.GetStateType();
		}
	}
}
