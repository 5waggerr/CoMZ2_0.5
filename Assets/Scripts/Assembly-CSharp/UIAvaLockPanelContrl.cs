public class UIAvaLockPanelContrl : UIMainPanelController
{
	public TUILabel m_labLockDescription;

	// 0x150f3c
	private void Start()
	{
	}

	// 0x150f68
	private void Update()
	{
	}

	// 0x150f94
	public void ExpressData(int param)
	{
		m_labLockDescription.Text = string.Format("COMPLETE DAY {0} TO UNLOCK", param);
	}
}
