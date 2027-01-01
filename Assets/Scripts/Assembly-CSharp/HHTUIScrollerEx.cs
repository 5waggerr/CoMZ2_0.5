using System;
using UnityEngine;

public class HHTUIScrollerEx : TUIControlImpl
{
	public const int CommandBegin = 1;

	public const int CommandMove = 2;

	public const int CommandEnd = 3;

	public const int m_event_type_page_chag = 0;

	public GameObject scrollObject;

	public bool scroll_flip_x;

	public bool scroll_flip_y;

	// 0x13c88c
	public bool is_inertance = true;

	public float rangeXMin;

	public float rangeXMax;

	public float rangeYMin;

	public float rangeYMax;

	public float borderXMin;

	public float borderXMax;

	public float borderYMin;

	public float borderYMax;

	public float[] pageX;

	public float[] pageY;

	public float thresholdX = 3f;

	public float thresholdY = 3f;

	public float inertance_val = 20f;

	public Vector2 position = Vector2.zero;

	protected int fingerId = -1;

	protected Vector2 fingerPosition = Vector2.zero;

	protected bool touch;

	protected bool move;

	protected bool scroll;

	protected Vector2 lastPosition = Vector2.zero;

	protected Vector2 moveSpeed = Vector2.zero;

	protected float pagePositionX;

	protected float pagePositionY;

	protected Vector2 eventPosition;

	public int cur_page;

	public int moving_cur_page = 6;

	public bool is_click;

	public bool wait_scroll;

	public Action OnScrollMove;

	public Action OnScrollClick;

	public Action OnScrollEnd;

	public HHScrollerEnabel OnScrollerEnabel;

	public TUIControl m_currentControl;

	// 0x13cb30
	public void Update()
	{
		if (Time.deltaTime >= 0.0001f)
		{
			if (touch)
			{
				Vector2 vector = (fingerPosition - lastPosition) / Time.deltaTime;
				lastPosition = fingerPosition;
				float num = Mathf.Clamp(Time.deltaTime / 0.5f, 0f, 1f);
				moveSpeed = moveSpeed * (1f - num) + vector * num;
			}
			if (scroll)
			{
				UpdateScroll(Time.deltaTime);
			}
		}
	}

	// 0x13cd84
	public void ResetScrollState()
	{
		fingerPosition.x = 0f;
		fingerPosition.y = 0f;
		touch = false;
		move = false;
		scroll = false;
		lastPosition.x = 0f;
		lastPosition.y = 0f;
		moveSpeed.x = 0f;
		moveSpeed.y = 0f;
	}

	// 0x13cf54
	public override bool HandleInput(TUIInput input)
	{
		base.HandleInput(input);
		if (input.inputType == TUIInputType.Began)
		{
			if (!PtInControl(input.position) || (wait_scroll && wait_scroll && scroll))
			{
				return false;
			}
			fingerId = input.fingerId;
			fingerPosition = input.position;
			touch = true;
			move = false;
			scroll = false;
			lastPosition = fingerPosition;
			moveSpeed = new Vector2(0f, 0f);
			return true;
		}
		if (input.fingerId != fingerId)
		{
			return false;
		}
		if (input.inputType == TUIInputType.Moved)
		{
			if (!PtInControl(input.position))
			{
				return false;
			}
			float num = input.position.x - fingerPosition.x;
			float num2 = input.position.y - fingerPosition.y;
			if (!move && (Mathf.Abs(num) > thresholdX || Mathf.Abs(num2) > thresholdY))
			{
				move = true;
				PostEvent(this, CommandBegin, 0f, 0f, null);
				ScrollObjectBegin();
				m_currentControl.Reset();
			}
			if (move)
			{
				if (position.x > rangeXMax && num > 0f)
				{
					num *= 0.25f;
				}
				if (position.x < rangeXMin && num < 0f)
				{
					num *= 0.25f;
				}
				if (position.y > rangeYMax && num2 > 0f)
				{
					num2 *= 0.25f;
				}
				if (position.y < rangeYMin && num2 < 0f)
				{
					num2 *= 0.25f;
				}
				position.x += num;
				position.y += num2;
				position.x = Mathf.Clamp(position.x, borderXMin, borderXMax);
				position.y = Mathf.Clamp(position.y, borderYMin, borderYMax);
				fingerPosition = input.position;
				PostEvent(this, CommandMove, position.x, position.y, null);
				ScrollObjectMove();
				UpdateScrollIndex();
			}
		}
		else if (input.inputType == TUIInputType.Ended)
		{
			fingerId = -1;
			fingerPosition = new Vector2(0f, 0f);
			touch = false;
			if (!is_inertance)
			{
				ScrollObjectEnd();
				return true;
			}
			StartScroll();
			if (!move)
			{
				return false;
			}
			move = false;
			return true;
		}
		return false;
	}

	// 0x13d73c
	protected void StartScroll()
	{
		scroll = true;
		if (pageX != null && pageX.Length > 0)
		{
			int num = 0;
			float num2 = Mathf.Abs(pageX[0] - position.x);
			for (int i = 1; i < pageX.Length; i++)
			{
				float num3 = Mathf.Abs(pageX[i] - position.x);
				if (num3 < num2)
				{
					num = i;
					num2 = num3;
				}
			}
			if (scroll_flip_x)
			{
				moveSpeed.x *= -1f;
			}
			if (cur_page == num)
			{
				if (moveSpeed.x > 50f && num + 1 < pageX.Length)
				{
					num++;
				}
				if (moveSpeed.x < -50f && num - 1 >= 0)
				{
					num--;
				}
			}
			if (cur_page == num)
			{
				if (OnScrollClick != null)
				{
					OnScrollClick();
					is_click = true;
				}
			}
			else
			{
				cur_page = num;
				is_click = false;
			}
			pagePositionX = pageX[num];
		}
		if (pageY != null && pageY.Length > 0)
		{
			int num4 = 0;
			float num5 = Mathf.Abs(pageY[0] - position.y);
			for (int j = 1; j < pageY.Length; j++)
			{
				float num6 = Mathf.Abs(pageY[j] - position.y);
				if (num6 < num5)
				{
					num4 = j;
					num5 = num6;
				}
			}
			if (scroll_flip_y)
			{
				moveSpeed.y *= -1f;
			}
			if (cur_page == num4)
			{
				if (moveSpeed.y > 50f && num4 + 1 < pageY.Length)
				{
					num4++;
				}
				if (moveSpeed.y < -50f && num4 - 1 >= 0)
				{
					num4--;
				}
			}
			if (cur_page == num4)
			{
				if (OnScrollClick != null)
				{
					OnScrollClick();
					is_click = true;
				}
			}
			else
			{
				cur_page = num4;
				is_click = false;
			}
			pagePositionY = pageY[num4];
		}
		eventPosition = position;
	}

	// 0x13dc2c
	protected void UpdateScroll(float delta_time)
	{
		bool flag = false;
		if (pageX == null || pageX.Length < 1)
		{
			if (Mathf.Abs(moveSpeed.x) <= 0.5f)
			{
				if (position.x < rangeXMin)
				{
					position.x += (rangeXMin - position.x) * 1.5f * delta_time;
					position.x = Mathf.Clamp(position.x, borderXMin, borderXMax);
					if (Mathf.Abs(position.x - rangeXMin) >= 0.5f)
					{
						flag = true;
					}
					else
					{
						position.x = rangeXMin;
					}
				}
				else if (position.x > rangeXMax)
				{
					position.x += (rangeXMax - position.x) * 1.5f * delta_time;
					position.x = Mathf.Clamp(position.x, borderXMin, borderXMax);
					if (Mathf.Abs(position.x - rangeXMax) >= 0.5f)
					{
						flag = true;
					}
					else
					{
						position.x = rangeXMax;
					}
				}
			}
			else
			{
				float num = 1f;
				if (position.x < rangeXMin || moveSpeed.x < 0f)
				{
					num = 3f;
				}
				if (position.x > rangeXMax || moveSpeed.x > 0f)
				{
					num = 3f;
				}
				float num2 = Mathf.Clamp(num * delta_time, 0.01f, 0.9f);
				moveSpeed.x -= num2 * moveSpeed.x;
				position.x += moveSpeed.x * delta_time;
				if (position.x <= borderXMin)
				{
					position.x = borderXMin;
					moveSpeed.x = 0f;
				}
				if (position.x >= borderXMax)
				{
					position.x = borderXMax;
					moveSpeed.x = 0f;
				}
				if (Mathf.Abs(moveSpeed.x) < 5f)
				{
					moveSpeed.x = 0f;
				}
				flag = true;
			}
		}
		else
		{
			float num3 = pagePositionX - position.x;
			if (Mathf.Abs(num3) <= 0.5f)
			{
				position.x = pagePositionX;
			}
			else
			{
				position.x += num3 * inertance_val * delta_time;
				if (num3 * (pagePositionX - position.x) <= 0f)
				{
					position.x = pagePositionX;
				}
				flag = true;
			}
		}
		if (pageY == null || pageY.Length < 1)
		{
			if (Mathf.Abs(moveSpeed.y) <= 0.5f)
			{
				if (position.y < rangeYMin)
				{
					position.y += (rangeYMin - position.y) * 1.5f * delta_time;
					position.y = Mathf.Clamp(position.y, borderYMin, borderYMax);
					if (Mathf.Abs(position.y - rangeYMin) >= 0.5f)
					{
						flag = true;
					}
					else
					{
						position.y = rangeYMin;
					}
				}
				else if (position.y > rangeYMax)
				{
					position.y += (rangeYMax - position.y) * 1.5f * delta_time;
					position.y = Mathf.Clamp(position.y, borderYMin, borderYMax);
					if (Mathf.Abs(position.y - rangeYMax) >= 0.5f)
					{
						flag = true;
					}
					else
					{
						position.y = rangeYMax;
					}
				}
			}
			else
			{
				float num4 = 1f;
				if (position.y < rangeYMin || moveSpeed.y < 0f)
				{
					num4 = 3f;
				}
				if (position.y > rangeYMax || moveSpeed.y > 0f)
				{
					num4 = 3f;
				}
				float num5 = Mathf.Clamp(num4 * delta_time, 0.01f, 0.9f);
				moveSpeed.y -= num5 * moveSpeed.y;
				position.y += moveSpeed.y * delta_time;
				if (position.y <= borderYMin)
				{
					position.y = borderYMin;
					moveSpeed.y = 0f;
				}
				if (position.y >= borderYMax)
				{
					position.y = borderYMax;
					moveSpeed.y = 0f;
				}
				if (Mathf.Abs(moveSpeed.y) < 5f)
				{
					moveSpeed.y = 0f;
				}
				flag = true;
			}
		}
		else
		{
			float num6 = pagePositionY - position.y;
			if (Mathf.Abs(num6) <= 0.5f)
			{
				position.y = pagePositionY;
			}
			else
			{
				position.y += num6 * inertance_val * delta_time;
				if (num6 * (pagePositionY - position.y) <= 0f)
				{
					position.y = pagePositionY;
				}
				flag = true;
			}
		}
		if (flag)
		{
			if (Mathf.Abs(eventPosition.x - position.x) >= 0.4f || Mathf.Abs(eventPosition.y - position.y) >= 0.4f)
			{
				eventPosition = position;
				PostEvent(this, CommandMove, position.x, position.y, null);
				ScrollObjectMove();
			}
		}
		else
		{
			scroll = false;
			PostEvent(this, CommandMove, position.x, position.y, null);
			ScrollObjectMove();
			PostEvent(this, CommandEnd, 0f, 0f, null);
			ScrollObjectEnd();
		}
	}

	// 0x13ec5c
	protected void ScrollObjectBegin()
	{
		if ((bool)scrollObject)
		{
			scrollObject.SendMessage("OnScrollBegin", SendMessageOptions.DontRequireReceiver);
		}
	}

	// 0x13ecc4
	protected void ScrollObjectMove()
	{
		if ((bool)scrollObject)
		{
			scrollObject.transform.localPosition = new Vector3(position.x, position.y, scrollObject.transform.localPosition.z);
			scrollObject.SendMessage("OnScrollMove", SendMessageOptions.DontRequireReceiver);
		}
	}

	// 0x13ee1c
	protected void ScrollObjectEnd()
	{
		if ((bool)scrollObject)
		{
			scrollObject.transform.localPosition = new Vector3((int)scrollObject.transform.localPosition.x, (int)scrollObject.transform.localPosition.y, scrollObject.transform.localPosition.z);
			scrollObject.SendMessage("OnScrollEnd", SendMessageOptions.DontRequireReceiver);
		}
		if (OnScrollEnd != null)
		{
			OnScrollEnd();
		}
	}

	// 0x13f028
	public void SimScroll(Vector2 speed)
	{
		moveSpeed = speed;
		StartScroll();
	}

	// 0x13f078
	protected void UpdateScrollIndex()
	{
		if (pageX != null && pageX.Length > 0)
		{
			int num = 0;
			float num2 = Mathf.Abs(pageX[0] - position.x);
			for (int i = 1; i < pageX.Length; i++)
			{
				float num3 = Mathf.Abs(pageX[i] - position.x);
				if (num3 < num2)
				{
					num = i;
					num2 = num3;
				}
			}
			if (moving_cur_page != num)
			{
				moving_cur_page = num;
			}
		}
		if (pageY != null && pageY.Length > 0)
		{
			int num4 = 0;
			float num5 = Mathf.Abs(pageY[0] - position.y);
			for (int j = 1; j < pageY.Length; j++)
			{
				float num6 = Mathf.Abs(pageY[j] - position.y);
				if (num6 < num5)
				{
					num4 = j;
					num5 = num6;
				}
			}
			if (moving_cur_page != num4)
			{
				moving_cur_page = num4;
			}
		}
	}
}
