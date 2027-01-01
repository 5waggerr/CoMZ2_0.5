public class MissionNpcConvoyPanelController : UIPanelController
{
	public TUILabel mission_content;

	public TUIMeshSprite npc_icon;

	// 0x110AA8
	private void Start()
	{
	}

	// 0x110AD4
	private void Update()
	{
	}

	// 0x110B00
	public void SetContent(string content)
	{
		if (mission_content != null)
		{
			mission_content.Text = content;
		}
	}

	// 0x110B60
	public void SetIcon(string frame)
	{
		if (npc_icon != null)
		{
			npc_icon.texture = frame;
		}
	}
}
