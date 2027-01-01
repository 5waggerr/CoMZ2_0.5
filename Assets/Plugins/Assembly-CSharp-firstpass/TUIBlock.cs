using UnityEngine;

[AddComponentMenu("TUI/Control/Block")]
public class TUIBlock : TUIControlImpl
{
	// 0x14e20
	public bool m_bEnable = true;

	// 0x14e5c
	public override bool HandleInput(TUIInput input)
	{
		if (base.HandleInput(input))
		{
			return true;
		}
		if (!m_bEnable)
		{
			return false;
		}
		if (PtInControl(input.position))
		{
			return true;
		}
		return false;
	}
}
