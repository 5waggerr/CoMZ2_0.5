public class MissionTimeKillPanelController : UIPanelController
{
	public TUILabel mission_content;

	// 0x110DCC
	private void Start()
	{
	}

	// 0x110DF8
	private void Update()
	{
	}

	// 0x110E24
	public void SetContent(string content)
	{
		if (mission_content != null)
		{
			mission_content.Text = content;
		}
	}
}
