using UnityEngine;

public class TUITest : MonoBehaviour, TUIHandler
{
	public TUI m_tui;

	// 0x3d894
	public void Start()
	{
		m_tui.SetHandler(this);
	}

	// 0x3d8d4
	public void Update()
	{
		TUIInput[] input = TUIInputManager.GetInput();
		for (int i = 0; i < input.Length; i++)
		{
			m_tui.HandleInput(input[i]);
		}
	}

	// 0x3d998
	public void HandleEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (control.name == "ShopBtn" && eventType == 3)
		{
		}
		else if (control.name == "TeamBtn" && eventType == 3)
		{
		}
		else if (control.name == "BankBtn")
		{
		}
	}
}
