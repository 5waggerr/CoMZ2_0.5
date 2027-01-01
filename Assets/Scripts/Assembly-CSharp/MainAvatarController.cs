using System.Collections.Generic;
using UnityEngine;

public class MainAvatarController : MonoBehaviour
{
	// 0x14d948
	public static int choice_state_val = -9;

	public static int no_choice_state_val = -19;

	// 0x14d88c
	public UI_MAIN_AVATAR_TYPE m_avatar_type = UI_MAIN_AVATAR_TYPE.TYPE_NONE;

	private UIHeroData m_heroData;

	public SkinnedMeshRenderer m_render1;

	public SkinnedMeshRenderer m_render2;

	public Transform m_camera_trans;

	public float m_idle_time;

	public UI_MAIN_HERO_STATE m_hero_state_type;

	public string m_ani_idle_a = "Idle01";

	public string m_ani_idle_b = "Idle02";

	public string m_ani_idle_c = "Idle03";

	public string m_ani_idle_d = "Idle04";

	public string m_ani_idle_e_up = string.Empty;

	public string m_ani_idle_e_lo = string.Empty;

	public Transform m_node;

	public UIMainHeroState m_hero_state_idle_a;

	public UIMainHeroState m_hero_state_idle_b;

	public UIMainHeroState m_hero_state_idle_c;

	public UIMainHeroState m_hero_state_idle_d;

	public UIMainHeroState m_hero_state_idle_e;

	public UIMainHeroState m_hero_state;

	public UIHeroData HeroData
	{
		// 0x14d99c
		get
		{
			return m_heroData;
		}
	}

	public UIMainHeroState HeroState
	{
		// 0x14d9d0
		get
		{
			return m_hero_state;
		}
	}

	// 0x14da04
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ExpressData);
	}

	// 0x14dab0
	private void Start()
	{
		GetAvaData();
		m_hero_state_idle_a = UIMainHeroState.Create(UI_MAIN_HERO_STATE.STATE_IDLE_A, this);
		m_hero_state_idle_b = UIMainHeroState.Create(UI_MAIN_HERO_STATE.STATE_IDLE_B, this);
		m_hero_state_idle_c = UIMainHeroState.Create(UI_MAIN_HERO_STATE.STATE_IDLE_C, this);
		m_hero_state_idle_d = UIMainHeroState.Create(UI_MAIN_HERO_STATE.STATE_IDLE_D, this);
		m_hero_state_idle_e = UIMainHeroState.Create(UI_MAIN_HERO_STATE.STATE_IDLE_E, this);
		SetHeroState(m_hero_state_idle_a);
	}

	// 0x14db48
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(ExpressData);
	}

	// 0x14dbe4
	private void Update()
	{
		if (m_hero_state != null)
		{
			m_hero_state.DoStateLogic(Time.deltaTime);
		}
	}

	// 0x14dc58
	public virtual void SetHeroState(UIMainHeroState state)
	{
		if (m_hero_state == null)
		{
			m_hero_state = state;
			state.OnEnterState();
			m_hero_state_type = state.GetHeroStateType();
		}
		else if (m_hero_state != null && m_hero_state.GetHeroStateType() != state.GetHeroStateType())
		{
			m_hero_state.OnExitState();
			m_hero_state = state;
			state.OnEnterState();
			m_hero_state_type = state.GetHeroStateType();
		}
	}

	// 0x14dd1c
	public void ChangeAvaShad(int state)
	{
		if (m_render1 != null)
		{
			if (state == choice_state_val)
			{
				m_render1.material.SetColor("_OutlineColor", new Color(0.3f, 1f, 0f, 0.6f));
				m_render1.material.SetColor("_Color", new Color(0.6f, 0.6f, 0.6f, 1f));
			}
			else if (state == no_choice_state_val)
			{
				m_render1.material.SetColor("_OutlineColor", new Color(0.4f, 0.4f, 0.5f, 0.6f));
				m_render1.material.SetColor("_Color", new Color(0.6f, 0.6f, 0.6f, 1f));
			}
			else if (state == 1)
			{
				m_render1.material.SetColor("_OutlineColor", new Color(0.4f, 0.4f, 0.5f, 0f));
				m_render1.material.SetColor("_Color", new Color(0.6f, 0.6f, 0.6f, 1f));
			}
			else if (state == 0)
			{
				m_render1.material.SetColor("_OutlineColor", new Color(0.4f, 0.4f, 0.5f, 0f));
				m_render1.material.SetColor("_Color", new Color(0f, 0f, 0f, 1f));
			}
			else if (state == 2)
			{
				m_render1.material.SetColor("_OutlineColor", new Color(0.4f, 0.4f, 0.5f, 0.6f));
				m_render1.material.SetColor("_Color", new Color(0.6f, 0.6f, 0.6f, 1f));
			}
		}
		if (m_render2 != null)
		{
			if (state == choice_state_val)
			{
				m_render2.material.SetColor("_OutlineColor", new Color(0.3f, 1f, 0f, 0.6f));
				m_render2.material.SetColor("_Color", new Color(0.6f, 0.6f, 0.6f, 1f));
			}
			else if (state == no_choice_state_val)
			{
				m_render2.material.SetColor("_OutlineColor", new Color(0.4f, 0.4f, 0.5f, 0.6f));
				m_render2.material.SetColor("_Color", new Color(0.6f, 0.6f, 0.6f, 1f));
			}
			else if (state == 1)
			{
				m_render2.material.SetColor("_OutlineColor", new Color(0.4f, 0.4f, 0.5f, 0f));
				m_render2.material.SetColor("_Color", new Color(0.6f, 0.6f, 0.6f, 1f));
			}
			else if (state == 0)
			{
				m_render2.material.SetColor("_OutlineColor", new Color(0.4f, 0.4f, 0.5f, 0f));
				m_render2.material.SetColor("_Color", new Color(0f, 0f, 0f, 1f));
			}
			else if (state == 2)
			{
				m_render2.material.SetColor("_OutlineColor", new Color(0.4f, 0.4f, 0.5f, 0.6f));
				m_render2.material.SetColor("_Color", new Color(0.6f, 0.6f, 0.6f, 1f));
			}
		}
	}

	// 0x14f374
	public void GetAvaData()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventhero", "avatarcontroller" + m_avatar_type));
	}

	// 0x14f454
	private void ExpressData(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (pEvent.GetUISenderName() != "avatarcontroller" + m_avatar_type)
		{
			return;
		}
		UI_WEAPON_ID uI_WEAPON_ID = UI_WEAPON_ID.ID_NONE;
		UIGameData gameData = pEvent.GetGameData();
		List<UIHeroData> heroData = gameData.GetHeroData();
		for (int i = 0; i < heroData.Count; i++)
		{
			UIHeroData uIHeroData = heroData[i];
			if (uIHeroData.m_avatar_type == m_avatar_type)
			{
				m_heroData = uIHeroData;
				uI_WEAPON_ID = uIHeroData.m_primary_weapon_id;
				break;
			}
		}
		string weapon_name = string.Empty;
		List<UIWeaponData> weaponData = gameData.GetWeaponData();
		for (int j = 0; j < weaponData.Count; j++)
		{
			UIWeaponData uIWeaponData = weaponData[j];
			if (uIWeaponData.m_id == uI_WEAPON_ID)
			{
				weapon_name = uIWeaponData.m_name;
				break;
			}
		}
		m_ani_idle_e_up = GetAnimNamAcc2Weap(0, weapon_name);
		m_ani_idle_e_lo = GetAnimNamAcc2Weap(1, weapon_name);
		if (m_heroData.m_ava_own_state == UI_AVA_OWN_STATE.STATE_OWN)
		{
			if (UIGlobal.PlayerData.m_avatar == m_heroData.m_avatar_type)
			{
				ChangeAvaShad(choice_state_val);
			}
			else
			{
				ChangeAvaShad(no_choice_state_val);
			}
		}
		else
		{
			ChangeAvaShad((int)m_heroData.m_ava_own_state);
		}
	}

	// 0x14f6ac
	private string GetAnimNamAcc2Weap(int flag, string weapon_name)
	{
		string result = string.Empty;
		if (weapon_name == "MP5")
		{
			result = ((flag != 0) ? "MP5_LowerBody_Idle01" : "MP5_UpperBody_Idle01");
		}
		else if (weapon_name == "Gatlin")
		{
			result = ((flag != 0) ? "Rifle_Gatlin_LowerBody_Idle01" : "Rifle_Gatlin_UpperBody_Idle01");
		}
		else if (weapon_name == "AK47" || weapon_name == "M16")
		{
			result = ((flag != 0) ? "AK_LowerBody_Idle01" : "AK_UpperBody_Idle01");
		}
		else if (weapon_name == "Winchester1200" || weapon_name == "Xm1014")
		{
			result = ((flag != 0) ? "W1200_LowerBody_Idle01" : "W1200_UpperBody_Idle01");
		}
		else if (weapon_name == "RPG" || weapon_name == "PGM")
		{
			result = ((flag != 0) ? "RPG_LowerBody_Idle01" : "RPG_UpperBody_Idle01");
		}
		return result;
	}

	// 0x14f8e4
	public void SetAvatarIdleE()
	{
	}
}
