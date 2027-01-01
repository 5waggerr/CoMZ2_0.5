using System.Collections.Generic;
using UnityEngine;

public class DebrisViewContrl : MonoBehaviour
{
	public TUIMeshSprite m_debrisBg1;

	public TUIMeshSprite m_debrisBg2;

	public TUIMeshSprite m_debrisBg3;

	public TUIMeshSprite m_debrisPhoto1;

	public TUIMeshSprite m_debrisPhoto2;

	public TUIMeshSprite m_debrisPhoto3;

	// 0x159530
	private void Start()
	{
	}

	// 0x15955c
	private void Update()
	{
	}

	// 0x159588
	public void ExpressData(List<UIDebrisData> debris_data)
	{
		if (debris_data == null || debris_data.Count == 0)
		{
			Debug.Log("no data");
			return;
		}
		for (int i = 0; i < debris_data.Count; i++)
		{
			UIDebrisData uIDebrisData = debris_data[i];
			if (i == 0)
			{
				if (uIDebrisData.m_own)
				{
					m_debrisBg1.texture = "suipian";
					m_debrisPhoto1.texture = uIDebrisData.m_photo;
					m_debrisPhoto1.GrayStyle = false;
				}
				else
				{
					m_debrisBg1.texture = "suipian-1";
					m_debrisPhoto1.texture = uIDebrisData.m_photo;
					m_debrisPhoto1.GrayStyle = true;
				}
			}
			if (i == 1)
			{
				if (uIDebrisData.m_own)
				{
					m_debrisBg2.texture = "suipian";
					m_debrisPhoto2.texture = uIDebrisData.m_photo;
					m_debrisPhoto2.GrayStyle = false;
				}
				else
				{
					m_debrisBg2.texture = "suipian-1";
					m_debrisPhoto2.texture = uIDebrisData.m_photo;
					m_debrisPhoto2.GrayStyle = true;
				}
			}
			if (i == 2)
			{
				if (uIDebrisData.m_own)
				{
					m_debrisBg3.texture = "suipian";
					m_debrisPhoto3.texture = uIDebrisData.m_photo;
					m_debrisPhoto3.GrayStyle = false;
				}
				else
				{
					m_debrisBg3.texture = "suipian-1";
					m_debrisPhoto3.texture = uIDebrisData.m_photo;
					m_debrisPhoto3.GrayStyle = true;
				}
			}
		}
	}
}
