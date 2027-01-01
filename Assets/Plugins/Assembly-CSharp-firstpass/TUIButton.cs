using UnityEngine;

public class TUIButton : TUIControlImpl
{
	public GameObject m_NormalObj;

	public GameObject m_PressObj;

	public GameObject m_DisableObj;

	public GameObject m_NormalLabelObj;

	public GameObject m_PressLabelObj;

	public GameObject m_DisableLabelObj;

	public bool m_bDisable;

	public bool m_bPressed;

	// 0x2cb9c
	protected int m_iFingerId = -1;

	// 0x2cbd8
	public void Start()
	{
		Show();
	}

	// 0x2cc18
	public override void Reset()
	{
		base.Reset();
		m_bDisable = false;
		m_bPressed = false;
		m_iFingerId = -1;
		Show();
	}

	// 0x2cc74
	public override void Activate(bool bActive)
	{
		base.gameObject.SetActive(bActive);
		if (bActive)
		{
			Show();
		}
	}

	// 0x2ccd8
	public virtual void Disable(bool bValue)
	{
		m_bDisable = bValue;
		Show();
	}

	// 0x2cd20
	public virtual void Show()
	{
		if (m_bDisable)
		{
			if (m_NormalObj != null)
			{
				m_NormalObj.SetActive(false);
			}
			if (m_PressObj != null)
			{
				m_PressObj.SetActive(false);
			}
			if (m_DisableObj != null)
			{
				m_DisableObj.SetActive(true);
			}
			if (m_NormalLabelObj != null)
			{
				m_NormalLabelObj.SetActive(false);
			}
			if (m_PressLabelObj != null)
			{
				m_PressLabelObj.SetActive(false);
			}
			if (m_DisableLabelObj != null)
			{
				m_DisableLabelObj.SetActive(true);
			}
		}
		else if (m_bPressed)
		{
			if (m_NormalObj != null)
			{
				m_NormalObj.SetActive(false);
			}
			if (m_PressObj != null)
			{
				m_PressObj.SetActive(true);
			}
			if (m_DisableObj != null)
			{
				m_DisableObj.SetActive(false);
			}
			if (m_NormalLabelObj != null)
			{
				m_NormalLabelObj.SetActive(false);
			}
			if (m_PressLabelObj != null)
			{
				m_PressLabelObj.SetActive(true);
			}
			if (m_DisableLabelObj != null)
			{
				m_DisableLabelObj.SetActive(false);
			}
		}
		else
		{
			if (m_NormalObj != null)
			{
				m_NormalObj.SetActive(true);
			}
			if (m_PressObj != null)
			{
				m_PressObj.SetActive(false);
			}
			if (m_DisableObj != null)
			{
				m_DisableObj.SetActive(false);
			}
			if (m_NormalLabelObj != null)
			{
				m_NormalLabelObj.SetActive(true);
			}
			if (m_PressLabelObj != null)
			{
				m_PressLabelObj.SetActive(false);
			}
			if (m_DisableLabelObj != null)
			{
				m_DisableLabelObj.SetActive(false);
			}
		}
	}
}
