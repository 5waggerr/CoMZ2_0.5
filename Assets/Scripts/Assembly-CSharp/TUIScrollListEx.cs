using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("TUI/Control/TUIScrollListEx")]
public class TUIScrollListEx : TUIControlImpl
{
	protected enum CommandType
	{
		Command_Begin = 0,
		Command_Move = 1,
		Command_End = 2,
		Command_Free = 3
	}

	public const int Command_Change = 1;

	public const int Command_ScrollEnd = 2;

	public List<GameObject> items_list;

	public bool open_child_event;

	public float min_x;

	public float min_y;

	// 0x140b48
	public float size_scale = 0.6f;

	public float move_z;

	public float sensivity = 100f;

	public float offset_y = 10f;

	public bool open_fade;

	protected int finger_id = -1;

	protected Vector2 finger_position = new Vector2(0f, 0f);

	protected bool move;

	protected CommandType command_type = CommandType.Command_Free;

	protected bool send_event_affter_scroll = true;

	[SerializeField]
	private int now_index;

	// 0x140c60
	public void Add(GameObject go)
	{
		items_list.Add(go);
	}

	// 0x140ca8
	public override bool HandleInput(TUIInput input)
	{
		if (open_child_event)
		{
			base.HandleInput(input);
		}
		switch (input.inputType)
		{
		case TUIInputType.Began:
			if (PtInControl(input.position))
			{
				if (move)
				{
					command_type = CommandType.Command_Free;
				}
				finger_id = input.fingerId;
				finger_position = input.position;
				move = false;
			}
			return false;
		case TUIInputType.Moved:
			if (input.fingerId != finger_id)
			{
				return false;
			}
			if (PtInControl(input.position))
			{
				float num = input.position.x - finger_position.x;
				float num2 = input.position.y - finger_position.y;
				if (move)
				{
					finger_position = input.position;
					command_type = CommandType.Command_Move;
					UpdateItems(num, num2);
				}
				else
				{
					float num3 = Mathf.Abs(num);
					float num4 = Mathf.Abs(num2);
					if (num3 > min_x || num4 > min_y)
					{
						move = true;
						finger_position = input.position;
						command_type = CommandType.Command_Move;
					}
				}
				return true;
			}
			return false;
		case TUIInputType.Ended:
			if (input.fingerId != finger_id)
			{
				return false;
			}
			if (move)
			{
				move = false;
				finger_id = -1;
				finger_position = new Vector2(0f, 0f);
				command_type = CommandType.Command_Free;
				return true;
			}
			finger_id = -1;
			finger_position = new Vector2(0f, 0f);
			return false;
		default:
			return false;
		}
	}

	// 0x141138
	private void Update()
	{
	}

	// 0x141164
	private void UpdateItems(float wparam, float lparam)
	{
		if (command_type != CommandType.Command_Move || items_list.Count <= 0)
		{
			return;
		}
		if (wparam > 0f)
		{
			if (items_list[0].transform.localPosition.x > 0f)
			{
				float num = Mathf.Abs(items_list[0].transform.localPosition.x);
				num *= 0.1f;
				if (num < 1f)
				{
					num = 1f;
				}
				wparam /= num;
			}
		}
		else if (wparam < 0f && items_list[items_list.Count - 1].transform.localPosition.x < 0f)
		{
			float num2 = Mathf.Abs(items_list[items_list.Count - 1].transform.localPosition.x);
			num2 *= 0.1f;
			if (num2 < 1f)
			{
				num2 = 1f;
			}
			wparam /= num2;
		}
		for (int i = 0; i < items_list.Count; i++)
		{
			GameObject gameObject = items_list[i];
			float x = gameObject.transform.localPosition.x;
			float y = gameObject.transform.localPosition.y;
			float num3 = 0f;
			if (sensivity == 0f)
			{
				Debug.Log("error!");
			}
			else
			{
				num3 = 1f - Mathf.Abs(x + wparam) / sensivity * size_scale;
			}
			if (num3 < size_scale)
			{
				num3 = size_scale;
			}
			else if (num3 > 1f)
			{
				num3 = 1f;
			}
			Vector3 localPosition = new Vector3(x + wparam, offset_y * (1f - (1f - num3) / (1f - size_scale)) / 2f, move_z * ((num3 - size_scale) / (1f - size_scale)));
			if (open_fade)
			{
				TUIMeshSprite[] componentsInChildren = gameObject.GetComponentsInChildren<TUIMeshSprite>();
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					if (num3 >= 0.7f)
					{
						componentsInChildren[j].color = new Color(1f, 1f, 1f, 1f);
					}
					else
					{
						componentsInChildren[j].color = new Color(1f, 1f, 1f, -18.33f * num3 * num3 + 31.83f * num3 - 12.5f);
					}
				}
			}
			gameObject.transform.localScale = new Vector3(num3, num3, 1f);
			gameObject.transform.localPosition = localPosition;
			int num4 = 0;
			float num5 = 0f;
			float num6 = 0f;
			for (int k = 0; k < items_list.Count; k++)
			{
				GameObject gameObject2 = items_list[num4];
				GameObject gameObject3 = items_list[k];
				num5 = Mathf.Abs(gameObject2.transform.localPosition.x);
				num6 = Mathf.Abs(gameObject3.transform.localPosition.x);
				if (num6 < num5)
				{
					num4 = k;
					num5 = num6;
				}
			}
			if (now_index != num4)
			{
				now_index = num4;
				send_event_affter_scroll = false;
				PostEvent(this, 1, 0f, 0f, null);
			}
		}
	}

	// 0x141dac
	private void UpdateItems(float delta_time)
	{
		if (command_type != CommandType.Command_Free || items_list.Count <= 0)
		{
			return;
		}
		int num = 0;
		float num2 = 0f;
		for (int i = 0; i < items_list.Count; i++)
		{
			GameObject gameObject = items_list[num];
			GameObject gameObject2 = items_list[i];
			num2 = Mathf.Abs(gameObject.transform.localPosition.x);
			float num3 = Mathf.Abs(gameObject2.transform.localPosition.x);
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		if (num2 <= 1f && !send_event_affter_scroll)
		{
			send_event_affter_scroll = true;
			PostEvent(this, 2, 0f, 0f, null);
		}
		if (now_index != num)
		{
			now_index = num;
			send_event_affter_scroll = false;
			PostEvent(this, 1, 0f, 0f, null);
		}
		float x = items_list[num].transform.localPosition.x;
		for (int j = 0; j < items_list.Count; j++)
		{
			GameObject gameObject3 = items_list[j];
			float x2 = gameObject3.transform.localPosition.x;
			float y = gameObject3.transform.localPosition.y;
			float num4 = 0f;
			if (sensivity == 0f)
			{
				Debug.Log("error!");
			}
			else
			{
				num4 = 1f - Mathf.Abs(x2 - x * 5f * delta_time) / sensivity * size_scale;
			}
			if (num4 < size_scale)
			{
				num4 = size_scale;
			}
			else if (num4 > 1f)
			{
				num4 = 1f;
			}
			float num5 = 0f;
			float z = 0f;
			if (1f - size_scale == 0f)
			{
				Debug.Log("error!");
			}
			else
			{
				num5 = offset_y * (1f - (1f - num4) / (1f - size_scale));
				z = move_z * ((num4 - size_scale) / (1f - size_scale));
			}
			Vector3 localPosition = new Vector3(x2 - x * 5f * delta_time, num5 / 2f, z);
			if (open_fade)
			{
				TUIMeshSprite[] componentsInChildren = gameObject3.GetComponentsInChildren<TUIMeshSprite>();
				for (int k = 0; k < componentsInChildren.Length; k++)
				{
					if (num4 >= 0.7f)
					{
						componentsInChildren[k].color = new Color(1f, 1f, 1f, 1f);
					}
					else
					{
						componentsInChildren[k].color = new Color(1f, 1f, 1f, -18.33f * num4 * num4 + 31.83f * num4 - 12.5f);
					}
				}
			}
			gameObject3.transform.localScale = new Vector3(num4, num4, 1f);
			gameObject3.transform.localPosition = localPosition;
		}
	}

	// 0x142940
	public int GetNowIndex()
	{
		if (items_list.Count < 1)
		{
			return -1;
		}
		return now_index;
	}

	// 0x142998
	public GameObject GetNowItem()
	{
		if (items_list.Count < 1)
		{
			return null;
		}
		return items_list[now_index];
	}

	// 0x1429f8
	public List<GameObject> GetItemsList()
	{
		if (items_list.Count < 1)
		{
			return null;
		}
		return items_list;
	}
}
