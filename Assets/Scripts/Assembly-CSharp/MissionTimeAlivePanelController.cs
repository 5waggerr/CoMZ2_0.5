public class MissionTimeAlivePanelController : UIPanelController
{
	public TUILabel mission_content;

	// 0x110CE0
	private void Start()
	{
	}

	// 0x110D0C
	private void Update()
	{
	}

	// 0x110D38
	public void SetContent(string content)
	{
		if (mission_content != null)
		{
			mission_content.Text = content;
		}
	}
}
