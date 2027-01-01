using UnityEngine;

public class PrimaryWeaponUIEvent : MonoBehaviour
{
	public GameObject m_prim_weap_detail;

	public GameObject m_prim_weap;

	public GameObject m_avatar_panel_controller;

	public PrimaryWeaponDetailViewController m_primaryWeaponDetail;

	// 0x15a928
	private void Start()
	{
		m_primaryWeaponDetail = m_prim_weap_detail.GetComponent<PrimaryWeaponDetailViewController>();
	}

	// 0x15a984
	private void Update()
	{
	}

	// 0x15a9b0
	private void OnButtonClickBackEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			m_prim_weap.GetComponent<PrimaryWeaponViewController>().m_is_get_hero_data = false;
			m_prim_weap.GetComponent<PrimaryWeaponViewController>().m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId = UI_WEAPON_ID.ID_NONE;
			MainViewController.Instance.BackPanel();
		}
	}

	// 0x15aaa0
	private void OnButtonClickCraftEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickCraftEvent");
			EventCenter.Instance.Publish(this, new UIDataEvent.EventCraftPrimWeap("eventcraftprimaryweapon", m_prim_weap_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId));
		}
	}

	// 0x15aba4
	private void OnButtonClickEquipEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			EventCenter.Instance.Publish(this, new UIDataEvent.EventChangePrimWeap("eventchangeprimaryweapon", m_prim_weap_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId));
		}
	}

	// 0x15ac94
	private void OnButtonClickBuyBulletEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			UIWeaponData weaponData = m_primaryWeaponDetail.WeaponData;
			if (UIGlobal.PlayerData.m_gold < weaponData.m_amount_buy_bullet)
			{
				if (UIGlobal.PlayerData.m_crystal < 1)
				{
					MainViewController.Instance.ShowBankPanel();
				}
				else
				{
					Debug.Log("crystal exchange gold");
				}
			}
			else
			{
				EventCenter.Instance.Publish(this, new UIDataEvent.EventBuyBullet(weaponData.m_id, weaponData.m_num_buy_bullet, weaponData.m_amount_buy_bullet));
			}
		}
	}

	// 0x15adf0
	private void OnButtonClickUpgradPrimWeapEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			EventCenter.Instance.Publish(this, new UIDataEvent.EventUpgradePrimWeap(m_prim_weap_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId));
		}
	}
}
