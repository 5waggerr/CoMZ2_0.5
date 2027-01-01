using UnityEngine;

public class UIMainPanelViewContrl : MonoBehaviour
{
	public TUIButton m_btnSetting;

	// 0x154140
	private void Start()
	{
	}

	// 0x15416c
	private void Update()
	{
		if (MainViewController.Instance.m_panelStack != null && MainViewController.Instance.m_panelStack.Count >= 1)
		{
			m_btnSetting.Activate(false);
		}
		else
		{
			m_btnSetting.Activate(true);
		}
	}
}
