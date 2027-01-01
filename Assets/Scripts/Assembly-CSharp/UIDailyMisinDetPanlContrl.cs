using System;
using UnityEngine;

public class UIDailyMisinDetPanlContrl : UIMisnDetlPanlContrl
{
	public UIMapPanelController m_mapPanel;

	public TUIButtonClick m_btnStart;

	public TUILabel m_labNormBtnStart;

	public TUILabel m_labPresBtnStart;

	public TUILabel m_labDisStartBtn;

	public TUIMeshSprite m_easyHighLight;

	public TUIMeshSprite m_generalHighLight;

	private bool m_isUpdtCDTime;

	private double m_preFramCDSecds;

	private double m_curFramCDSecds;

	// 0x1562d0
	private void Awake()
	{
		EventCenter.Instance.Register<UIDataEvent.EventDailyMisnSelectDiffComp>(SelectDiffComp);
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(DoExprsData);
	}

	// 0x1563dc
	private void Start()
	{
	}

	// 0x156408
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventDailyMisnSelectDiffComp>(SelectDiffComp);
	}

	// 0x1564a4
	private void Update()
	{
		if (m_isUpdtCDTime)
		{
			m_curFramCDSecds -= Time.deltaTime;
			if (m_curFramCDSecds < 0.0)
			{
				m_isUpdtCDTime = false;
				m_mapPanel.Connect();
			}
			if (m_preFramCDSecds - m_curFramCDSecds >= 1.0)
			{
				m_preFramCDSecds = m_curFramCDSecds;
				m_labDisStartBtn.Text = TimeSpan.FromSeconds((int)m_curFramCDSecds).ToString();
			}
		}
	}

	// 0x1565cc
	public override void ExprsData()
	{
		if (m_misnData.m_photo != string.Empty)
		{
			m_photo.texture = m_misnData.m_photo;
		}
		if (m_misnData.m_photo1 != string.Empty)
		{
			m_photo1.texture = m_misnData.m_photo1;
		}
		if (m_misnData.m_diff == MisnDiff.DIFF_EASY)
		{
			m_easyHighLight.gameObject.SetActive(true);
			m_generalHighLight.gameObject.SetActive(false);
		}
		else if (m_misnData.m_diff == MisnDiff.DIFF_GENE)
		{
			m_easyHighLight.gameObject.SetActive(false);
			m_generalHighLight.gameObject.SetActive(true);
		}
		base.ExprsData();
	}

	// 0x156724
	private void DoExprsData(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (pEvent.GetUISenderName() != "dailyMissionDetail")
		{
			return;
		}
		UIGameData gameData = pEvent.GetGameData();
		if (!(pEvent.GetEventName() == "eventmission"))
		{
			return;
		}
		for (int i = 0; i < gameData.MisnData.Count; i++)
		{
			if (gameData.MisnData[i].m_type == MisnType.DAIL)
			{
				m_misnData = gameData.MisnData[i];
				ExprsData();
				break;
			}
		}
	}

	// 0x156814
	public void OnConnectFinish()
	{
		if (GameData.Instance.EnableDailyMission() == GameData.DailyMissionStatus.Disenable)
		{
			m_btnStart.Disable(true);
			m_isUpdtCDTime = true;
			double totalSeconds = (GameData.Instance.next_cd_date - GameData.Instance.last_checked_date_now).TotalSeconds;
			m_curFramCDSecds = totalSeconds;
			m_preFramCDSecds = totalSeconds;
			m_labDisStartBtn.Text = TimeSpan.FromSeconds(m_curFramCDSecds).ToString();
		}
		else
		{
			m_btnStart.Disable(false);
			m_labPresBtnStart.Text = "START";
			m_labNormBtnStart.Text = "START";
		}
	}

	// 0x1569fc
	private void SeletctDiff(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			if (control.name == "Easy")
			{
				EventCenter.Instance.Publish(this, new UIDataEvent.EventDailyMisnSelectDiff(MisnDiff.DIFF_EASY));
			}
			else if (control.name == "General")
			{
				EventCenter.Instance.Publish(this, new UIDataEvent.EventDailyMisnSelectDiff(MisnDiff.DIFF_GENE));
			}
		}
	}

	// 0x156b3c
	private void SelectDiffComp(object sender, UIDataEvent.EventDailyMisnSelectDiffComp pEvent)
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventmission", "dailyMissionDetail"));
	}
}
