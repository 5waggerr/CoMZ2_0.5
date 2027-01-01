using UnityEngine;

public class SettingsUIEvent : MonoBehaviour
{
	// 0x15f478
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
	}

	// 0x15f4b4
	private void Start()
	{
	}

	// 0x15f4e0
	private void Update()
	{
	}

	// 0x15f50c
	private void OnButtonClickBackEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			MainViewController.Instance.BackPanel();
		}
	}

	// 0x15f580
	private void OnButtonClickMusicOnOffEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 1)
		{
			Debug.Log("OnButtonClickMusicOnOffEvent Down");
		}
		else if (eventType == 2)
		{
			Debug.Log("OnButtonClickMusicOnOffEvent Up");
		}
		EventCenter.Instance.Publish(this, new UIDataEvent.EventTellSwitch("eventmusic", control.gameObject.transform.GetComponent<TUIButtonPush>().m_bPressed));
	}

	// 0x15f6b0
	private void OnButtonClickSoundOnOffEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 1)
		{
			Debug.Log("OnButtonClickSoundOnOffEvent Down");
		}
		else if (eventType == 2)
		{
			Debug.Log("OnButtonClickSoundOnOffEvent Up");
		}
		EventCenter.Instance.Publish(this, new UIDataEvent.EventTellSwitch("eventsound", control.gameObject.transform.GetComponent<TUIButtonPush>().m_bPressed));
	}

	// 0x15f7e0
	private void OnButtonClickShareEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickShareEvent");
		}
	}

	// 0x15f848
	private void OnButtonClickReviewEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickReviewEvent");
		}
	}

	// 0x15f8b0
	private void OnButtonClickSupportEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickSupportEvent");
		}
	}

	// 0x15f918
	private void OnButtonClickCreditsEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickCreditsEvent");
		}
	}
}
