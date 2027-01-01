using UnityEngine;

public class HonorRoomUIEvent : MonoBehaviour
{
	// 0x14cf40
	private void Start()
	{
	}

	// 0x14cf6c
	private void Update()
	{
	}

	// 0x14cf98
	private void OnButtonClickBackEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickBackEvent");
			MainViewController.Instance.HidePanels();
		}
	}

	// 0x14d020
	private void OnButtonClickMainEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickMainEvent");
		}
	}

	// 0x14d088
	private void OnButtonClickStartEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickStartEvent");
		}
	}

	// 0x14d0f0
	private void OnButtonClickAddGoldEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickAddGoldEvent");
		}
	}

	// 0x14d158
	private void OnButtonClickAddCrystalEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		Debug.Log("OnButtonClickAddCrystalEvent");
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickAddCrystalEvent");
		}
	}
}
