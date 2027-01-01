using System.Collections.Generic;
using UnityEngine;

public class HonorRoomViewController : MonoBehaviour
{
	public GameObject m_lab_token;

	public GameObject labGold;

	public GameObject labCrystal;

	public GameObject viewSingleHonor;

	public GameObject scrollListHonors;

	// 0x14d208
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ParseDataHonorRoom);
	}

	// 0x14d2b4
	private void Start()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventplayer", "honorroom"));
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventhonor", "honorroom"));
	}

	// 0x14d3d8
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(ParseDataHonorRoom);
	}

	// 0x14d474
	private void Update()
	{
	}

	// 0x14d4a0
	private void ParseDataHonorRoom(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (pEvent.GetUISenderName() != "honorroom")
		{
			return;
		}
		UIGameData gameData = pEvent.GetGameData();
		if (pEvent.GetEventName() == "eventplayer")
		{
			UIPlayerData playerData = gameData.GetPlayerData();
			m_lab_token.GetComponent<TUILabel>().Text = playerData.m_token.ToString();
			labGold.GetComponent<TUILabel>().Text = playerData.m_gold.ToString();
			labCrystal.GetComponent<TUILabel>().Text = playerData.m_crystal.ToString();
		}
		else if (pEvent.GetEventName() == "eventhonor")
		{
			List<UIHonorData> honorData = gameData.GetHonorData();
			for (int i = 0; i < honorData.Count; i++)
			{
				UIHonorData uIHonorData = honorData[i];
				GameObject gameObject = (GameObject)Object.Instantiate(viewSingleHonor);
				gameObject.SetActive(true);
				gameObject.transform.Find("Name").GetComponent<TUILabel>().Text = uIHonorData.m_name;
				gameObject.transform.Find("Decription").GetComponent<TUILabel>().Text = uIHonorData.m_description;
				scrollListHonors.GetComponent<TUIScrollList>().Add(gameObject.GetComponent<TUIControl>());
				TUIRect clipRect = scrollListHonors.transform.Find("clipRect").GetComponent<TUIRect>();
				gameObject.transform.GetComponent<TUIClipBinder>().SetClipRect(clipRect);
			}
		}
	}
}
