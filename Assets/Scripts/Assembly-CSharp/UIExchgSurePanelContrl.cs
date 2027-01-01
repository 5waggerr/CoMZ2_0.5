using UnityEngine;

public class UIExchgSurePanelContrl : MonoBehaviour
{
	private static UIExchgSurePanelContrl m_instance;

	// 0x1512a8
	private string m_exchgPurp = string.Empty;

	public TUILabel m_desp;

	private UIDataEvent.UI_CURRCY_TYPE m_exchgType;

	private UIDataEvent.UI_CURRCY_TYPE m_exchgdType;

	private int m_amount;

	public static UIExchgSurePanelContrl Instance
	{
		// 0x151318
		get
		{
			return m_instance;
		}
	}

	public string ExchgPurp
	{
		// 0x151350
		get
		{
			return m_exchgPurp;
		}
		// 0x151384
		set
		{
			m_exchgPurp = value;
		}
	}

	// 0x1513c0
	private void Start()
	{
		m_instance = this;
	}

	// 0x151404
	private void Update()
	{
	}

	// 0x151430
	public void Show()
	{
		transform.localPosition = new Vector3(0f, 0f, transform.localPosition.z);
		gameObject.SetActive(true);
	}

	// 0x151564
	public void Hide()
	{
		transform.localPosition = new Vector3(0f, 0f, transform.localPosition.z);
		gameObject.SetActive(false);
	}

	// 0x151698
	public void ExpressData(UIDataEvent.UI_CURRCY_TYPE exchag_type, UIDataEvent.UI_CURRCY_TYPE exchagd_type, int amount)
	{
		m_exchgType = exchag_type;
		m_exchgdType = exchagd_type;
		m_amount = amount;
		m_desp.Text = string.Format("{0} {1} exchange {2} {3}", exchag_type, amount, exchagd_type, UIGlobal.GetExchagdAmount(exchag_type, exchagd_type, amount));
	}

	// 0x151814
	private void OnButtonClickSureEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventExchgCurrcy(m_exchgPurp, m_exchgType, m_exchgdType, m_amount));
	}

	// 0x1518dc
	private void OnButtonClickCancelEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
	}
}
