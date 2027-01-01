using UnityEngine;

public class TUIRotateAnim : TUIValueAnim
{
	// 0x141b4
	private void Start()
	{
		m_fBeginValue = base.transform.eulerAngles.z;
	}

	// 0x14228
	protected override void OnValueUpdate(float value)
	{
		Vector3 eulerAngles = base.transform.eulerAngles;
		base.transform.eulerAngles = new Vector3(eulerAngles.x, eulerAngles.y, value);
	}
}
