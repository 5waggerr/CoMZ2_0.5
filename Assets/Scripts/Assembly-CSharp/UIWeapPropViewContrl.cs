using UnityEngine;

public class UIWeapPropViewContrl : MonoBehaviour
{
	public TUILabel m_labPropNam;

	public TUILabel m_labPropVal;

	public TUILabel m_labPropUpgAdd;

	// 0x154254
	private void Start()
	{
	}

	// 0x154280
	private void Update()
	{
	}

	// 0x1542ac
	public void ExpressData(string nam, string val, string val_add)
	{
		m_labPropNam.Text = nam;
		m_labPropVal.Text = val;
		if (val_add == "0" || val_add == "0.0")
		{
			m_labPropUpgAdd.Text = string.Empty;
		}
		else if (val_add.StartsWith("-"))
		{
			m_labPropUpgAdd.Text = val_add;
		}
		else
		{
			m_labPropUpgAdd.Text = "+" + val_add;
		}
	}

	// 0x1543e4
	public void HideUpgdAdd(bool param)
	{
		m_labPropUpgAdd.gameObject.SetActive(!param);
	}
}
