using System.Collections.Generic;
using UnityEngine;

public class HHTUIScrollListEx : TUIControlImpl
{
	protected enum CommandType
	{
		Command_Free = 0,
		Command_Begin = 1,
		Command_Move = 2,
		Command_End = 3
	}

	// 0x139020
	private List<GameObject> m_items_list = new List<GameObject>(10);

	private List<GameObject> m_items_displayed_list = new List<GameObject>(10);

	private float m_display_width = 400f;

	private int m_display_items_num = 5;

	private int m_delta_distance = 45;

	private float[] distances;

	private float[] pointsX;

	private float[] pointsXMaxToMin;

	private float[] zValues;

	private float[] zValuesMaxToMin;

	public bool m_is_pass_item_event;

	public float m_slide_distance_x;

	public float m_slide_distance_y;

	public float m_scale_min = 0.5f;

	public float m_alpha_min = 0.3f;

	protected int m_finger_id = -1;

	protected Vector2 m_finger_touch_position = Vector2.zero;

	protected bool m_is_moving;

	protected CommandType m_command_type;

	private bool m_item_removed_on_left;

	[SerializeField]
	private int m_cur_item_index = 3;

	private int indexDistanceMin;

	private float distanceToCenterMin;

	// 0x139190
	private void Start()
	{
		float num = m_display_width / 2f - (float)((m_display_items_num - 3) * (m_display_items_num - 1) * m_delta_distance / 8);
		float num2 = num * 2f / (float)(m_display_items_num - 1);
		Debug.Log("val1 = " + num + ", val2 = " + num2);
		distances = new float[(m_display_items_num - 1) / 2];
		for (int i = 0; i < distances.Length; i++)
		{
			distances[i] = num2 + (float)(i * m_delta_distance);
		}
		for (int j = 0; j < distances.Length; j++)
		{
			for (int k = j + 1; k < distances.Length; k++)
			{
				if (distances[j] < distances[k])
				{
					float num3 = distances[j];
					distances[j] = distances[k];
					distances[k] = num3;
				}
			}
		}
		for (int l = 0; l < distances.Length; l++)
		{
			Debug.Log(string.Format("distances[{0}] = {1}", l, distances[l]));
		}
		pointsX = new float[(m_display_items_num - 1) / 2];
		for (int m = 0; m < pointsX.Length; m++)
		{
			if (m == 0)
			{
				pointsX[m] = distances[m];
			}
			else
			{
				pointsX[m] = distances[m] + pointsX[m - 1];
			}
		}
		for (int n = 0; n < pointsX.Length; n++)
		{
			Debug.Log(string.Format("pointsX[{0}] = {1}", n, pointsX[n]));
		}
		pointsXMaxToMin = new float[(m_display_items_num - 1) / 2];
		for (int num4 = 0; num4 < pointsXMaxToMin.Length; num4++)
		{
			if (num4 == 0)
			{
				pointsXMaxToMin[num4] = distances[num4];
			}
			else
			{
				pointsXMaxToMin[num4] = distances[num4] + pointsX[num4 - 1];
			}
		}
		for (int num5 = 0; num5 < pointsXMaxToMin.Length; num5++)
		{
			for (int num6 = num5 + 1; num6 < pointsXMaxToMin.Length; num6++)
			{
				if (pointsXMaxToMin[num5] < pointsXMaxToMin[num6])
				{
					float num7 = pointsXMaxToMin[num5];
					pointsXMaxToMin[num5] = pointsXMaxToMin[num6];
					pointsXMaxToMin[num6] = num7;
				}
			}
		}
		for (int num8 = 0; num8 < pointsXMaxToMin.Length; num8++)
		{
			Debug.Log(string.Format("pointsXMaxToMin[{0}] = {1}", num8, pointsXMaxToMin[num8]));
		}
		zValues = new float[(m_display_items_num - 1) / 2];
		for (int num9 = 0; num9 < zValues.Length; num9++)
		{
			zValues[num9] = num9 + 1;
			Debug.Log(string.Format("zValues[{0}] = {1}", num9, zValues[num9]));
		}
		zValuesMaxToMin = new float[(m_display_items_num - 1) / 2];
		for (int num10 = 0; num10 < zValuesMaxToMin.Length; num10++)
		{
			zValuesMaxToMin[num10] = (m_display_items_num - 1) / 2 - num10;
			Debug.Log(string.Format("zValuesMaxToMin[{0}] = {1}", num10, zValuesMaxToMin[num10]));
		}
	}

	// 0x139d80
	public void DoStart()
	{
		UpdateListItemsDisp();
		for (int i = 0; i < m_items_displayed_list.Count; i++)
		{
			Debug.Log("i = " + i);
			GameObject gameObject = m_items_list[i];
			if (i < (m_items_displayed_list.Count - 1) / 2)
			{
				Debug.Log("i = " + i + " (m_items_displayed_list.Count - 1) / 2 = " + (m_items_displayed_list.Count - 1) / 2);
				Debug.Log(string.Format("x = {0}, y = {1}, z = {2}", -pointsXMaxToMin[i], gameObject.transform.localPosition.y, -zValues[i]));
				m_items_displayed_list[i].transform.localPosition = new Vector3(-pointsXMaxToMin[i], m_items_displayed_list[i].transform.localPosition.y, -zValues[i]);
				Debug.Log("itemLocalPosition = " + m_items_displayed_list[i].transform.localPosition);
			}
			else if (i > (m_items_displayed_list.Count - 1) / 2)
			{
				Debug.Log(string.Format("x = {0}, y = {1}, z = {2}", pointsX[i % ((m_display_items_num - 1) / 2 + 1)], gameObject.transform.localPosition.y, -zValuesMaxToMin[i % ((m_display_items_num - 1) / 2 + 1)]));
				m_items_displayed_list[i].transform.localPosition = new Vector3(pointsX[i % ((m_display_items_num - 1) / 2 + 1)], m_items_displayed_list[i].transform.localPosition.y, -zValuesMaxToMin[i % ((m_display_items_num - 1) / 2 + 1)]);
			}
			else if (i == (m_items_displayed_list.Count - 1) / 2)
			{
				m_items_displayed_list[i].transform.localPosition = new Vector3(0f, m_items_displayed_list[i].transform.localPosition.y, -20f);
			}
		}
		for (int j = 0; j < m_items_displayed_list.Count; j++)
		{
			Debug.Log("m_items_displayed_list[i].transform.localPosition = " + m_items_displayed_list[j].transform.localPosition);
		}
		for (int k = 0; k < m_items_displayed_list.Count; k++)
		{
			GameObject gameObject2 = m_items_displayed_list[k];
			Vector3 vector = new Vector3(gameObject2.transform.localPosition.x, gameObject2.transform.localPosition.y, gameObject2.transform.localPosition.z);
			float num = 1f - Mathf.Abs(vector.x) / (m_display_width / 2f) * (1f - m_scale_min);
			gameObject2.transform.localScale = new Vector3(num, num, 1f);
			TUIMeshSprite[] componentsInChildren = gameObject2.GetComponentsInChildren<TUIMeshSprite>();
			for (int l = 0; l < componentsInChildren.Length; l++)
			{
				componentsInChildren[l].color = new Color(1f, 1f, 1f, 1f - Mathf.Abs(vector.x) / (m_display_width / 2f) * (1f - m_alpha_min));
			}
		}
		UpdateDisplay();
	}

	// 0x13ac54
	public override bool HandleInput(TUIInput input)
	{
		if (m_is_pass_item_event)
		{
			base.HandleInput(input);
		}
		switch (input.inputType)
		{
		case TUIInputType.Began:
			if (PtInControl(input.position))
			{
				if (m_is_moving)
				{
					m_command_type = CommandType.Command_Free;
				}
				m_finger_id = input.fingerId;
				m_finger_touch_position = input.position;
				m_is_moving = false;
			}
			return false;
		case TUIInputType.Moved:
			if (input.fingerId != m_finger_id)
			{
				return false;
			}
			if (PtInControl(input.position))
			{
				float num = input.position.x - m_finger_touch_position.x;
				float lparam = input.position.y - m_finger_touch_position.y;
				if (m_is_moving)
				{
					m_finger_touch_position = input.position;
					m_command_type = CommandType.Command_Move;
					UpdateItems(num, lparam);
				}
				else
				{
					float num2 = Mathf.Abs(num);
					float num3 = Mathf.Abs(num);
					if (num2 > m_slide_distance_x || num3 > m_slide_distance_y)
					{
						m_is_moving = true;
						m_finger_touch_position = input.position;
						m_command_type = CommandType.Command_Move;
					}
				}
				return true;
			}
			return false;
		case TUIInputType.Ended:
			if (input.fingerId != m_finger_id)
			{
				return false;
			}
			if (m_is_moving)
			{
				m_is_moving = false;
				m_finger_id = -1;
				m_finger_touch_position = new Vector2(0f, 0f);
				m_command_type = CommandType.Command_Free;
				return true;
			}
			m_finger_id = -1;
			m_finger_touch_position = new Vector2(0f, 0f);
			return false;
		default:
			return false;
		}
	}

	// 0x13b0e4
	private void Update()
	{
	}

	// 0x13b110
	private void UpdateItems(float wparam, float lparam)
	{
		if (m_command_type != CommandType.Command_Move || m_items_list.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_items_displayed_list.Count; i++)
		{
			GameObject gameObject = m_items_displayed_list[i];
			Vector3 vector = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);
			float num = 1f - Mathf.Abs(vector.x + wparam) / (m_display_width / 2f) * (1f - m_scale_min);
			gameObject.transform.localScale = new Vector3(num, num, 1f);
			int num2 = 0;
			if (gameObject.transform.localPosition.x > -pointsX[0] && gameObject.transform.localPosition.x < pointsX[0])
			{
				gameObject.transform.localPosition = new Vector3(vector.x + wparam, vector.y, -zValues[zValues.Length - 1]);
			}
			for (int j = 0; j < pointsX.Length - 1; j++)
			{
				if (gameObject.transform.localPosition.x > 0f)
				{
					if (gameObject.transform.localPosition.x > pointsX[j] && gameObject.transform.localPosition.x < pointsX[j + 1])
					{
						num2 = j + 1;
					}
					gameObject.transform.localPosition = new Vector3(vector.x + distances[num2] / distances[0] * wparam, vector.y, -zValues[zValues.Length - 1 - num2]);
					break;
				}
			}
			for (int k = 0; k < pointsX.Length - 1; k++)
			{
				if (gameObject.transform.localPosition.x < 0f)
				{
					if (gameObject.transform.localPosition.x > -pointsXMaxToMin[k] && gameObject.transform.localPosition.x < -pointsXMaxToMin[k + 1])
					{
						num2 = pointsXMaxToMin.Length - 1 - k;
					}
					gameObject.transform.localPosition = new Vector3(vector.x + distances[num2] / distances[0] * wparam, vector.y, -zValues[zValues.Length - 1 - num2]);
					break;
				}
			}
			TUIMeshSprite[] componentsInChildren = gameObject.GetComponentsInChildren<TUIMeshSprite>();
			for (int l = 0; l < componentsInChildren.Length; l++)
			{
				componentsInChildren[l].color = new Color(1f, 1f, 1f, 1f - Mathf.Abs(vector.x + wparam) / (m_display_width / 2f) * (1f - m_alpha_min));
			}
		}
		distanceToCenterMin = Mathf.Abs(m_items_displayed_list[0].transform.localPosition.x);
		for (int m = 0; m < m_items_displayed_list.Count; m++)
		{
			GameObject gameObject2 = m_items_displayed_list[m];
			float num3 = Mathf.Abs(gameObject2.transform.localPosition.x);
			if (num3 < distanceToCenterMin)
			{
				distanceToCenterMin = num3;
				indexDistanceMin = m;
			}
		}
		m_items_displayed_list[indexDistanceMin].transform.localPosition = new Vector3(m_items_displayed_list[indexDistanceMin].transform.localPosition.x, m_items_displayed_list[indexDistanceMin].transform.localPosition.y, -20f);
		int num4 = 0;
		for (int n = 0; n < m_items_displayed_list.Count; n++)
		{
			GameObject gameObject3 = m_items_displayed_list[n];
			if (gameObject3.transform.localScale.x < m_scale_min)
			{
				m_items_displayed_list.Remove(gameObject3);
				gameObject3.SetActive(false);
				if (n == 0)
				{
					m_item_removed_on_left = true;
				}
				for (int num5 = 0; num5 < m_items_list.Count; num5++)
				{
					GameObject gameObject4 = m_items_list[num5];
					if (gameObject4.name == gameObject3.name)
					{
						num4 = num5;
						break;
					}
				}
			}
		}
		if (m_item_removed_on_left)
		{
			Debug.Log("itemRemovedIndex + (m_display_items_num - 1) / 2 = " + (num4 + (m_display_items_num - 1) / 2));
			GameObject gameObject5 = m_items_list[num4 + (m_display_items_num - 1) / 2];
			if (Mathf.Abs(gameObject5.transform.localPosition.x) < 5f)
			{
				Debug.Log("left...itemRemovedIndex + m_display_items_num = " + (num4 + m_display_items_num));
				m_items_displayed_list.Insert(0, m_items_list[num4 + m_display_items_num]);
			}
		}
		UpdateDisplay();
	}

	// 0x13c30c
	public void Add(GameObject go)
	{
		m_items_list.Add(go);
	}

	// 0x13c354
	public int GetCurItemIndex()
	{
		if (m_items_list.Count < 1)
		{
			return -1;
		}
		return m_cur_item_index;
	}

	// 0x13c3ac
	public GameObject GetCurItem()
	{
		if (m_items_list.Count < 1)
		{
			return null;
		}
		return m_items_list[m_cur_item_index];
	}

	// 0x13c40c
	public List<GameObject> GetItemsList()
	{
		if (m_items_list.Count < 1)
		{
			return null;
		}
		return m_items_list;
	}

	// 0x13c464
	private void UpdateListItemsDisp()
	{
		for (int i = m_cur_item_index - (m_display_items_num - 1) / 2; i < m_cur_item_index + (m_display_items_num - 1) / 2 + 1; i++)
		{
			Debug.Log("m_cur_item_index = " + m_cur_item_index + ", (m_display_items_num - 1) / 2 = " + (m_display_items_num - 1) / 2 + ", i = " + i);
			if (i < 0)
			{
				m_items_displayed_list.Add(m_items_list[i + m_display_items_num]);
				Debug.Log("i + m_display_items_num = " + (i + m_items_list.Count));
			}
			else
			{
				m_items_displayed_list.Add(m_items_list[i]);
			}
		}
		for (int j = 0; j < m_items_displayed_list.Count; j++)
		{
			Debug.Log("itemName = " + m_items_displayed_list[j].name);
		}
	}

	// 0x13c768
	private void UpdateDisplay()
	{
		Debug.Log("UpdateDisplay");
		for (int i = 0; i < m_items_list.Count; i++)
		{
			GameObject gameObject = m_items_list[i];
			gameObject.SetActive(false);
			for (int j = 0; j < m_items_displayed_list.Count; j++)
			{
				if (m_items_displayed_list[j].name == gameObject.name)
				{
					gameObject.SetActive(true);
					break;
				}
			}
		}
	}
}
