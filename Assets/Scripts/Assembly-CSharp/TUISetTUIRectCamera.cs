using UnityEngine;

[RequireComponent(typeof(TUIRect))]
public class TUISetTUIRectCamera : MonoBehaviour
{
	// 0x16ccc8
	private void Awake()
	{
		TUIRect component = GetComponent<TUIRect>();
		if (component.currentCamera == null)
		{
			TUI component2 = transform.root.GetComponent<TUI>();
			if (component2 != null)
			{
				component.currentCamera = component2.Camera.GetComponent<Camera>();
			}
		}
	}
}
