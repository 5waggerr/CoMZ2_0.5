using UnityEngine;

public class BankUIEvent : MonoBehaviour
{
	// 0x144090
	private void Start()
	{
	}

	// 0x1440bc
	private void Update()
	{
	}

	// 0x1440e8
	public void OnButtonClickBackEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickBackEvent");
			MainViewController.Instance.BackPanel();
		}
	}

	// 0x144170
	public void OnButtonClickBuyEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickBuyEvent");
		}
	}
}
