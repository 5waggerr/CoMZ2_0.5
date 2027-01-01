public class MissionBossPanelController : UIPanelController
{
	public TUILabel mission_content;

	public TUIMeshSprite npc_icon;

	// 0x1105c8
	private void Start()
	{
	}

	// 0x1105f4
	private void Update()
	{
	}

	// 0x110620
	public void SetContent(string content)
	{
		if (mission_content != null)
		{
			mission_content.Text = content;
		}
	}

	// 0x110680
	public void SetIcon(string frame)
	{
		if (npc_icon != null)
		{
			npc_icon.texture = frame;
		}
	}
}
