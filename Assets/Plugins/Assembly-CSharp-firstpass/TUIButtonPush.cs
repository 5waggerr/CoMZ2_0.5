using UnityEngine;

[AddComponentMenu("TUI/Control/Push Button")]
public class TUIButtonPush : TUIButton
{
	public const int CommandDown = 1;

	public const int CommandUp = 2;

	public const string DownMethod = "OnDown";

	public const string UpMethod = "OnUp";

	// 0x16860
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
				m_iFingerId = input.fingerId;
				return true;
			}
			return false;
		}
		if (input.fingerId == m_iFingerId)
		{
			if (input.inputType == TUIInputType.Ended)
			{
				m_iFingerId = -1;
				if (PtInControl(input.position))
				{
					if (!m_bPressed)
					{
						m_bPressed = true;
						Show();
						PostEvent(this, CommandDown, 0f, 0f, null);
					}
					else
					{
						m_bPressed = false;
						Show();
						PostEvent(this, CommandUp, 0f, 0f, null);
					}
				}
			}
			return true;
		}
		return false;
	}

	// 0x16a60
	public override void PostEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		string text = ((eventType == CommandDown) ? "OnDown" : ((eventType != CommandUp) ? null : "OnUp"));
		if (!string.IsNullOrEmpty(text))
		{
			PostMessage(text, null, SendMessageOptions.DontRequireReceiver);
		}
		base.PostEvent(control, eventType, wparam, lparam, data);
	}
}
