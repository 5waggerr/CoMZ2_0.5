using UnityEngine;

public class TaskUIEvent : MonoBehaviour
{
	// 0x15fd10
	private void Start()
	{
	}

	// 0x15fd3c
	private void Update()
	{
	}

	// 0x15fd68
	private void OnButtonClickBackEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickBackEvent");
		}
		else if (eventType == 1)
		{
			control.transform.localScale = new Vector3(0.8f, 0.8f, control.transform.localScale.z);
		}
		else if (eventType == 2)
		{
			control.transform.localScale = new Vector3(1f, 1f, control.transform.localScale.z);
		}
	}

	// 0x15ffd4
	private void OnButtonClickAddEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickAddEvent");
			MainViewController.Instance.ShowBankPanel();
		}
	}

	// 0x16005c
	private void OnButtonClickMainEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickMainEvent");
		}
		else if (eventType == 1)
		{
			control.transform.localScale = new Vector3(0.8f, 0.8f, control.transform.localScale.z);
		}
		else if (eventType == 2)
		{
			control.transform.localScale = new Vector3(1f, 1f, control.transform.localScale.z);
		}
	}

	// 0x1602c8
	private void OnButtonClickStartEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickStartEvent");
		}
		else if (eventType == 1)
		{
			control.transform.localScale = new Vector3(0.8f, 0.8f, control.transform.localScale.z);
		}
		else if (eventType == 2)
		{
			control.transform.localScale = new Vector3(1f, 1f, control.transform.localScale.z);
		}
	}

	// 0x160534
	private void OnButtonClickTaskPanelCloseEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickTaskPanelCloseEvent");
			TaskViewController.Instance.ShowTaskPanel(false);
		}
		else if (eventType == 1)
		{
			control.transform.localScale = new Vector3(0.8f, 0.8f, control.transform.localScale.z);
		}
		else if (eventType == 2)
		{
			control.transform.localScale = new Vector3(1f, 1f, control.transform.localScale.z);
		}
	}
}
