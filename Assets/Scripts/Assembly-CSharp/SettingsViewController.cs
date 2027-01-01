using UnityEngine;

public class SettingsViewController : MonoBehaviour
{
	public GameObject m_push_button_music;

	public GameObject m_push_button_sound;

	// 0x15f9b4
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ParseDataSettings);
	}

	// 0x15fa60
	private void Start()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventenvironment", "settings"));
	}

	// 0x15fb08
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(ParseDataSettings);
	}

	// 0x15fba4
	private void Update()
	{
	}

	// 0x15fbd0
	private void ParseDataSettings(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (pEvent.GetUISenderName() != "settings")
		{
			return;
		}
		UIGameData gameData = pEvent.GetGameData();
		if (pEvent.GetEventName() == "eventenvironment")
		{
			UIEnvironmentData environmentData = gameData.GetEnvironmentData();
			if (m_push_button_music != null)
			{
				m_push_button_music.GetComponent<TUIButtonPush>().m_bPressed = environmentData.m_switch_music;
			}
			if (m_push_button_sound != null)
			{
				m_push_button_sound.GetComponent<TUIButtonPush>().m_bPressed = environmentData.m_switch_sound;
			}
		}
	}
}
