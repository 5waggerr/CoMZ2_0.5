using UnityEngine;

[AddComponentMenu("TUI/Control/Click Button")]
public class TUIButtonClick : TUIButton
{
	public const int CommandDown = 1;

	public const int CommandUp = 2;

	public const int CommandClick = 3;

	public const string DownMethod = "OnDown";

	public const string UpMethod = "OnUp";

	public const string ClickMethod = "OnClick";

	// 0x14f74
	public override bool HandleInput(TUIInput input)
	{
		if (m_bDisable)
		{
			return false;
		}
		if (input.inputType == TUIInputType.Began)
		{
			if (PtInControl(input.position))
			{
				m_bPressed = true;
				m_iFingerId = input.fingerId;
				Show();
				PostEvent(this, CommandDown, 0f, 0f, null);
				return true;
			}
			return false;
		}
		if (input.fingerId == m_iFingerId)
		{
			if (input.inputType == TUIInputType.Moved)
			{
				if (PtInControl(input.position))
				{
					if (!m_bPressed)
					{
						m_bPressed = true;
						Show();
						PostEvent(this, CommandDown, 0f, 0f, null);
					}
				}
				else if (m_bPressed)
				{
					m_bPressed = false;
					Show();
					PostEvent(this, CommandUp, 0f, 0f, null);
				}
			}
			else if (input.inputType == TUIInputType.Ended)
			{
				m_bPressed = false;
				m_iFingerId = -1;
				if (PtInControl(input.position))
				{
					Show();
					PostEvent(this, CommandUp, 0f, 0f, null);
					PostEvent(this, CommandClick, 0f, 0f, null);
				}
				else
				{
					Show();
					PostEvent(this, CommandUp, 0f, 0f, null);
				}
			}
			return true;
		}
		return false;
	}

	// 0x1535c
	public override void PostEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		string text;
		switch (eventType)
		{
		case CommandDown:
			text = "OnDown";
			break;
		case CommandUp:
			text = "OnUp";
			break;
		case CommandClick:
			text = "OnClick";
			break;
		default:
			text = null;
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			PostMessage(text, null, SendMessageOptions.DontRequireReceiver);
		}
		base.PostEvent(control, eventType, wparam, lparam, data);
	}
}
