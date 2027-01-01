using UnityEngine;

[AddComponentMenu("TUI/Control/HH Click Button")]
public class HHTUIButtonClick : TUIButton
{
	public const int CommandDown = 1;

	public const int CommandUp = 2;

	public const int CommandClick = 3;

	public const int CommandClickTrig = 4;

	// 0x1389d4
	public float threshold = 3f;

	protected Vector2 fingerPosition = new Vector2(0f, 0f);

	// 0x138aa4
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
				Debug.Log("111111");
				m_bPressed = true;
				m_iFingerId = input.fingerId;
				fingerPosition = input.position;
				Show();
				PostEvent(this, 1, 0f, 0f, null);
			}
			return false;
		}
		if (input.fingerId != m_iFingerId)
		{
			return false;
		}
		if (input.inputType == TUIInputType.Moved)
		{
			if (PtInControl(input.position))
			{
				if (m_bPressed)
				{
					float num = input.position.x - fingerPosition.x;
					float num2 = input.position.y - fingerPosition.y;
					if (Mathf.Sqrt(num * num + num2 * num2) > threshold)
					{
						PostEvent(this, 2, 0f, 0f, null);
						return false;
					}
				}
			}
			else if (m_bPressed)
			{
				m_bPressed = false;
				Show();
				PostEvent(this, 2, 0f, 0f, null);
				return false;
			}
		}
		else if (input.inputType == TUIInputType.Ended)
		{
			m_bPressed = false;
			m_iFingerId = -1;
			if (!PtInControl(input.position))
			{
				Show();
				PostEvent(this, 2, 0f, 0f, null);
				return false;
			}
			Show();
			PostEvent(this, 2, 0f, 0f, null);
			float num3 = input.position.x - fingerPosition.x;
			float num4 = input.position.y - fingerPosition.y;
			if (Mathf.Sqrt(num3 * num3 + num4 * num4) < threshold)
			{
				PostEvent(this, 3, 0f, 0f, null);
				return true;
			}
		}
		return false;
	}
}
