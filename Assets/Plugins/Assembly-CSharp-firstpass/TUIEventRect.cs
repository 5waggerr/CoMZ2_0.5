using UnityEngine;

public class TUIEventRect : TUIControlImpl
{
	public const int CommandBegin = 1;

	public const int CommandMove = 2;

	public const int CommandEnd = 3;

	public float minX;

	public float minY;

	// 0x176e4
	protected int fingerId = -1;

	protected Vector2 position = Vector2.zero;

	public OnInputHandle on_touch_event;

	// 0x177a4
	public override bool HandleInput(TUIInput input)
	{
		if (input.inputType == TUIInputType.Began)
		{
			if (PtInControl(input.position))
			{
				PostEvent(this, 1, 0f, 0f, input);
				if (on_touch_event != null)
				{
					on_touch_event(this, 1, 0f, 0f, input);
				}
				fingerId = input.fingerId;
				position = input.position;
				return true;
			}
			return false;
		}
		if (input.fingerId == fingerId)
		{
			if (input.inputType == TUIInputType.Moved)
			{
				float wparam = input.position.x - position.x;
				float lparam = input.position.y - position.y;
				position = input.position;
				PostEvent(this, 2, wparam, lparam, input);
				if (on_touch_event != null)
				{
					on_touch_event(this, 2, wparam, lparam, input);
				}
			}
			else if (input.inputType == TUIInputType.Ended)
			{
				fingerId = -1;
				position = Vector2.zero;
				PostEvent(this, 3, 0f, 0f, input);
				if (on_touch_event != null)
				{
					on_touch_event(this, 3, 0f, 0f, input);
				}
			}
			return false;
		}
		return false;
	}

	// 0x17e3c
	private void Start()
	{
		if (Mathf.Max(Screen.width, Screen.height) >= 960)
		{
			float num = (Screen.width - 960) / 2;
			float num2 = (Screen.height - 640) / 2;
			size.x += num;
			size.y += num2;
		}
	}
}
