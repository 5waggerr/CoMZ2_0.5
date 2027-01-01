public class MissionNpcResPanelController : UIPanelController
{
	public TUILabel mission_content;

	// 0x110BF4
	private void Start()
	{
	}

	// 0x110C20
	private void Update()
	{
	}

	// 0x110C4C
	public void SetContent(string content)
	{
		if (mission_content != null)
		{
			mission_content.Text = content;
		}
	}
}
