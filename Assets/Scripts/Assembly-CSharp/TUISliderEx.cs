using UnityEngine;

[AddComponentMenu("TUI/Control/TUISliderEx")]
public class TUISliderEx : TUIControlImpl
{
	public enum Direction
	{
		Horizontal = 0,
		Vertical = 1
	}

	// 0x168ad4
	public static int OnSliderChange = 1;

	public Transform foreground;

	public Transform thumb;

	[SerializeField]
	protected Direction direction;

	// 0x168a50
	[SerializeField]
	public float rawValue = 1f;

	private float _rawValue = 1f;

	private float mStepValue = -1f;

	private TUIControl thumbControl;

	private TUIMeshSprite mSprite;

	private TUIRect showClip;

	private TUIScaleThumb thumbRect;

	private Vector3 lastPostion;

	private int fingerId = -1;

	public float sliderValue
	{
		// 0x168b10
		get
		{
			return mStepValue;
		}
		// 0x168b50
		set
		{
			if (thumbRect != null)
			{
				Set(value, thumbRect);
			}
			else
			{
				Set(value);
			}
		}
	}

	public Direction sliderDirection
	{
		// 0x168bdc
		get
		{
			return direction;
		}
		// 0x168c10
		set
		{
			direction = value;
		}
	}

	// 0x168c4c
	private void Start()
	{
		GameObject gameObject = new GameObject("ShowClip");
		gameObject.transform.parent = transform;
		if (direction == Direction.Horizontal)
		{
			gameObject.transform.localPosition = new Vector3(-size.x * 0.5f, 0f, 0f);
		}
		else
		{
			gameObject.transform.localPosition = new Vector3(0f, -size.y * 0.5f, 0f);
		}
		direction = direction;
		showClip = gameObject.AddComponent<TUIRect>();
		showClip.Size = size * 2f;
		if (foreground != null)
		{
			mSprite = foreground.GetComponent<TUIMeshSprite>();
			if (mSprite != null)
			{
				mSprite.m_showClipObj = showClip.gameObject;
				mSprite.NeedUpdate = true;
				mSprite.ForceUpdate();
			}
		}
		if (thumb != null)
		{
			thumbControl = thumb.GetComponent<TUIControl>();
			thumbRect = thumb.GetComponent<TUIScaleThumb>();
			_rawValue = rawValue;
			if (thumbRect != null)
			{
				thumbRect.initThumbData();
				Set(rawValue, thumbRect);
			}
		}
	}

	// 0x16905c
	public override bool HandleInput(TUIInput input)
	{
		if (input.inputType == TUIInputType.Began)
		{
			if (PtInControl(input.position))
			{
				UpdateDrag(input.position);
				fingerId = input.fingerId;
				if (thumbControl != null)
				{
					thumbControl.HandleInput(input);
				}
			}
			return false;
		}
		if (input.fingerId == fingerId)
		{
			if (input.inputType == TUIInputType.Moved)
			{
				UpdateDrag(input.position);
				if (thumbControl != null)
				{
					thumbControl.HandleInput(input);
				}
				return true;
			}
			if (thumbControl != null)
			{
				thumbControl.HandleInput(input);
			}
			fingerId = -1;
			return false;
		}
		return false;
	}

	// 0x1692cc
	private void Update()
	{
		if (thumbRect != null && _rawValue != rawValue)
		{
			_rawValue = rawValue;
			Set(rawValue, thumbRect, true);
		}
	}

	// 0x16935c
	private void UpdateDrag(Vector3 lastTouchPosition)
	{
		Vector3 vector = transform.worldToLocalMatrix.MultiplyPoint3x4(lastTouchPosition);
		if (thumbRect != null)
		{
			float input;
			if (direction == Direction.Horizontal)
			{
				input = (vector.x - (transform.localPosition.x - size.x * 0.5f + thumbRect.Size.x * 0.5f)) / (size.x - thumbRect.Size.x);
			}
			else
			{
				input = (vector.y - (transform.localPosition.y - size.y * 0.5f + thumbRect.Size.y * 0.5f)) / (size.y - thumbRect.Size.y);
			}
			Set(input, thumbRect, true);
		}
		else
		{
			float input2 = ((direction != Direction.Horizontal) ? (vector.y / size.y) : (vector.x / size.x)) + 0.5f;
			Set(input2, true);
		}
	}

	// 0x1696f8
	public void Set(float input, TUIScaleThumb rect, bool postEvent = false)
	{
		float num = Mathf.Clamp01(input);
		rawValue = num;
		Vector2 vector = showClip.Size;
		float num2 = size.x - rect.Size.x;
		float num3 = size.y - rect.Size.y;
		if (mStepValue != num)
		{
			mStepValue = num;
		}
		Vector3 one = Vector3.one;
		if (direction == Direction.Horizontal)
		{
			one.x *= mStepValue;
			vector.x = (rect.Size.x * 0.5f + rawValue * num2) * 2f;
			float x = rect.Size.x;
			float num4 = (size.x - rect.Size.x * 0.5f) * 2f;
			if (vector.x <= x)
			{
				vector.x = x;
			}
			else if (vector.x > num4)
			{
				vector.x = num4;
			}
		}
		else
		{
			one.y *= mStepValue;
			vector.y = (rect.Size.y * 0.5f + rawValue * num3) * 2f;
			float y = rect.Size.y;
			float num5 = (size.y - rect.Size.y * 0.5f) * 2f;
			if (vector.y < y)
			{
				vector.y = y;
			}
			else if (vector.y > num5)
			{
				vector.y = num5;
			}
		}
		showClip.Size = vector;
		if (mSprite != null)
		{
			mSprite.NeedUpdate = true;
			mSprite.ForceUpdate();
		}
		if (thumb != null)
		{
			Vector3 localPosition = thumb.localPosition;
			if (direction == Direction.Horizontal)
			{
				localPosition.x = showClip.transform.localPosition.x + showClip.Size.x * 0.5f;
			}
			else
			{
				localPosition.y = showClip.transform.localPosition.y + showClip.Size.y * 0.5f;
			}
			thumb.localPosition = localPosition;
		}
		if (postEvent)
		{
			PostEvent(this, OnSliderChange, rawValue, 0f, null);
		}
	}

	// 0x169e88
	private void Set(float input, bool postEvent = false)
	{
		float num = Mathf.Clamp01(input);
		rawValue = num;
		if (mStepValue == num)
		{
			return;
		}
		mStepValue = num;
		Vector3 one = Vector3.one;
		if (direction == Direction.Horizontal)
		{
			one.x *= mStepValue;
		}
		else
		{
			one.y *= mStepValue;
		}
		showClip.Size = new Vector2(one.x * size.x * 2f, one.y * size.y * 2f);
		if (mSprite != null)
		{
			mSprite.NeedUpdate = true;
			mSprite.ForceUpdate();
		}
		if (thumb != null)
		{
			Vector3 localPosition = thumb.localPosition;
			if (direction == Direction.Horizontal)
			{
				localPosition.x = showClip.transform.localPosition.x + showClip.Size.x * 0.5f;
			}
			else
			{
				localPosition.y = showClip.transform.localPosition.y + showClip.Size.y * 0.5f;
			}
			thumb.localPosition = localPosition;
		}
		if (postEvent)
		{
			PostEvent(this, OnSliderChange, rawValue, 0f, null);
		}
	}
}
