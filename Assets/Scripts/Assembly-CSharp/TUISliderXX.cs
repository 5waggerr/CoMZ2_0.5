using UnityEngine;

[AddComponentMenu("TUI/Control/Slider")]
public class TUISliderXX : TUIControlImpl
{
	public enum Direction
	{
		Horizontal = 0,
		Vertical = 1
	}

	[SerializeField]
	protected bool updateForever;

	// 0x110ef0
	public static int OnSliderChange = 1;

	public Transform foreground;

	public Transform thumb;

	[SerializeField]
	protected Direction direction;

	// 0x110e84
	[SerializeField]
	protected float rawValue = 1f;

	private float mStepValue = -1f;

	private TUIControl thumbControl;

	private TUIMeshSprite mSprite;

	private TUIRect showClip;

	private Vector3 lastPostion;

	private int fingerId = -1;

	public float sliderValue
	{
		// 0x110f2c
		get
		{
			return mStepValue;
		}
		// 0x110f6c
		set
		{
			Set(value, true, false);
		}
	}

	public bool UpdateForever
	{
		// 0x110fc0
		get
		{
			return updateForever;
		}
		// 0x110ff4
		set
		{
			updateForever = value;
			if (null != showClip)
			{
				showClip.updateForever = updateForever;
			}
		}
	}

	// 0x11104c
	private void Awake()
	{
		GameObject gameObject = new GameObject("ShowClip");
		gameObject.transform.parent = base.transform;
		if (direction == Direction.Horizontal)
		{
			gameObject.transform.localPosition = new Vector3(size.x * -0.5f, 0f, 0f);
		}
		else
		{
			gameObject.transform.localPosition = new Vector3(0f, size.y * -0.5f, 0f);
		}
		showClip = gameObject.AddComponent<TUIRect>();
		showClip.Size = size * 2f;
		showClip.updateForever = updateForever;
		if (foreground != null)
		{
			mSprite = foreground.GetComponent<TUIMeshSprite>();
			if (null != mSprite)
			{
				mSprite.otherClips.Add(showClip);
				mSprite.ForceUpdate();
			}
		}
		if (null != thumb)
		{
			thumbControl = thumb.GetComponent<TUIControl>();
		}
	}

	// 0x1113c4
	public override bool HandleInput(TUIInput input)
	{
		if (input.inputType == TUIInputType.Began)
		{
			if (PtInControl(input.position))
			{
				UpdateDrag(input.position);
				fingerId = input.fingerId;
				if (null != thumbControl)
				{
					thumbControl.HandleInput(input);
				}
			}
			return false;
		}
		if (input.fingerId == fingerId)
		{
			if (input.inputType == TUIInputType.Moved || input.inputType == TUIInputType.Stationary)
			{
				UpdateDrag(input.position);
				if (null != thumbControl)
				{
					thumbControl.HandleInput(input);
				}
				return true;
			}
			if (null != thumbControl)
			{
				thumbControl.HandleInput(input);
			}
			fingerId = -1;
			return false;
		}
		return false;
	}

	// 0x111640
	private void Start()
	{
		Set(rawValue, true, false);
	}

	// 0x111690
	private void UpdateDrag(Vector3 lastTouchPosition)
	{
		Vector3 vector = base.transform.worldToLocalMatrix.MultiplyPoint3x4(lastTouchPosition);
		float num = (direction != Direction.Horizontal) ? (vector.y / size.y) : (vector.x / size.x);
		Set(num + 0.5f, false, true);
	}

	// 0x1117bc
	public void Set(float input, bool forceUpdate = true, bool postEvent = false)
	{
		float num = Mathf.Clamp01(input);
		rawValue = num;
		if (forceUpdate || mStepValue != num)
		{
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
			if (null != mSprite)
			{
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
}
