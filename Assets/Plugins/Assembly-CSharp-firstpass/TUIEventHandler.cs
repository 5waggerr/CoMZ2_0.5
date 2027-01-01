using UnityEngine;

public class TUIEventHandler : MonoBehaviour, TUIHandler
{
	[SerializeField]
	protected TUI[] targets;

	// 0x3f528
	private void Awake()
	{
		if (targets == null)
		{
			return;
		}
		for (int i = 0; i < targets.Length; i++)
		{
			if (targets[i] != null)
			{
				targets[i].SetHandler(this);
			}
		}
	}

	// 0x3f5c8
	public virtual void HandleEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (control.invokeOnEvent)
		{
			TUITool.TUIControlEventInvoke(control, control, eventType, wparam, lparam, data);
		}
	}
}
