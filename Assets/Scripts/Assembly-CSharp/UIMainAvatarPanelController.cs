using System.Collections.Generic;
using UnityEngine;

public class UIMainAvatarPanelController : UIMainPanelController
{
	public GameObject m_lockDesp;

	public GameObject m_lab_level;

	public GameObject m_lab_hp;

	public GameObject m_lab_damage;

	public GameObject m_lab_movespeed;

	public GameObject m_lab_install_cartridge_time;

	public GameObject m_texture_exp_bar;

	public GameObject m_lab_hero_name;

	public TUIMeshSprite m_primary_weapon_photo;

	public TUIMeshSprite m_secd_weapon_photo;

	public GameObject m_buyAva;

	public MainAvatarController m_cur_avatar;

	public TUIButtonClick m_primary_weapon_button;

	public TUIButtonClick m_secondary_weapon_button;

	// 0x151958
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ParseDataMain);
		EventCenter.Instance.Register<UIDataEvent.EventBuyAvatarComp>(BuyAvatar);
	}

	// 0x151a74
	private void Start()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventplayer", "avatar"));
	}

	// 0x151b1c
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(ParseDataMain);
		EventCenter.Instance.Unregister<UIDataEvent.EventBuyAvatarComp>(BuyAvatar);
	}

	// 0x151c28
	private void Update()
	{
	}

	// 0x151c54
	public void ResetAvatarPanel(MainAvatarController avatar)
	{
		m_cur_avatar = avatar;
	}

	// 0x151c90
	public void ParseDataMain(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (pEvent.GetUISenderName() != "avatar")
		{
			return;
		}
		UIGameData gameData = pEvent.GetGameData();
		if (pEvent.GetEventName() == "eventplayer" || pEvent.GetEventName() != "eventindexhero")
		{
			return;
		}
		UIHeroData heroData = gameData.HeroData;
		if (heroData.m_ava_own_state == UI_AVA_OWN_STATE.STATE_LOCK)
		{
			m_lockDesp.SetActive(true);
			return;
		}
		m_lab_level.GetComponent<TUILabel>().Text = "LV" + heroData.m_level;
		m_lab_hp.GetComponent<TUILabel>().Text = heroData.m_hp.ToString();
		m_lab_install_cartridge_time.GetComponent<TUILabel>().Text = heroData.m_install_cartridge_time.ToString();
		m_lab_movespeed.GetComponent<TUILabel>().Text = heroData.m_move_speed.ToString();
		m_lab_damage.GetComponent<TUILabel>().Text = heroData.m_damage.ToString();
		m_lab_hero_name.GetComponent<TUILabel>().Text = heroData.m_name;
		m_texture_exp_bar.transform.localPosition = new Vector3(-106f, m_texture_exp_bar.transform.localPosition.y, m_texture_exp_bar.transform.localPosition.z);
		m_texture_exp_bar.transform.localPosition = new Vector3(m_texture_exp_bar.transform.localPosition.x + (float)((heroData.m_exp - heroData.m_exp_last_level) * 106 / (heroData.m_exp_next_level - heroData.m_exp_last_level)), m_texture_exp_bar.transform.localPosition.y, m_texture_exp_bar.transform.localPosition.z);
		UIWeaponData uIWeaponData = new UIWeaponData();
		for (int i = 0; i < gameData.GetWeaponData().Count; i++)
		{
			uIWeaponData = gameData.GetWeaponData()[i];
			if (uIWeaponData.m_id == heroData.m_primary_weapon_id)
			{
				break;
			}
		}
		m_primary_weapon_photo.texture = uIWeaponData.m_photo;
		List<UIWeaponData> secondary_weapons = heroData.m_secondary_weapons;
		int num = 0;
		while (num < secondary_weapons.Count)
		{
			uIWeaponData = secondary_weapons[num];
			if (uIWeaponData.m_id == heroData.m_secondary_weapon_id)
			{
				break;
			}
			num++;
		}
		m_secd_weapon_photo.texture = uIWeaponData.m_photo;
		if (heroData.m_ava_own_state == UI_AVA_OWN_STATE.STATE_OWN)
		{
			m_buyAva.SetActive(false);
			m_primary_weapon_button.Disable(false);
			m_secondary_weapon_button.Disable(false);
			m_buyAva.GetComponent<UIBuyAvaViewContrl>().HideBtnBuy(true);
		}
		else
		{
			m_buyAva.SetActive(true);
			m_primary_weapon_button.Disable(true);
			m_secondary_weapon_button.Disable(true);
			m_buyAva.GetComponent<UIBuyAvaViewContrl>().ExpressData(heroData.m_amount);
		}
	}

	// 0x152408
	public void GetAvatarData()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventindexhero", "avatar"));
	}

	// 0x1524b0
	public void UpdateData()
	{
	}

	// 0x1524dc
	private void BuyAvatar(object sender, UIDataEvent.EventBuyAvatarComp pEvent)
	{
		if (!pEvent.Result)
		{
			return;
		}
		EventCenter.Instance.Publish(this, new UIDataEvent.EventSelectAva("eventselectavatar", pEvent.AvatarType));
		TGCData.Instance().GetPlayerData();
		MainAvatarController avaControl = UIGlobal.GetAvaControl(pEvent.AvatarType, MainViewController.Instance.m_avatar_set);
		avaControl.GetAvaData();
		GetAvatarData();
		for (int i = 0; i < MainViewController.Instance.m_avatar_set.Count; i++)
		{
			MainAvatarController mainAvatarController = MainViewController.Instance.m_avatar_set[i];
			if (mainAvatarController.HeroData.m_ava_own_state == UI_AVA_OWN_STATE.STATE_OWN && mainAvatarController.m_avatar_type != pEvent.AvatarType)
			{
				mainAvatarController.ChangeAvaShad(MainAvatarController.no_choice_state_val);
			}
		}
	}
}
