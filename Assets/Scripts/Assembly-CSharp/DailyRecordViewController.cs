using System.Collections.Generic;
using UnityEngine;

public class DailyRecordViewController : MonoBehaviour
{
	public GameObject m_scoll_view_daily_records;

	public GameObject m_view_single_daily_record;

	// 0x1450e4
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ParseDataDailyRecord);
	}

	// 0x145190
	private void Start()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventdailyrecord", "dailyrecord"));
	}

	// 0x145238
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(ParseDataDailyRecord);
	}

	// 0x1452d4
	private void Update()
	{
	}

	// 0x145300
	private void ParseDataDailyRecord(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (!(pEvent.GetUISenderName() != "dailyrecord"))
		{
			UIGameData gameData = pEvent.GetGameData();
			if (pEvent.GetEventName() == "eventdailyrecord")
			{
				List<UIDailyRecordData> dailyRecordData = gameData.GetDailyRecordData();
				for (int i = 0; i < dailyRecordData.Count; i++)
				{
				}
			}
		}
	}
}
