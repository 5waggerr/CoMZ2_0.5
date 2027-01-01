using UnityEngine;

public class WeapUpgdViewContrl : MonoBehaviour
{
	private UIWeaponData m_weapData;

	public TUIButtonClick m_btnUpgd;

	public UIWeaponData WeapData
	{
		// 0x15d060
		get
		{
			return m_weapData;
		}
		// 0x15d094
		set
		{
			m_weapData = value;
		}
	}

	// 0x15d0d0
	private void Start()
	{
	}

	// 0x15d0fc
	private void Update()
	{
	}

	// 0x15d128
	public void ExpressData()
	{
		if (m_weapData.m_level < m_weapData.m_level_max && m_weapData.m_upgrade_amount_need != 0 && m_weapData.m_upgrade_amount_need <= UIGlobal.PlayerData.m_gold)
		{
			m_btnUpgd.Disable(false);
		}
		else
		{
			m_btnUpgd.Disable(true);
		}
	}
}
