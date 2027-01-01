using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class MainViewController : MonoBehaviour
{
	private static MainViewController instance;

	public UIMainCamera m_main_camera;

	public UIMainInputController m_input_controller;

	private bool m_is_inited;

	public Transform m_camera_ori_trans;

	public ViewContrlStack m_panelStack;

	public UIAvaLockPanelContrl m_avaLockPanel;

	public UIMainPanelController m_avatar_panel;

	public UIMainAvatarPanelController m_avatar_panel_;

	public UIMainPanelController m_primary_weapon_detail_panel;

	public UIMainPanelController m_secondary_weapon_detail_panel;

	public UIMainPanelController m_main_panel;

	public UIMainPanelController m_honor_room_panel;

	public UIMainPanelController m_settings_panel;

	public UIMainPanelController m_daily_record_panel;

	public UIMainPanelController m_bank_panel;

	public UIExchgSurePanelContrl m_exchgSurePanel;

	// 0x1501ac
	public List<MainAvatarController> m_avatar_set = new List<MainAvatarController>();

	private List<UIMainPanelController> m_panel_set = new List<UIMainPanelController>();

	public MainAvatarController m_cur_avatar_controller;

	public GameObject m_cur_avatar_eff;

	public GameObject m_mask;

	// 0x150264
	public static MainViewController Instance
	{
		get
		{
			return instance;
		}
	}

	// 0x15029c
	public bool IsInited
	{
		get
		{
			return m_is_inited;
		}
	}

	// 0x1502d0
	private void Awake()
	{
		instance = this;
		GameConfig.CheckGameConfig();
		GameData.CheckGameData();
		MenuAudioController.CheckGameMenuAudio();
		GameObject gameObject = base.transform.Find("AvatarSet").gameObject;
		int childCount = gameObject.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			MainAvatarController component = gameObject.transform.GetChild(i).gameObject.GetComponent<MainAvatarController>();
			if (component != null)
			{
				m_avatar_set.Add(component);
			}
		}
	}

	// 0x1503fc, 0x17bd44
	[DebuggerHidden]
	private IEnumerator Start()
	{
		while (m_input_controller == null)
		{
			yield return 1;
			m_input_controller = GetComponent<UIMainInputController>();
		}
		while (m_main_camera == null)
		{
			yield return 1;
		}
		yield return 1;
		yield return 1;
		m_panel_set.Add(m_avaLockPanel);
		m_panel_set.Add(m_avatar_panel);
		m_panel_set.Add(m_honor_room_panel);
		m_panel_set.Add(m_settings_panel);
		m_panel_set.Add(m_daily_record_panel);
		m_panel_set.Add(m_primary_weapon_detail_panel);
		m_panel_set.Add(m_secondary_weapon_detail_panel);
		m_panel_set.Add(m_bank_panel);
		HidePanels();
		m_mask.SetActive(false);
		m_is_inited = true;
		LoadingUIController.FinishedLoading();
	}

	// 0x150444
	private void Update()
	{
		if (m_panelStack != null)
		{
			if (m_panelStack.Count >= 1)
			{
				m_mask.SetActive(true);
			}
			else
			{
				m_mask.SetActive(false);
			}
		}
	}

	// 0x1504c0
	private void OnDestroy()
	{
		instance = null;
	}

	// 0x150504
	public void MoveCameraTo(Transform trans)
	{
	}

	// 0x150534
	public void BackPanel()
	{
		((UIMainPanelController)m_panelStack.Peek()).Hide();
		m_panelStack.Pop();
		if (m_panelStack.Count > 0)
		{
			((UIMainPanelController)m_panelStack.Peek()).Show();
		}
	}

	// 0x150648
	public void ShowAvatarPanel(MainAvatarController avatar)
	{
		if (avatar.HeroData.m_ava_own_state == UI_AVA_OWN_STATE.STATE_LOCK)
		{
			ShowAvatarLockPanel(avatar);
			return;
		}
		m_mask.SetActive(true);
		m_cur_avatar_controller = avatar;
		if (avatar.HeroData.m_ava_own_state == UI_AVA_OWN_STATE.STATE_OWN)
		{
			EventCenter.Instance.Publish(this, new UIDataEvent.EventSelectAva("eventselectavatar", m_cur_avatar_controller.HeroData.m_avatar_type));
			m_cur_avatar_controller.ChangeAvaShad(MainAvatarController.choice_state_val);
			for (int i = 0; i < m_avatar_set.Count; i++)
			{
				if (m_avatar_set[i].HeroData.m_ava_own_state == UI_AVA_OWN_STATE.STATE_OWN && m_avatar_set[i].m_avatar_type != m_cur_avatar_controller.m_avatar_type)
				{
					m_avatar_set[i].ChangeAvaShad(MainAvatarController.no_choice_state_val);
				}
			}
		}
		m_main_camera.MoveCamera(m_cur_avatar_controller.m_camera_trans);
		m_cur_avatar_controller.SetHeroState(m_cur_avatar_controller.m_hero_state_idle_c);
		HidePanels();
		m_avatar_panel_.m_cur_avatar = m_cur_avatar_controller;
		m_avatar_panel_.GetAvatarData();
		m_avatar_panel.Show();
	}

	// 0x15086c
	public void ShowAvatarLockPanel(MainAvatarController avatar)
	{
		m_mask.SetActive(true);
		m_cur_avatar_controller = avatar;
		m_main_camera.MoveCamera(m_cur_avatar_controller.m_camera_trans);
		m_cur_avatar_controller.SetHeroState(m_cur_avatar_controller.m_hero_state_idle_c);
		HidePanels();
		m_avaLockPanel.ExpressData(m_cur_avatar_controller.HeroData.m_unlock_day);
		m_avaLockPanel.Show();
	}

	// 0x15092c
	public void ShowAvatarPanel()
	{
		m_mask.SetActive(true);
		HidePanels();
		m_avatar_panel.Show();
	}

	// 0x150988
	public void ShowPrimaryWeaponDetailPanel()
	{
		m_mask.SetActive(true);
		HidePanels();
		m_primary_weapon_detail_panel.Show();
	}

	// 0x1509e4
	public void ShowSecondaryWeaponDetailPanel()
	{
		m_mask.SetActive(true);
		HidePanels();
		m_secondary_weapon_detail_panel.Show();
	}

	// 0x150a40
	public void ShowHonorRoomPanel()
	{
		m_mask.SetActive(true);
		HidePanels();
		m_honor_room_panel.Show();
	}

	// 0x150a9c
	public void ShowSettingsPanel()
	{
		m_mask.SetActive(true);
		HidePanels();
		m_settings_panel.Show();
	}

	// 0x150af8
	public void ShowDailyRecordPanel()
	{
		m_mask.SetActive(true);
		HidePanels();
		m_daily_record_panel.Show();
	}

	// 0x150b54
	public void ShowBankPanel()
	{
		m_mask.SetActive(true);
		HidePanels();
		m_bank_panel.Show();
	}

	// 0x150bb0
	public void ShowExchagSurePanel(UIDataEvent.UI_CURRCY_TYPE exchag_type, UIDataEvent.UI_CURRCY_TYPE exchagd_type, int amount)
	{
		m_exchgSurePanel.ExpressData(exchag_type, exchagd_type, amount);
		m_exchgSurePanel.Show();
		Vector3 localPosition = m_mask.transform.localPosition;
		localPosition.z = -4.9f;
		m_mask.transform.localPosition = localPosition;
	}

	// 0x150cac
	public void HidePanels()
	{
		foreach (UIMainPanelController item in m_panel_set)
		{
			item.Hide();
		}
	}

	// 0x150df0
	public void HidePanel()
	{
		m_settings_panel.Hide();
	}

	// 0x150e34
	public void SetAllToStateIdleA()
	{
		UnityEngine.Debug.Log("m_avatar_set.Count = " + m_avatar_set.Count);
		for (int i = 0; i < m_avatar_set.Count; i++)
		{
			m_avatar_set[i].SetHeroState(m_avatar_set[i].m_hero_state_idle_a);
		}
	}
}
