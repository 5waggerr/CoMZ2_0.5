using System.Collections.Generic;
using UnityEngine;

public class PrimaryWeaponDetailViewController : MonoBehaviour
{
	private UI_WEAPON_ID m_cur_weapon_id;

	private UI_WEAPON_ID m_heroEquipWeapId;

	private List<UIWeaponData> m_primary_weapons_data;

	private UIWeaponData m_weaponData;

	public HHTUIScrollerEx m_scroller;

	public HHTUIScrollerEx m_propScroll;

	public GameObject m_propScrollView;

	public int m_propItemSpace;

	private List<GameObject> m_listPropsView;

	public GameObject m_singlePropView;

	public GameObject m_lab_weapon_name;

	public GameObject m_viewDebris;

	public GameObject m_viewBuyBullet;

	public GameObject m_lab_bullet_name;

	public GameObject m_bullet_photo;

	public GameObject m_lab_bullet_num;

	public GameObject m_lab_bullet_amount;

	public GameObject m_lab_upgrade_amount_need;

	public TUILabel m_labCraftAmountNeed;

	public GameObject m_btn_upgrade;

	public GameObject m_btn_buy_bullet;

	public GameObject m_viewUpgdWeap;

	public GameObject m_transEquip;

	public TUIButtonClick m_btnCraft;

	public GameObject m_viewCraft;

	private int last_moving_cur_page;

	public UI_WEAPON_ID CurWeapId
	{
		// 0x1599c4
		get
		{
			return m_cur_weapon_id;
		}
		// 0x1599f8
		set
		{
			m_cur_weapon_id = value;
		}
	}

	public UI_WEAPON_ID HeroEquipWeapId
	{
		// 0x159a34
		get
		{
			return m_heroEquipWeapId;
		}
		// 0x159a68
		set
		{
			m_heroEquipWeapId = value;
		}
	}

	public UIWeaponData WeaponData
	{
		// 0x159ae0
		get
		{
			return m_weaponData;
		}
	}

	// 0x159aa4
	public void SetPrimaryWeaponData(List<UIWeaponData> primary_weapons_data)
	{
		m_primary_weapons_data = primary_weapons_data;
	}

	// 0x159b14
	private void Start()
	{
		m_scroller.OnScrollEnd = OnScrollEnd;
	}

	// 0x159b9c
	private void OnDestroy()
	{
		m_scroller.OnScrollEnd = null;
	}

	// 0x159bd8
	private void Update()
	{
		if (m_scroller.moving_cur_page != last_moving_cur_page)
		{
			last_moving_cur_page = m_scroller.moving_cur_page;
			if (m_primary_weapons_data != null && m_primary_weapons_data.Count != 0)
			{
				UIWeaponData weapon_data = m_primary_weapons_data[m_scroller.moving_cur_page];
				m_cur_weapon_id = weapon_data.m_id;
				ChangeValue(weapon_data);
				m_weaponData = weapon_data;
			}
		}
	}

	// 0x159c78
	public void ChangeValue(UIWeaponData weapon_data)
	{
		m_weaponData = weapon_data;
		m_lab_weapon_name.GetComponent<TUILabel>().Text = weapon_data.m_name;
		if (!weapon_data.m_unlock || !weapon_data.m_own)
		{
			m_viewBuyBullet.SetActive(false);
			m_viewDebris.SetActive(true);
			m_viewDebris.GetComponent<DebrisViewContrl>().ExpressData(weapon_data.m_debris);
		}
		else
		{
			m_viewDebris.SetActive(false);
			m_viewBuyBullet.SetActive(true);
			m_lab_bullet_name.GetComponent<TUILabel>().Text = weapon_data.m_bullet.m_name;
			m_bullet_photo.GetComponent<TUIMeshSprite>().texture = weapon_data.m_bullet.m_name;
			m_lab_bullet_num.GetComponent<TUILabel>().Text = "x" + weapon_data.m_num_buy_bullet;
			m_lab_bullet_amount.GetComponent<TUILabel>().Text = weapon_data.m_amount_buy_bullet.ToString();
		}
		if (m_listPropsView == null)
		{
			m_listPropsView = new List<GameObject>();
		}
		if (m_listPropsView != null && m_listPropsView.Count > 0)
		{
			for (int i = 0; i < m_listPropsView.Count; i++)
			{
				GameObject obj = m_listPropsView[i];
				obj.SetActive(false);
				Object.Destroy(obj);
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
				GameObject gameObject = Object.Instantiate(m_singlePropView) as GameObject;
				m_listPropsView.Add(gameObject);
				if (uI_WEAPON_PROP == UI_WEAPON_PROP.PROP_FIRE_RATE || uI_WEAPON_PROP == UI_WEAPON_PROP.PROP_ACCURACY)
				{
					gameObject.GetComponent<UIWeapPropViewContrl>().ExpressData(nam, UIWeaponProp.Instance().GetPropValF(0, uI_WEAPON_PROP, weapon_data).ToString(), UIWeaponProp.Instance().GetPropValF(1, uI_WEAPON_PROP, weapon_data).ToString());
				}
				else
				{
					gameObject.GetComponent<UIWeapPropViewContrl>().ExpressData(nam, UIWeaponProp.Instance().GetPropValI(0, uI_WEAPON_PROP, weapon_data).ToString(), UIWeaponProp.Instance().GetPropValI(1, uI_WEAPON_PROP, weapon_data).ToString());
				}
				if (weapon_data.m_id == m_heroEquipWeapId)
				{
					gameObject.GetComponent<UIWeapPropViewContrl>().HideUpgdAdd(false);
				}
				else
				{
					gameObject.GetComponent<UIWeapPropViewContrl>().HideUpgdAdd(true);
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
			m_propScroll.borderYMax = m_propItemSpace * (m_listPropsView.Count - 4);
			m_propScroll.rangeYMax = m_propItemSpace * (m_listPropsView.Count - 4);
			m_propScroll.borderYMin = 0f;
			m_propScroll.rangeYMin = 0f;
		}
		m_lab_upgrade_amount_need.GetComponent<TUILabel>().Text = weapon_data.m_upgrade_amount_need.ToString();
		m_labCraftAmountNeed.Text = weapon_data.m_amount.ToString();
		if (weapon_data.m_ammo < weapon_data.m_ammo_max && weapon_data.m_amount_buy_bullet <= UIGlobal.PlayerData.m_gold)
		{
			m_btn_buy_bullet.GetComponent<TUIButtonClick>().Disable(false);
		}
		else
		{
			m_btn_buy_bullet.GetComponent<TUIButtonClick>().Disable(true);
		}
		if (weapon_data.m_upgrade_amount_need > UIGlobal.PlayerData.m_gold)
		{
			m_btn_upgrade.GetComponent<TUIButtonClick>().Disable(true);
		}
		ShowAccToWeapOwnSta(weapon_data);
	}

	// 0x15a668
	public void DoChangeValue()
	{
		Debug.Log("DoChangeValue");
		ChangeValue(m_weaponData);
	}

	// 0x15a6b4
	private void ShowAccToWeapOwnSta(UIWeaponData weap_data)
	{
		m_btnCraft.gameObject.SetActive(false);
		m_viewCraft.SetActive(false);
		m_transEquip.SetActive(false);
		m_viewUpgdWeap.SetActive(false);
		if (!weap_data.m_unlock)
		{
			m_btnCraft.gameObject.SetActive(true);
		}
		else if (!weap_data.m_own)
		{
			m_viewCraft.SetActive(true);
			m_viewCraft.GetComponent<PrimWeapCraftViewContrl>().WeapData = weap_data;
			m_viewCraft.GetComponent<PrimWeapCraftViewContrl>().ExpressData();
		}
		else if (weap_data.m_id == m_heroEquipWeapId)
		{
			m_viewUpgdWeap.SetActive(true);
			m_viewUpgdWeap.GetComponent<WeapUpgdViewContrl>().WeapData = weap_data;
			m_viewUpgdWeap.GetComponent<WeapUpgdViewContrl>().ExpressData();
		}
		else
		{
			m_transEquip.SetActive(true);
		}
	}

	// 0x15a874
	private void OnScrollEnd()
	{
		if (m_primary_weapons_data != null && m_primary_weapons_data.Count != 0)
		{
			UIWeaponData weapon_data = m_primary_weapons_data[m_scroller.cur_page];
			m_cur_weapon_id = weapon_data.m_id;
			ChangeValue(weapon_data);
			m_weaponData = weapon_data;
		}
	}
}
