using UnityEngine;

[AddComponentMenu("TUI/Control/Wheel Button")]
public class TUIButtonWheel : TUIButton
{
	public const int CommandDown = 1;

	public const int CommandRotate = 2;

	public const int CommandUp = 3;

	public const string DownMethod = "OnDown";

	public const string UpMethod = "OnUp";

	public const string RotateMethod = "OnUp";

	private float m_fLastAngle;

	// 0x16fcc
	public override void Reset()
	{
		base.Reset();
		m_bPressed = false;
		Show();
	}

	// 0x17018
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
				m_fLastAngle = Mathf.Atan2(input.position.y - base.transform.position.y, input.position.x - base.transform.position.x);
				Show();
				PostEvent(this, 1, 0f, 0f, null);
				return true;
			}
			return false;
		}
		if (input.fingerId == m_iFingerId)
		{
			if (input.inputType == TUIInputType.Moved)
			{
				float num = Mathf.Atan2(input.position.y - base.transform.position.y, input.position.x - base.transform.position.x);
				float num2 = num - m_fLastAngle;
				m_fLastAngle = num;
				base.transform.localEulerAngles += new Vector3(0f, 0f, num2 * 57.29578f);
				PostEvent(this, 2, num2, 0f, null);
			}
			else if (input.inputType == TUIInputType.Ended)
			{
				m_bPressed = false;
				m_iFingerId = -1;
				Show();
				PostEvent(this, 3, 0f, 0f, null);
			}
		}
		return false;
	}

	// 0x17578
	public override void PostEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		string text = null;
		switch (eventType)
		{
		case 1:
			text = "OnDown";
			break;
		case 2:
			text = "OnUp";
			break;
		case 3:
			text = "OnUp";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			PostMessage(text, (eventType != 2) ? null : ((object)wparam), SendMessageOptions.DontRequireReceiver);
		}
		base.PostEvent(control, eventType, wparam, lparam, data);
	}
}
