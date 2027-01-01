public class TUIValueAnim : TUIAnimation
{
	protected float m_fBeginValue;

	public float m_fEndValue;

	private float m_fDeltaValue;

	// 0x14a60
	private void Awake()
	{
		m_fDeltaValue = m_fEndValue - m_fBeginValue;
	}

	// 0x14aa8
	protected override void DoUpdate(float deltaTime)
	{
		float value = Algorithm.Lerp(m_method, m_fBeginValue, m_fEndValue, m_fDeltaValue, m_fTime, deltaTime, m_fTimeLength);
		if (m_bFinished)
		{
			value = ((!m_bPingPong) ? m_fEndValue : m_fBeginValue);
		}
		OnValueUpdate(value);
	}

	// 0x14bc0
	protected virtual void OnValueUpdate(float value)
	{
	}
}
