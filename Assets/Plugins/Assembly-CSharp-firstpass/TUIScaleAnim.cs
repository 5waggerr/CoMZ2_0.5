using UnityEngine;

public class TUIScaleAnim : TUIValueAnim
{
	// 0x1435c
	private void Start()
	{
		base.transform.localScale = new Vector3(m_fBeginValue, m_fBeginValue, m_fBeginValue);
	}

	// 0x14424
	protected override void OnValueUpdate(float value)
	{
		base.transform.localScale = new Vector3(value, value, value);
	}
}
