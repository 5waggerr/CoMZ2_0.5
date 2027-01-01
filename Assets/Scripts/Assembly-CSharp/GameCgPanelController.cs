public class GameCgPanelController : UIPanelController
{
	public TUIButtonClick skip_button;

	// 0x10ea48
	private void Start()
	{
	}

	// 0x10ea74
	private void Update()
	{
	}

	// 0x10eaa0
	public void HideSkipButton()
	{
		skip_button.gameObject.SetActive(false);
	}

	// 0x10eaf0
	public void ShowSkipButton()
	{
		skip_button.gameObject.SetActive(true);
	}
}
