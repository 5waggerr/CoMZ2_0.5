using UnityEngine;

public class UIDailMisinConnPanlContrl : UIMainPanelControllerB
{
	private static UIDailMisinConnPanlContrl m_instance;

	public TUILabel m_labState;

	public TUIButtonClick m_btnStart;

	public TUIButtonClick m_btnClose;

	public static UIDailMisinConnPanlContrl Instance
	{
		// 0x155fa4
		get
		{
			return m_instance;
		}
	}

	// 0x155fdc
	private void Start()
	{
		m_instance = this;
	}

	// 0x156020
	private void Update()
	{
	}

	// 0x15604c
	private void OnButtonClickStartEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickStartEvent");
		}
	}

	// 0x1560b4
	private void OnButtonClickCloseEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickCloseEvent");
			Hide();
			UIMapContrl.Inst.ShowMask(false);
		}
	}

	// 0x156154
	public void ChangeConntStat(int param)
	{
		switch (param)
		{
		case 0:
			m_labState.Text = "Connect...";
			m_btnStart.Activate(false);
			m_btnClose.Activate(false);
			break;
		case 1:
			m_labState.Text = "Connected";
			m_btnStart.Activate(true);
			break;
		case 2:
			m_labState.Text = "Not Connected";
			m_btnStart.Activate(false);
			m_btnClose.Activate(true);
			break;
		}
	}
}
