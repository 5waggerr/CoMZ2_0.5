using UnityEngine;

public class DailyRecordUIEvent : MonoBehaviour
{
	// 0x144de8
	private void Start()
	{
	}

	// 0x144e14
	private void Update()
	{
	}

	// 0x144e40
	private void OnButtonClickCloseEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickCloseEvent");
			MainViewController.Instance.HidePanels();
		}
	}

	// 0x144ec8
	private void OnButtonClickPageLeftEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickPageLeftEvent");
			control.gameObject.transform.parent.Find("ScrollViewDailyRecords").GetComponent<TUIPageFrameEx>().Backward(0f);
		}
	}

	// 0x144fbc
	private void OnButtonClickPageRightEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickPageRightEvent");
			control.gameObject.transform.parent.Find("ScrollViewDailyRecords").GetComponent<TUIPageFrameEx>().Forward(0f);
		}
	}
}
