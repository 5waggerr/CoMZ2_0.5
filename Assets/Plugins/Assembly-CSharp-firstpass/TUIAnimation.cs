using UnityEngine;

public class TUIAnimation : MonoBehaviour
{
	public enum Method
	{
		Line = 0,
		Damped = 1,
		ExponentialOut = 2,
		ExponentialIn = 3,
		SineIn = 4,
		SineOut = 5,
		SineInAndOut = 6
	}

	public string m_strName;

	public bool m_bLoop;

	public bool m_bPingPong;

	public Method m_method;

	public float m_fTimeLength;

	protected float m_fTime;

	public bool m_bFinished;

	// 0x13d24
	protected float m_fDirection = 1f;

	// 0x13d70
	private void Update()
	{
		if (m_bFinished)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		m_fTime += deltaTime * m_fDirection;
		if (!m_bLoop)
		{
			if (!m_bPingPong)
			{
				if (m_fTime >= m_fTimeLength)
				{
					m_bFinished = true;
				}
			}
			else if (m_fTime >= m_fTimeLength)
			{
				m_fTime = m_fTimeLength;
				m_fDirection *= -1f;
			}
			else if (m_fTime <= 0f)
			{
				m_bFinished = true;
			}
		}
		else if (!m_bPingPong)
		{
			if (m_fTime >= m_fTimeLength)
			{
				m_fTime = 0f;
			}
		}
		else if (m_fTime >= m_fTimeLength)
		{
			m_fTime = m_fTimeLength;
			m_fDirection *= -1f;
		}
		else if (m_fTime <= 0f)
		{
			m_fTime = 0f;
			m_fDirection *= -1f;
		}
		DoUpdate(deltaTime);
	}

	// 0x13fdc
	protected virtual void DoUpdate(float deltaTime)
	{
	}

	// 0x1400c
	public virtual void UpdateImmdietly()
	{
		m_fTimeLength = m_fTime;
		DoUpdate(m_fTime);
		m_bFinished = true;
	}
}
