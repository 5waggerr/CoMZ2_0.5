using System.Collections.Generic;
using UnityEngine;

public class SecdaryWeapViewContrl : MonoBehaviour
{
	private static SecdaryWeapViewContrl m_instance;

	public GameObject m_view_single_weapon;

	public GameObject m_scroll_view_weapons;

	public GameObject m_scroll_view_weapon;

	public GameObject m_view_weapon_detail;

	private List<GameObject> m_list_scroll_go;

	private UIPlayerData m_player_data;

	public bool m_is_get_hero_data;

	// 0x15e008
	private float item_space = 100f;

	private Transform m_trans;

	// 0x15e078
	public static SecdaryWeapViewContrl Instance()
	{
		return m_instance;
	}

	// 0x15e0b0
	public UIPlayerData GetPlayerData()
	{
		return m_player_data;
	}

	// 0x15e0e4
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ParseDataWeapon);
		EventCenter.Instance.Register<UIDataEvent.EventBackUpgradeWeap>(UpgradSecdWeap);
		EventCenter.Instance.Register<UIDataEvent.EventChagSecdWeapComp>(ChangeWeap);
	}

	// 0x15e264
	private void Start()
	{
		m_instance = this;
		m_trans = base.gameObject.transform;
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventplayer", "secondaryweapon"));
	}

	// 0x15e338
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(ParseDataWeapon);
		EventCenter.Instance.Unregister<UIDataEvent.EventBackUpgradeWeap>(UpgradSecdWeap);
		EventCenter.Instance.Unregister<UIDataEvent.EventChagSecdWeapComp>(ChangeWeap);
	}

	// 0x15e4a8
	private void Update()
	{
		if (m_trans.localPosition.x == 0f && m_trans.localPosition.y == 0f && base.gameObject.activeSelf && !m_is_get_hero_data)
		{
			GetWeaponData();
			m_is_get_hero_data = true;
		}
	}

	// 0x15e5ac
	public void ParseDataWeapon(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (pEvent.GetUISenderName() != "secondaryweapon")
		{
			return;
		}
		UIGameData gameData = pEvent.GetGameData();
		if (pEvent.GetEventName() == "eventindexhero")
		{
			UIHeroData heroData = gameData.HeroData;
			List<UIWeaponData> secondary_weapons = heroData.m_secondary_weapons;
			if (m_list_scroll_go == null)
			{
				m_list_scroll_go = new List<GameObject>(15);
				m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().pageX = new float[secondary_weapons.Count];
				float num = 0f;
				float num2 = 0f;
				for (int i = 0; i < secondary_weapons.Count; i++)
				{
					UIWeaponData uIWeaponData = secondary_weapons[i];
					if (uIWeaponData.m_id == heroData.m_secondary_weapon_id)
					{
						m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().cur_page = i;
						m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().position = new Vector3((0f - item_space) * (float)i, m_scroll_view_weapon.transform.localPosition.y);
						m_scroll_view_weapon.transform.localPosition = new Vector3((0f - item_space) * (float)i, m_scroll_view_weapon.transform.localPosition.y, m_scroll_view_weapon.transform.localPosition.z);
						m_view_weapon_detail.GetComponent<SecdaryWeapDetViewContrl>().CurWeapId = uIWeaponData.m_id;
						m_view_weapon_detail.GetComponent<SecdaryWeapDetViewContrl>().HeroEquipWeapId = heroData.m_secondary_weapon_id;
						m_view_weapon_detail.GetComponent<SecdaryWeapDetViewContrl>().ChangeValue(uIWeaponData);
					}
					m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().pageX[i] = num;
					num -= item_space;
					GameObject gameObject = (GameObject)Object.Instantiate(m_view_single_weapon);
					m_list_scroll_go.Add(gameObject);
					gameObject.GetComponent<SinglePrimaryWeaponViewController>().Page = i;
					gameObject.name = "goSingleSecondaryWeapon" + i;
					gameObject.transform.parent = m_scroll_view_weapon.transform;
					gameObject.transform.localPosition = new Vector3(num2, 0f, gameObject.transform.position.z);
					num2 += item_space;
					gameObject.GetComponent<SinglePrimaryWeaponViewController>().SetWeaponData(uIWeaponData);
				}
				m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().rangeXMax = 0f;
				m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().rangeXMin = num;
				m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().borderXMax = 0f;
				m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().borderXMin = num;
				m_view_weapon_detail.GetComponent<SecdaryWeapDetViewContrl>().SetSecondaryWeaponData(secondary_weapons);
			}
			else
			{
				for (int j = 0; j < secondary_weapons.Count; j++)
				{
					UIWeaponData uIWeaponData2 = secondary_weapons[j];
					if (uIWeaponData2.m_id == heroData.m_secondary_weapon_id)
					{
						m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().ResetScrollState();
						m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().cur_page = j;
						m_scroll_view_weapon.transform.localPosition = new Vector3((0f - item_space) * (float)j, m_scroll_view_weapon.transform.localPosition.y, m_scroll_view_weapon.transform.localPosition.z);
						m_scroll_view_weapons.GetComponent<HHTUIScrollerEx>().position = new Vector3((0f - item_space) * (float)j, m_scroll_view_weapon.transform.localPosition.y);
						m_view_weapon_detail.GetComponent<SecdaryWeapDetViewContrl>().CurWeapId = uIWeaponData2.m_id;
						m_view_weapon_detail.GetComponent<SecdaryWeapDetViewContrl>().HeroEquipWeapId = heroData.m_secondary_weapon_id;
						m_view_weapon_detail.GetComponent<SecdaryWeapDetViewContrl>().ChangeValue(uIWeaponData2);
						break;
					}
				}
				for (int k = 0; k < m_list_scroll_go.Count; k++)
				{
					m_list_scroll_go[k].GetComponent<SinglePrimaryWeaponViewController>().SetWeaponData(secondary_weapons[k]);
				}
				m_view_weapon_detail.GetComponent<SecdaryWeapDetViewContrl>().SetSecondaryWeaponData(secondary_weapons);
			}
		}
		else if (pEvent.GetEventName() == "eventplayer")
		{
			m_player_data = gameData.GetPlayerData();
		}
	}

	// 0x15f290
	public void GetWeaponData()
	{
		Debug.Log("GetWeaponData");
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventindexhero", "secondaryweapon"));
	}

	// 0x15f34c
	private void ChangeWeap(object sender, UIDataEvent.EventChagSecdWeapComp pEvent)
	{
		if (pEvent.GetCompleted())
		{
			Debug.Log("C ChangeSecdWeap Suc");
			GetWeaponData();
		}
	}

	// 0x15f3ac
	public void UpgradSecdWeap(object sender, UIDataEvent.EventBackUpgradeWeap pEvent)
	{
		if (pEvent.IsSuc)
		{
			Debug.Log("Upgrad secd weap suc");
			TGCData.Instance().GetPlayerData();
			GetWeaponData();
		}
		else
		{
			Debug.Log("Upgrad secd weap fal");
		}
	}
}
