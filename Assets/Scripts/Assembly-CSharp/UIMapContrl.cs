using System.Collections.Generic;
using UnityEngine;

public class UIMapContrl : MonoBehaviour
{
	private static UIMapContrl m_inst;

	private List<UIHeroData> m_herosData;

	public GameObject m_mask;

	// 0x156bec
	private List<UIMainPanelControllerB> m_panels = new List<UIMainPanelControllerB>(5);

	public UIPrimMisnDetlPanlContrl m_primMisnDetlPanlContrl;

	public UISecdMisnDetlPanlContrl m_secdMisnDetPanlContrl;

	public UIDailyMisinDetPanlContrl m_dailyMisinDetPanlContrl;

	public UIDailMisinConnPanlContrl m_dailMisinConnPanlContrl;

	public static UIMapContrl Inst
	{
		// 0x156c6c
		get
		{
			return m_inst;
		}
	}

	public List<UIHeroData> HerosData
	{
		// 0x156ca4
		get
		{
			return m_herosData;
		}
	}

	// 0x156cd8
	private void Awake()
	{
		m_inst = this;
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ExpressData);
	}

	// 0x156d9c
	private void Start()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventhero", "mapcontroller"));
		m_panels.Add(m_primMisnDetlPanlContrl);
		m_panels.Add(m_secdMisnDetPanlContrl);
		m_panels.Add(m_dailyMisinDetPanlContrl);
		m_panels.Add(m_dailMisinConnPanlContrl);
		m_mask.SetActive(false);
		HidePanels();
	}

	// 0x156eb0
	private void ExpressData(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (!(pEvent.GetUISenderName() != "mapcontroller"))
		{
			m_herosData = pEvent.GetGameData().GetHeroData();
		}
	}

	// 0x156f24
	public void ShowPanel(int param)
	{
		switch (param)
		{
		case 0:
			m_primMisnDetlPanlContrl.Show();
			break;
		case 1:
			m_secdMisnDetPanlContrl.Show();
			break;
		case 2:
			m_dailyMisinDetPanlContrl.Show();
			break;
		case 3:
			m_dailMisinConnPanlContrl.Show();
			break;
		}
		ShowMask(true);
	}

	// 0x156ff4
	public void ShowMask(bool param)
	{
		m_mask.SetActive(param);
	}

	// 0x15703c
	public void HidePanels()
	{
		foreach (UIMainPanelControllerB panel in m_panels)
		{
			panel.Hide();
		}
		m_mask.SetActive(false);
	}

	// 0x157198
	private void Update()
	{
	}
}
