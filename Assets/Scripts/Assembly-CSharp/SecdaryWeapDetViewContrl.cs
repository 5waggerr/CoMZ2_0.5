using System.Collections.Generic;
using UnityEngine;

public class SecdaryWeapDetViewContrl : MonoBehaviour
{
	private UI_WEAPON_ID m_curWeapId;

	private UI_WEAPON_ID m_heroEquipWeapId;

	private List<UIWeaponData> m_secondary_weapons_data;

	private UIWeaponData m_weaponData;

	public HHTUIScrollerEx m_scroller;

	public HHTUIScrollerEx m_propScroll;

	public GameObject m_propScrollView;

	public int m_propItemSpace;

	private List<GameObject> m_listPropsView;

	public GameObject m_singlePropView;

	public GameObject m_lab_weapon_name;

	public GameObject m_lab_upgrade_amount_need;

	public GameObject m_btn_upgrade;

	public GameObject m_viewUpgdWeap;

	public GameObject m_transEquip;

	public TUILabel m_labDesp;

	private int last_moving_cur_page;

	public UI_WEAPON_ID CurWeapId
	{
		// 0x15d544
		get
		{
			return m_curWeapId;
		}
		// 0x15d578
		set
		{
			m_curWeapId = value;
		}
	}

	public UI_WEAPON_ID HeroEquipWeapId
	{
		// 0x15d5b4
		get
		{
			return m_heroEquipWeapId;
		}
		// 0x15d5e8
		set
		{
			m_heroEquipWeapId = value;
		}
	}

	// 0x15d624
	public void SetSecondaryWeaponData(List<UIWeaponData> secondary_weapons_data)
	{
		m_secondary_weapons_data = secondary_weapons_data;
	}

	// 0x15d660
	private void Start()
	{
		m_scroller.OnScrollEnd = OnScrollEnd;
	}

	// 0x15d6e8
	private void OnDestroy()
	{
		m_scroller.OnScrollEnd = null;
	}

	// 0x15d724
	private void Update()
	{
		if (m_scroller.moving_cur_page != last_moving_cur_page)
		{
			last_moving_cur_page = m_scroller.moving_cur_page;
			if (m_secondary_weapons_data != null && m_secondary_weapons_data.Count != 0)
			{
				UIWeaponData uIWeaponData = m_secondary_weapons_data[m_scroller.moving_cur_page];
				m_curWeapId = uIWeaponData.m_id;
				ChangeValue(uIWeaponData);
				m_weaponData = uIWeaponData;
			}
		}
	}

	// 0x15d7c4
	public void ChangeValue(UIWeaponData weapon_data)
	{
		m_lab_weapon_name.GetComponent<TUILabel>().Text = weapon_data.m_name;
		m_labDesp.Text = weapon_data.m_desp;
		if (m_listPropsView == null)
		{
			m_listPropsView = new List<GameObject>();
		}
		if (m_listPropsView != null && m_listPropsView.Count > 0)
		{
			for (int i = 0; i < m_listPropsView.Count; i++)
			{
				GameObject gameObject = m_listPropsView[i];
				gameObject.SetActive(false);
				Object.Destroy(gameObject);
			}
			m_listPropsView.RemoveRange(0, m_listPropsView.Count);
		}
		List<UI_WEAPON_PROP> list = null;
		if (UIWeaponProp.Instance().Dic.ContainsKey(weapon_data.m_name))
		{
			list = UIWeaponProp.Instance().Dic[weapon_data.m_name];
		}
		if (list != null && list.Count > 0)
		{
			for (int j = 0; j < list.Count; j++)
			{
				UI_WEAPON_PROP uI_WEAPON_PROP = list[j];
				string nam = UIWeaponProp.Instance().DicPropNam[uI_WEAPON_PROP];
				GameObject gameObject2 = Object.Instantiate(m_singlePropView) as GameObject;
				m_listPropsView.Add(gameObject2);
				if (uI_WEAPON_PROP == UI_WEAPON_PROP.PROP_FIRE_RATE || uI_WEAPON_PROP == UI_WEAPON_PROP.PROP_ACCURACY)
				{
					gameObject2.GetComponent<UIWeapPropViewContrl>().ExpressData(nam, UIWeaponProp.Instance().GetPropValF(0, uI_WEAPON_PROP, weapon_data).ToString(), UIWeaponProp.Instance().GetPropValF(1, uI_WEAPON_PROP, weapon_data).ToString());
				}
				else
				{
					gameObject2.GetComponent<UIWeapPropViewContrl>().ExpressData(nam, UIWeaponProp.Instance().GetPropValI(0, uI_WEAPON_PROP, weapon_data).ToString(), UIWeaponProp.Instance().GetPropValI(1, uI_WEAPON_PROP, weapon_data).ToString());
				}
			}
		}
		if (m_listPropsView != null && m_listPropsView.Count > 0)
		{
			int num = 0;
			for (int k = 0; k < m_listPropsView.Count; k++)
			{
				Transform transform = m_listPropsView[k].transform;
				transform.parent = m_propScrollView.transform;
				transform.localPosition = new Vector3(transform.localPosition.x, num, 0f);
				num -= m_propItemSpace;
			}
			float num2 = m_propItemSpace * (m_listPropsView.Count - 4);
			m_propScroll.borderYMax = num2;
			m_propScroll.rangeYMax = num2;
			m_propScroll.borderYMin = 0f;
			m_propScroll.rangeYMin = 0f;
		}
		m_lab_upgrade_amount_need.GetComponent<TUILabel>().Text = weapon_data.m_upgrade_amount_need.ToString();
		if (UIGlobal.PlayerData.m_token < weapon_data.m_upgrade_amount_need)
		{
			m_btn_upgrade.GetComponent<TUIButtonClick>().Disable(true);
		}
		if (weapon_data.m_id == m_heroEquipWeapId)
		{
			m_transEquip.SetActive(false);
			m_viewUpgdWeap.SetActive(true);
		}
		else
		{
			m_transEquip.SetActive(true);
			m_viewUpgdWeap.SetActive(false);
		}
	}

	// 0x15df3c
	public void DoChangeValue()
	{
		Debug.Log("DoChangeValue");
		ChangeValue(m_weaponData);
	}

	// 0x15df88
	private void OnScrollEnd()
	{
		if (m_secondary_weapons_data != null && m_secondary_weapons_data.Count != 0)
		{
			UIWeaponData uIWeaponData = m_secondary_weapons_data[m_scroller.cur_page];
			m_curWeapId = uIWeaponData.m_id;
			ChangeValue(uIWeaponData);
			m_weaponData = uIWeaponData;
		}
	}
}
