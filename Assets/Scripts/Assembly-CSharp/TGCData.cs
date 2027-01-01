using UnityEngine;

public class TGCData : MonoBehaviour
{
	public GameObject m_lab_token;

	public GameObject m_lab_gold;

	public GameObject m_lab_crystal;

	private static TGCData m_instance;

	// 0x14067c
	public static TGCData Instance()
	{
		return m_instance;
	}

	// 0x1406b4
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(DoDisplay);
	}

	// 0x140760
	private void Start()
	{
		m_instance = this;
		GetPlayerData();
	}

	// 0x1407a8
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(DoDisplay);
	}

	// 0x140844
	public void GetPlayerData()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventplayer", "TGCData"));
	}

	// 0x1408ec
	public void Display(int token_value, int gold_value, int crystal_value)
	{
		m_lab_token.GetComponent<TUILabel>().Text = token_value.ToString();
		m_lab_gold.GetComponent<TUILabel>().Text = gold_value.ToString();
		m_lab_crystal.GetComponent<TUILabel>().Text = crystal_value.ToString();
	}

	// 0x1409e4
	public void DoDisplay(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (!(pEvent.GetUISenderName() != "TGCData"))
		{
			UIGameData gameData = pEvent.GetGameData();
			if (pEvent.GetEventName() == "eventplayer")
			{
				UIPlayerData playerData = gameData.GetPlayerData();
				UIGlobal.PlayerData = playerData;
				m_lab_token.GetComponent<TUILabel>().Text = playerData.m_token.ToString();
				m_lab_gold.GetComponent<TUILabel>().Text = playerData.m_gold.ToString();
				m_lab_crystal.GetComponent<TUILabel>().Text = playerData.m_crystal.ToString();
			}
		}
	}
}
