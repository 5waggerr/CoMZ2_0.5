using UnityEngine;

public class TUINeedUpdateBase : MonoBehaviour
{
	public bool updateForever;

	// 0x305c0
	private bool m_bNeedUpdate = true;

	public bool NeedUpdate
	{
		// 0x305fc
		get
		{
			if (updateForever)
			{
				m_bNeedUpdate = true;
			}
			return m_bNeedUpdate;
		}
		// 0x30640
		set
		{
			if (updateForever)
			{
				m_bNeedUpdate = true;
			}
			else
			{
				m_bNeedUpdate = value;
			}
		}
	}

	// 0x30690
	public void Awake()
	{
		m_bNeedUpdate = true;
	}
}
