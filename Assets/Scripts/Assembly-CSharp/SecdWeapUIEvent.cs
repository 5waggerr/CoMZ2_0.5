using UnityEngine;

public class SecdWeapUIEvent : MonoBehaviour
{
	public SecdaryWeapViewContrl m_secdWeapViewContrl;

	public SecdaryWeapDetViewContrl m_secdWeapDetlViewContrl;

	public UIMainAvatarPanelController m_avatar_panel_controller;

	// 0x15d20c
	private void Start()
	{
	}

	// 0x15d238
	private void Update()
	{
	}

	// 0x15d264
	private void OnButtonClickBackEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			m_secdWeapViewContrl.m_is_get_hero_data = false;
			MainViewController.Instance.BackPanel();
		}
	}

	// 0x15d2e8
	private void OnButtonClickCraftEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickCraftEvent");
		}
	}

	// 0x15d350
	private void OnButtonClickEquipEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickEquipEvent");
			EventCenter.Instance.Publish(this, new UIDataEvent.EventChangeSecdWeap("eventchangesecondaryweapon", m_secdWeapDetlViewContrl.CurWeapId));
			m_avatar_panel_controller.GetAvatarData();
		}
	}

	// 0x15d444
	private void OnBtnClikUpgdSecdWeapEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnBtnClikUpgdSecdWeapEvent");
			EventCenter.Instance.Publish(this, new UIDataEvent.EventUpgradeWeap(m_secdWeapDetlViewContrl.CurWeapId));
		}
	}
}
