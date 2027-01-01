using UnityEngine;

public class PrimWeapCraftViewContrl : MonoBehaviour
{
	private UIWeaponData m_weapData;

	public TUIButtonClick m_btnCraft;

	public UIWeaponData WeapData
	{
		// 0x159840
		get
		{
			return m_weapData;
		}
		// 0x159874
		set
		{
			m_weapData = value;
		}
	}

	// 0x1598b0
	private void Start()
	{
	}

	// 0x1598dc
	private void Update()
	{
	}

	// 0x159908
	public void ExpressData()
	{
		if (m_weapData.m_amount > UIGlobal.PlayerData.m_gold)
		{
			m_btnCraft.Disable(true);
		}
		else
		{
			m_btnCraft.Disable(false);
		}
	}
}
