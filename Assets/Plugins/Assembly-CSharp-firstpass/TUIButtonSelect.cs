using UnityEngine;

[AddComponentMenu("TUI/Control/Select Button")]
public class TUIButtonSelect : TUIButton
{
	public const int CommandSelect = 1;

	// 0x16b80
	public bool IsSelected()
	{
		return m_bPressed;
	}

	// 0x16bb4
	public void SetSelected(bool selected)
	{
		m_bPressed = selected;
		m_iFingerId = -1;
		Show();
	}

	// 0x16c04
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
				if (PtInControl(input.position) && !m_bPressed)
				{
					m_bPressed = true;
					Show();
					PostEvent(this, CommandSelect, 0f, 0f, null);
				}
			}
			return true;
		}
		return false;
	}
}
