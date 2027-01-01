using UnityEngine;

public class TUIControlManager : TUIControl
{
	private TUIHandler handler;

	// 0x2f508
	public void Initialize(int layer)
	{
		base.transform.localPosition = Vector3.zero;
		base.transform.localRotation = Quaternion.identity;
		base.transform.localScale = Vector3.one;
		SetControlsLayer(base.gameObject, layer);
	}

	// 0x2f5f0
	public void SetHandler(TUIHandler handler)
	{
		this.handler = handler;
	}

	// 0x2f62c
	public override void HandleEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (handler != null)
		{
			handler.HandleEvent(control, eventType, wparam, lparam, data);
		}
	}

	// 0x2f6ec
	private void SetControlsLayer(GameObject obj, int iLayer)
	{
		for (int i = 0; i < obj.transform.childCount; i++)
		{
			GameObject gameObject = obj.transform.GetChild(i).gameObject;
			gameObject.layer = iLayer;
			SetControlsLayer(gameObject, iLayer);
		}
	}
}
