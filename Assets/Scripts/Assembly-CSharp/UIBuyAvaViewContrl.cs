using UnityEngine;

public class UIBuyAvaViewContrl : MonoBehaviour
{
	public TUILabel m_labAmount;

	public TUIButtonClick m_btnBuy;

	// 0x151054
	private void Start()
	{
	}

	// 0x151080
	private void Update()
	{
	}

	// 0x1510ac
	public void ExpressData(int param)
	{
		Debug.Log("!!! " + UIGlobal.PlayerData.m_token + ", " + param);
		m_labAmount.Text = "X" + param.ToString();
		if (UIGlobal.PlayerData.m_token < param)
		{
			HideBtnBuy(true);
		}
		else
		{
			HideBtnBuy(false);
		}
	}

	// 0x15125c
	public void HideBtnBuy(bool param)
	{
		m_btnBuy.Disable(param);
	}
}
