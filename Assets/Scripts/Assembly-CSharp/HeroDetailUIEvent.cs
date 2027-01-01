using UnityEngine;

public class HeroDetailUIEvent : MonoBehaviour
{
	// 0x14ca00
	private void Start()
	{
	}

	// 0x14ca2c
	private void Update()
	{
	}

	// 0x14ca58
	private void OnButtonClickPrimaryWeaponEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickPrimaryWeaponEvent");
			MainViewController.Instance.HidePanels();
			MainViewController.Instance.ShowPrimaryWeaponDetailPanel();
		}
	}

	// 0x14cb00
	private void OnButtonClickSecondaryWeaponEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickSecondaryWeaponEvent");
			MainViewController.Instance.HidePanels();
			MainViewController.Instance.ShowSecondaryWeaponDetailPanel();
		}
	}

	// 0x14cba8
	private void OnButtonClickBuyAvaEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType != 3)
		{
			return;
		}
		Debug.Log("OnButtonClickBuyAvaEvent");
		int m_amount = MainViewController.Instance.m_cur_avatar_controller.HeroData.m_amount;
		int m_crystal = UIGlobal.PlayerData.m_crystal;
		int m_token = UIGlobal.PlayerData.m_token;
		if (m_token < m_amount)
		{
			Debug.Log("!!!, token = " + m_token + ", crystal = " + m_crystal + ", exchange = " + UIGlobal.GetExchagdAmount(UIDataEvent.UI_CURRCY_TYPE.TYPE_CRYSTAL, UIDataEvent.UI_CURRCY_TYPE.TYPE_TOKEN, m_crystal));
			if (m_crystal < 1 || m_token + UIGlobal.GetExchagdAmount(UIDataEvent.UI_CURRCY_TYPE.TYPE_CRYSTAL, UIDataEvent.UI_CURRCY_TYPE.TYPE_TOKEN, m_crystal) < m_amount)
			{
				MainViewController.Instance.ShowBankPanel();
				return;
			}
			Debug.Log("exchange token");
			int num = (m_amount - m_token) / 80;
			if ((m_amount - m_token) % 80 != 0)
			{
				num++;
			}
			UIExchgSurePanelContrl.Instance.ExchgPurp = "buyavatar";
			MainViewController.Instance.ShowExchagSurePanel(UIDataEvent.UI_CURRCY_TYPE.TYPE_CRYSTAL, UIDataEvent.UI_CURRCY_TYPE.TYPE_TOKEN, num);
		}
		else
		{
			EventCenter.Instance.Publish(this, new UIDataEvent.EventBuyAvatar(MainViewController.Instance.m_cur_avatar_controller.m_avatar_type, m_amount));
		}
	}
}
