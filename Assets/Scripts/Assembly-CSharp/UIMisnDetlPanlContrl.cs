using System.Collections.Generic;
using UnityEngine;

public class UIMisnDetlPanlContrl : UIMainPanelControllerB
{
	public TUILabel m_labNam;

	public TUIMeshSprite m_photo;

	public TUIMeshSprite m_photo1;

	public TUILabel m_labPurp;

	public List<GameObject> m_listRewdItems;

	public List<GameObject> m_listRewdItemsDeAAv;

	public Transform m_rewdScrolView;

	public HHTUIScrollerEx m_rewdScrol;

	public int m_rewdDispItemNum;

	// 0x1583a8
	public float m_itemSpace = 45f;

	public GameObject m_currency;

	public GameObject m_debris;

	public GameObject m_avatar;

	public GameObject m_debrisAAva;

	public TUIRect m_rewdItemShowRect;

	protected GameObject m_goToken;

	protected GameObject m_goGold;

	protected GameObject m_goCrystal;

	protected UIMisnData m_misnData;

	public UIMisnData MisnData
	{
		// 0x1583f4
		set
		{
			m_misnData = value;
		}
	}

	// 0x158430
	private void Start()
	{
	}

	// 0x15845c
	private void OnDestroy()
	{
	}

	// 0x158488
	private void Update()
	{
	}

	// 0x1584b4
	public virtual void ExprsData()
	{
		m_labPurp.Text = m_misnData.m_purp;
		if (m_listRewdItems == null)
		{
			m_listRewdItems = new List<GameObject>();
		}
		if (m_listRewdItemsDeAAv == null)
		{
			m_listRewdItemsDeAAv = new List<GameObject>();
		}
		MissionReward missionReward = null;
		if (m_misnData.m_type == MisnType.DAIL)
		{
			if (m_misnData.m_diff == MisnDiff.DIFF_EASY)
			{
				missionReward = m_misnData.m_reward;
			}
			else if (m_misnData.m_diff == MisnDiff.DIFF_GENE)
			{
				missionReward = m_misnData.m_reward1;
			}
		}
		else
		{
			missionReward = m_misnData.m_reward;
		}
		if (missionReward == null)
		{
			return;
		}
		if (missionReward.m_token > 0)
		{
			if (m_goToken == null)
			{
				m_goToken = Object.Instantiate(m_currency) as GameObject;
				m_goToken.name = "rewardcurrency";
				m_listRewdItems.Add(m_goToken);
			}
			m_goToken.GetComponent<UIMisinRewadItemCurrcContrl>().ChangeValue("daibi", missionReward.m_token.ToString());
		}
		else if ((bool)m_goToken)
		{
			m_goToken.SetActive(false);
			m_listRewdItems.Remove(m_goToken);
		}
		if (missionReward.m_gold > 0)
		{
			if (m_goGold == null)
			{
				m_goGold = Object.Instantiate(m_currency) as GameObject;
				m_goGold.name = "rewardcurrency";
				m_listRewdItems.Add(m_goGold);
			}
			m_goGold.GetComponent<UIMisinRewadItemCurrcContrl>().ChangeValue("jinbi", missionReward.m_gold.ToString());
		}
		else if ((bool)m_goGold)
		{
			m_goGold.SetActive(false);
			m_listRewdItems.Remove(m_goGold);
		}
		if (missionReward.m_crystal > 0)
		{
			if (m_goCrystal == null)
			{
				m_goCrystal = Object.Instantiate(m_currency) as GameObject;
				m_goCrystal.name = "rewardcurrency";
				m_listRewdItems.Add(m_goCrystal);
			}
			m_goCrystal.GetComponent<UIMisinRewadItemCurrcContrl>().ChangeValue("shuijing", missionReward.m_crystal.ToString());
		}
		else if ((bool)m_goCrystal)
		{
			m_goCrystal.SetActive(false);
			m_listRewdItems.Remove(m_goCrystal);
		}
		for (int i = 0; i < m_listRewdItemsDeAAv.Count; i++)
		{
			GameObject gameObject = m_listRewdItemsDeAAv[i];
			m_listRewdItems.Remove(gameObject);
			gameObject.SetActive(false);
			Object.Destroy(gameObject);
		}
		m_listRewdItemsDeAAv.RemoveRange(0, m_listRewdItemsDeAAv.Count);
		List<UIDebrisData> debris = m_misnData.m_reward.m_debris;
		if (debris != null && debris.Count > 0)
		{
			for (int j = 0; j < debris.Count; j++)
			{
				UIDebrisData uIDebrisData = debris[j];
				GameObject gameObject2 = Object.Instantiate(m_debrisAAva) as GameObject;
				gameObject2.GetComponent<DeAndAvaViewContrl>().DisplayPhoto(uIDebrisData.m_photo);
				m_listRewdItems.Add(gameObject2);
				m_listRewdItemsDeAAv.Add(gameObject2);
			}
		}
		List<UI_MAIN_AVATAR_TYPE> avatar = m_misnData.m_reward.m_avatar;
		if (avatar != null && avatar.Count > 0)
		{
			for (int k = 0; k < avatar.Count; k++)
			{
				UI_MAIN_AVATAR_TYPE ava_type = avatar[k];
				GameObject gameObject3 = Object.Instantiate(m_debrisAAva) as GameObject;
				gameObject3.GetComponent<DeAndAvaViewContrl>().DisplayPhoto(UIGlobal.GetAvaData(ava_type, UIMapContrl.Inst.HerosData).m_name);
				m_listRewdItems.Add(gameObject3);
				m_listRewdItemsDeAAv.Add(gameObject3);
			}
		}
		int count = m_listRewdItems.Count;
		float num = 0f;
		float num2 = 0f;
		for (int l = 0; l < count; l++)
		{
			num -= m_itemSpace;
			GameObject gameObject4 = m_listRewdItems[l];
			gameObject4.transform.parent = m_rewdScrolView;
			gameObject4.transform.localPosition = new Vector3(num2, 0f, -0.1f);
			gameObject4.GetComponent<TUIClipBinder>().SetClipRect(m_rewdItemShowRect);
			num2 += m_itemSpace;
		}
		m_rewdScrol.rangeXMax = (m_rewdScrol.borderXMax = 0f);
		if (count - m_rewdDispItemNum > 0)
		{
			m_rewdScrol.rangeXMin = (m_rewdScrol.borderXMin = (float)(-(count - m_rewdDispItemNum)) * m_itemSpace);
		}
		else
		{
			m_rewdScrol.rangeXMin = (m_rewdScrol.borderXMin = 0f);
		}
		m_rewdScrol.position = new Vector2(0f, m_rewdScrolView.transform.localPosition.y);
		m_rewdScrolView.transform.localPosition = new Vector3(0f, m_rewdScrolView.transform.localPosition.y, m_rewdScrolView.transform.localPosition.z);
	}

	// 0x159144
	public void OnButtonClickBackEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickBackEvent");
			Hide();
			UIMapContrl.Inst.ShowMask(false);
		}
	}

	// 0x1591e4
	public void OnButtonClickGoEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickGoEvent");
			EventCenter.Instance.Publish(this, new UIDataEvent.EventEnterMission(m_misnData));
		}
	}
}
