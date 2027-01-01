using UnityEngine;

[AddComponentMenu("TUI/Control/TUIScaleThumb")]
public class TUIScaleThumb : TUINeedUpdateBase
{
	public GameObject lThumb;

	public GameObject mThumb;

	public GameObject rThumb;

	public TUISliderEx tNSlider;

	private TUIRect lSize;

	private TUIRect mSize;

	private TUIRect rSize;

	public float factor;

	private float realFactor;

	public float space;

	private float tempSpace;

	private float drift;

	private float sliderWidth;

	private float sliderHeight;

	private float rectx;

	private float recty;

	private TUISliderEx.Direction direction;

	private Vector3 lpos;

	private Vector3 mpos;

	private Vector3 mscale;

	private Vector3 rpos;

	private Vector3 temLpos;

	private Vector3 temMpos;

	private Vector3 temMscale;

	private Vector3 temRpos;

	private Vector2 sliderRect;

	// 0x163e48
	[SerializeField]
	private Vector2 size = new Vector2(0f, 0f);

	private Rect rectWorld = new Rect(0f, 0f, 0f, 0f);

	public Vector2 Size
	{
		// 0x163fd8
		get
		{
			return size;
		}
		// 0x164034
		set
		{
			if (value != size)
			{
				size = value;
				UpdateRect();
			}
		}
	}

	public float RealFactor
	{
		// 0x1640b4
		get
		{
			return realFactor;
		}
		// 0x1640f4
		set
		{
			realFactor = value;
		}
	}

	public float TempSpace
	{
		// 0x164138
		get
		{
			return tempSpace;
		}
		// 0x164178
		set
		{
			tempSpace = value;
		}
	}

	// 0x1641bc
	public new void Awake()
	{
		base.Awake();
		UpdateRect();
	}

	// 0x1641f8
	private void Start()
	{
	}

	// 0x164224
	public void initThumbData()
	{
		realFactor = Mathf.Clamp01(factor);
		space = Mathf.Max(0f, space);
		tempSpace = space;
		direction = tNSlider.sliderDirection;
		if (mThumb != null)
		{
			mSize = mThumb.GetComponent<TUIRect>();
			mpos = (temMpos = new Vector3(0f, 0f, mThumb.transform.localPosition.z));
			mThumb.transform.localPosition = mpos;
			mscale = mThumb.transform.localScale;
			temMscale = mscale;
		}
		if (lThumb != null)
		{
			lSize = lThumb.GetComponent<TUIRect>();
			if (direction == TUISliderEx.Direction.Horizontal)
			{
				lpos.x = mpos.x - mSize.Size.x * 0.5f - space - lSize.Size.x * 0.5f;
			}
			else
			{
				lpos.y = mpos.y - mSize.Size.y * 0.5f - space - lSize.Size.y * 0.5f;
			}
			lThumb.transform.localPosition = lpos;
			temLpos = lpos;
		}
		if (rThumb != null)
		{
			rSize = rThumb.GetComponent<TUIRect>();
			if (direction == TUISliderEx.Direction.Horizontal)
			{
				rpos.x = mpos.x + mSize.Size.x * 0.5f + space + rSize.Size.x * 0.5f;
			}
			else
			{
				rpos.y = mpos.y + mSize.Size.y * 0.5f + space + rSize.Size.y * 0.5f;
			}
			rThumb.transform.localPosition = rpos;
			temRpos = rpos;
		}
		if (tNSlider != null)
		{
			sliderWidth = tNSlider.size.x;
			sliderHeight = tNSlider.size.y;
			sliderRect = new Vector2(sliderWidth, sliderHeight);
		}
		UpdataThumbShape(realFactor);
	}

	// 0x164a9c
	public void UpdataThumbShape(float _factor)
	{
		if (lThumb != null && mThumb != null && rThumb != null)
		{
			AllSliderExists(_factor);
		}
		else if (lThumb != null && mThumb != null && rThumb == null)
		{
			LeftThumbExists(_factor);
		}
		else if (lThumb == null && mThumb != null && rThumb != null)
		{
			RightThumbExists(_factor);
		}
		else if (mThumb != null && rThumb == null && lThumb == null)
		{
			OnlyMidThumbExists(_factor);
		}
	}

	// 0x164c38
	public void Update()
	{
		factor = Mathf.Clamp01(factor);
		if (realFactor != factor)
		{
			realFactor = factor;
			DataFallBack(true);
			UpdataThumbShape(realFactor);
			tNSlider.Set(tNSlider.rawValue, this);
		}
		if (NeedUpdate)
		{
			NeedUpdate = false;
			UpdateRect();
		}
	}

	// 0x164d34
	private void DataFallBack(bool flag)
	{
		sliderWidth = sliderRect.x;
		sliderHeight = sliderRect.y;
		lpos = temLpos;
		mpos = temMpos;
		rpos = temRpos;
		if (flag)
		{
			mscale = temMscale;
		}
	}

	// 0x164e78
	public void UpdateRect()
	{
		float num = size.x / 2f;
		float num2 = size.y / 2f;
		Vector3[] array = new Vector3[4]
		{
			transform.TransformPoint(-num, num2, 0f),
			transform.TransformPoint(num, num2, 0f),
			transform.TransformPoint(num, -num2, 0f),
			transform.TransformPoint(-num, -num2, 0f)
		};
		rectWorld = new Rect(0f, 0f, 0f, 0f);
		rectWorld.xMin = Mathf.Min(array[0].x, array[2].x);
		rectWorld.xMax = Mathf.Max(array[0].x, array[2].x);
		rectWorld.yMin = Mathf.Min(array[0].y, array[2].y);
		rectWorld.yMax = Mathf.Max(array[0].y, array[2].y);
	}

	// 0x165498
	public Rect GetRectLocal(Transform x)
	{
		Vector3 v = new Vector3(rectWorld.xMin, rectWorld.yMin, 0f);
		Vector3 v2 = new Vector3(rectWorld.xMax, rectWorld.yMax, 0f);
		v = x.worldToLocalMatrix.MultiplyPoint3x4(v);
		v2 = x.worldToLocalMatrix.MultiplyPoint3x4(v2);
		return new Rect(v.x, v.y, v2.x - v.x, v2.y - v.y);
	}

	// 0x165780
	public static Rect RectIntersect(Rect rect1, Rect rect2)
	{
		float num = Mathf.Max(rect1.xMin, rect2.xMin);
		float num2 = Mathf.Min(rect1.xMax, rect2.xMax);
		float num3 = Mathf.Max(rect1.yMin, rect2.yMin);
		float num4 = Mathf.Min(rect1.yMax, rect2.yMax);
		float num5 = num2 - num;
		float num6 = num4 - num3;
		if (num5 < 0f)
		{
			num5 = 0f;
		}
		if (num6 < 0f)
		{
			num6 = 0f;
		}
		return new Rect(num, num3, num5, num6);
	}

	// 0x165b88
	public void OnDrawGizmos()
	{
		float num = size.x / 2f;
		float num2 = size.y / 2f;
		Vector3[] array = new Vector3[4]
		{
			transform.TransformPoint(-num, num2, 0f),
			transform.TransformPoint(num, num2, 0f),
			transform.TransformPoint(num, -num2, 0f),
			transform.TransformPoint(-num, -num2, 0f)
		};
		Gizmos.color = Color.white;
		Gizmos.DrawLine(array[0], array[1]);
		Gizmos.DrawLine(array[1], array[2]);
		Gizmos.DrawLine(array[2], array[3]);
		Gizmos.DrawLine(array[3], array[0]);
		Gizmos.DrawLine(array[0], array[2]);
	}

	// 0x1661fc
	public void OnDrawGizmosSelected()
	{
		float num = size.x / 2f;
		float num2 = size.y / 2f;
		Vector3[] array = new Vector3[4]
		{
			transform.TransformPoint(-num, num2, 0f),
			transform.TransformPoint(num, num2, 0f),
			transform.TransformPoint(num, -num2, 0f),
			transform.TransformPoint(-num, -num2, 0f)
		};
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(array[0], array[1]);
		Gizmos.DrawLine(array[1], array[2]);
		Gizmos.DrawLine(array[2], array[3]);
		Gizmos.DrawLine(array[3], array[0]);
		Gizmos.DrawLine(array[0], array[2]);
	}

	// 0x166870
	private void LeftThumbExists(float _factor)
	{
		if (direction == TUISliderEx.Direction.Horizontal)
		{
			float x = lSize.Size.x;
			float x2 = mSize.Size.x;
			float num = _factor * (sliderWidth - x - space) / x2;
			mscale.x = num;
			if (num < 1f)
			{
				lpos.x += x2 * (1f - num) / 2f;
			}
			else
			{
				lpos.x -= x2 * (num - 1f) / 2f;
			}
			mThumb.transform.localScale = mscale;
			rectx = space + x + x2 * num;
			recty = Mathf.Max(lSize.Size.y, mSize.Size.y);
			drift = (rectx - x2 * num) * 0.5f;
			lpos.x += drift;
			mpos.x += drift;
			lThumb.transform.localPosition = lpos;
			mThumb.transform.localPosition = mpos;
		}
		else
		{
			float y = lSize.Size.y;
			float y2 = mSize.Size.y;
			float num2 = _factor * (sliderHeight - y - space) / y2;
			mscale.y = num2;
			if (num2 < 1f)
			{
				lpos.y += y2 * (1f - num2) / 2f;
			}
			else
			{
				lpos.y -= y2 * (num2 - 1f) / 2f;
			}
			mThumb.transform.localScale = mscale;
			rectx = Mathf.Max(lSize.Size.x, mSize.Size.x);
			recty = space + y + y2 * num2;
			drift = (recty - y2 * num2) * 0.5f;
			lpos.y += drift;
			mpos.y += drift;
			lThumb.transform.localPosition = lpos;
			mThumb.transform.localPosition = mpos;
		}
		transform.GetComponent<TUIScaleThumb>().Size = new Vector2(rectx, recty);
	}

	// 0x167104
	private void RightThumbExists(float _factor)
	{
		if (direction == TUISliderEx.Direction.Horizontal)
		{
			float x = rSize.Size.x;
			float x2 = mSize.Size.x;
			float num = _factor * (sliderWidth - x - space) / x2;
			mscale.x = num;
			if (num < 1f)
			{
				rpos.x -= x2 * (1f - num) / 2f;
			}
			else
			{
				rpos.x += x2 * (num - 1f) / 2f;
			}
			mThumb.transform.localScale = mscale;
			recty = Mathf.Max(mSize.Size.y, rSize.Size.y);
			rectx = x + space + x2 * num;
			drift = (rectx - x2 * num) * 0.5f;
			rpos.x -= drift;
			mpos.x -= drift;
			rThumb.transform.localPosition = rpos;
			mThumb.transform.localPosition = mpos;
		}
		else
		{
			float y = rSize.Size.y;
			float y2 = mSize.Size.y;
			float num2 = _factor * (sliderHeight - y - space) / y2;
			mscale.y = num2;
			if (num2 < 1f)
			{
				rpos.y -= y2 * (1f - num2) / 2f;
			}
			else
			{
				rpos.y += y2 * (num2 - 1f) / 2f;
			}
			mThumb.transform.localScale = mscale;
			rectx = Mathf.Max(mSize.Size.x, rSize.Size.x);
			recty = space + y + y2 * num2;
			drift = (recty - y2 * num2) * 0.5f;
			rpos.y -= drift;
			mpos.y -= drift;
			rThumb.transform.localPosition = rpos;
			mThumb.transform.localPosition = mpos;
		}
		Size = new Vector2(rectx, recty);
	}

	// 0x16798c
	private void OnlyMidThumbExists(float _factor)
	{
		if (direction == TUISliderEx.Direction.Horizontal)
		{
			float x = mSize.Size.x;
			float num = _factor * sliderWidth / x;
			mscale.x = num;
			mThumb.transform.localScale = mscale;
			rectx = x * num;
			recty = mSize.Size.y;
		}
		else
		{
			float y = mSize.Size.y;
			rectx = mSize.Size.x;
			float num2 = _factor * sliderHeight / y;
			mscale.y = num2;
			mThumb.transform.localScale = mscale;
			recty = y * num2;
		}
		transform.GetComponent<TUIScaleThumb>().Size = new Vector2(rectx, recty);
	}

	// 0x167ca8
	private void AllSliderExists(float _factor)
	{
		if (direction == TUISliderEx.Direction.Horizontal)
		{
			float x = lSize.Size.x;
			float x2 = mSize.Size.x;
			float x3 = rSize.Size.x;
			float num = _factor * (sliderWidth - x - x3 - space * 2f) / x2;
			mscale.x = num;
			drift = (x3 - x) * 0.5f;
			if (num < 1f)
			{
				lpos.x = lpos.x + tempSpace - space + x2 * (1f - num) / 2f;
				rpos.x = rpos.x - tempSpace + space - x2 * (1f - num) / 2f;
			}
			else
			{
				lpos.x = lpos.x + tempSpace - space - x2 * (num - 1f) / 2f;
				rpos.x = rpos.x - tempSpace + space + x2 * (num - 1f) / 2f;
			}
			mpos.x -= drift;
			lpos.x -= drift;
			rpos.x -= drift;
			mThumb.transform.localPosition = mpos;
			mThumb.transform.localScale = mscale;
			lThumb.transform.localPosition = lpos;
			rThumb.transform.localPosition = rpos;
			rectx = space * 2f + x3 + x + x2 * num;
			recty = Mathf.Max(lSize.Size.y, mSize.Size.y, rSize.Size.y);
		}
		else
		{
			float y = lSize.Size.y;
			float y2 = mSize.Size.y;
			float y3 = rSize.Size.y;
			float num2 = _factor * (sliderHeight - y - y3 - space * 2f) / y2;
			mscale.y = num2;
			drift = (y3 - y) * 0.5f;
			if (num2 < 1f)
			{
				lpos.y = lpos.y + tempSpace - space + y2 * (1f - num2) / 2f;
				rpos.y = rpos.y + tempSpace - space - y2 * (1f - num2) / 2f;
			}
			else
			{
				lpos.y = lpos.y + tempSpace - space - y2 * (num2 - 1f) / 2f;
				rpos.y = rpos.y + tempSpace - space + y2 * (num2 - 1f) / 2f;
			}
			mpos.y -= drift;
			rpos.y -= drift;
			lpos.y -= drift;
			mThumb.transform.localScale = mscale;
			mThumb.transform.localPosition = mpos;
			lThumb.transform.localPosition = lpos;
			rThumb.transform.localPosition = rpos;
			rectx = Mathf.Max(lSize.Size.x, mSize.Size.x, rSize.Size.x);
			recty = space * 2f + y + y3 + y2 * num2;
		}
		Size = new Vector2(rectx, recty);
	}
}
