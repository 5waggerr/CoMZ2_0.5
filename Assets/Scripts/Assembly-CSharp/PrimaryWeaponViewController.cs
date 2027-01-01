using System.Collections.Generic;
using UnityEngine;

public class PrimaryWeaponViewController : MonoBehaviour
{
	private static PrimaryWeaponViewController m_instance;

	public GameObject m_goPrimWeap;

	public GameObject m_prebGatlin;

	public Transform m_transAvaCoHand;

	public Transform m_transAvaMiHand;

	public Transform m_transAvaSwHand;

	public Transform m_transAvaJoHand;

	public Transform m_transAvaDoHand;

	// 0x15aec4
	private UI_MAIN_AVATAR_TYPE m_avatarType = UI_MAIN_AVATAR_TYPE.TYPE_NONE;

	public UIMainAvatarPanelController m_avatar_panel_controller;

	public MainAvatarController m_avatarController;

	public GameObject m_view_single_primary_weapon;

	public GameObject m_scroll_view_primary_weapons;

	public GameObject m_scroll_view_primary_weapon;

	public UI_WEAPON_ID m_craftCurrentItem;

	public GameObject m_view_primary_weapon_detail;

	public TGCData m_currencyView;

	private List<GameObject> m_list_scroll_go;

	private UIPlayerData m_player_data;

	public bool m_is_get_hero_data;

	public float item_space = 100f;

	private bool m_getDataOthers;

	// 0x15af3c
	public static PrimaryWeaponViewController Instance()
	{
		return m_instance;
	}

	// 0x15af74
	public UIPlayerData GetPlayerData()
	{
		return m_player_data;
	}

	// 0x15afa8
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ParseDataPrimaryWeapon);
		EventCenter.Instance.Register<UIDataEvent.EventBackUpgradePrimWeap>(UpgradPrimWeap);
		EventCenter.Instance.Register<UIDataEvent.EventCraftPrimWeapComp>(CraftWeap);
		EventCenter.Instance.Register<UIDataEvent.EventChagPrimWeapComp>(ChangeWeap);
		EventCenter.Instance.Register<UIDataEvent.EventBuyBulletComp>(BuyBulletComp);
	}

	// 0x15b200
	private void Start()
	{
		m_instance = this;
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventplayer", "primaryweapon"));
	}

	// 0x15b2c0
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(ParseDataPrimaryWeapon);
		EventCenter.Instance.Unregister<UIDataEvent.EventBackUpgradePrimWeap>(UpgradPrimWeap);
		EventCenter.Instance.Unregister<UIDataEvent.EventChagPrimWeapComp>(ChangeWeap);
	}

	// 0x15b430
	private void Update()
	{
		if (base.gameObject.transform.localPosition.x == 0f && base.gameObject.transform.localPosition.y == 0f && base.gameObject.activeSelf && !m_is_get_hero_data)
		{
			GetWeaponData();
			m_avatarController = MainViewController.Instance.m_cur_avatar_controller;
			m_is_get_hero_data = true;
		}
	}

	// 0x15b578
	public void ParseDataPrimaryWeapon(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (pEvent.GetUISenderName() != "primaryweapon")
		{
			return;
		}
		UIGameData gameData = pEvent.GetGameData();
		if (pEvent.GetEventName() == "eventindexhero")
		{
			UIHeroData heroData = gameData.HeroData;
			m_avatarType = heroData.m_avatar_type;
			List<UIWeaponData> weaponData = gameData.GetWeaponData();
			if (m_list_scroll_go == null)
			{
				m_list_scroll_go = new List<GameObject>(15);
				m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().pageX = new float[weaponData.Count];
				float num = 0f;
				float num2 = 0f;
				for (int i = 0; i < weaponData.Count; i++)
				{
					UIWeaponData uIWeaponData = weaponData[i];
					if (uIWeaponData.m_id == heroData.m_primary_weapon_id)
					{
						m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().cur_page = i;
						m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().position = new Vector3((0f - item_space) * (float)i, m_scroll_view_primary_weapon.transform.localPosition.y);
						m_scroll_view_primary_weapon.transform.localPosition = new Vector3((0f - item_space) * (float)i, m_scroll_view_primary_weapon.transform.localPosition.y, m_scroll_view_primary_weapon.transform.localPosition.z);
						m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId = uIWeaponData.m_id;
						m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().HeroEquipWeapId = heroData.m_primary_weapon_id;
						m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().ChangeValue(uIWeaponData);
					}
					m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().pageX[i] = num;
					num -= item_space;
					GameObject gameObject = (GameObject)Object.Instantiate(m_view_single_primary_weapon);
					m_list_scroll_go.Add(gameObject);
					gameObject.GetComponent<SinglePrimaryWeaponViewController>().Page = i;
					gameObject.name = "goSinglePrimaryWeapon" + i;
					gameObject.transform.parent = m_scroll_view_primary_weapon.transform;
					gameObject.transform.localPosition = new Vector3(num2, 0f, gameObject.transform.position.z);
					num2 += item_space;
					gameObject.GetComponent<SinglePrimaryWeaponViewController>().SetWeaponData(uIWeaponData);
				}
				m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().rangeXMax = 0f;
				m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().rangeXMin = num;
				m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().borderXMax = 0f;
				m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().borderXMin = num;
				m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().SetPrimaryWeaponData(weaponData);
				return;
			}
			if (m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId == UI_WEAPON_ID.ID_NONE || m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId == heroData.m_primary_weapon_id)
			{
				for (int j = 0; j < weaponData.Count; j++)
				{
					UIWeaponData uIWeaponData2 = weaponData[j];
					if (uIWeaponData2.m_id == heroData.m_primary_weapon_id)
					{
						m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().ResetScrollState();
						m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().cur_page = j;
						m_scroll_view_primary_weapon.transform.localPosition = new Vector3((0f - item_space) * (float)j, m_scroll_view_primary_weapon.transform.localPosition.y, m_scroll_view_primary_weapon.transform.localPosition.z);
						m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().position = new Vector3((0f - item_space) * (float)j, m_scroll_view_primary_weapon.transform.localPosition.y);
						m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId = uIWeaponData2.m_id;
						m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().HeroEquipWeapId = heroData.m_primary_weapon_id;
						m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().ChangeValue(uIWeaponData2);
						break;
					}
				}
			}
			else
			{
				for (int k = 0; k < weaponData.Count; k++)
				{
					UIWeaponData uIWeaponData3 = weaponData[k];
					if (uIWeaponData3.m_id == m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId)
					{
						m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().ResetScrollState();
						m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().cur_page = k;
						m_scroll_view_primary_weapon.transform.localPosition = new Vector3((0f - item_space) * (float)k, m_scroll_view_primary_weapon.transform.localPosition.y, m_scroll_view_primary_weapon.transform.localPosition.z);
						m_scroll_view_primary_weapons.GetComponent<HHTUIScrollerEx>().position = new Vector3((0f - item_space) * (float)k, m_scroll_view_primary_weapon.transform.localPosition.y);
						m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().CurWeapId = uIWeaponData3.m_id;
						m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().ChangeValue(uIWeaponData3);
						break;
					}
				}
			}
			for (int l = 0; l < m_list_scroll_go.Count; l++)
			{
				m_list_scroll_go[l].GetComponent<SinglePrimaryWeaponViewController>().SetWeaponData(weaponData[l]);
			}
			m_view_primary_weapon_detail.GetComponent<PrimaryWeaponDetailViewController>().SetPrimaryWeaponData(weaponData);
		}
		else if (pEvent.GetEventName() == "eventplayer")
		{
			m_player_data = gameData.GetPlayerData();
		}
	}

	// 0x15c66c
	public void GetWeaponData()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventindexhero", "primaryweapon"));
	}

	// 0x15c714
	public void UpgradPrimWeap(object sender, UIDataEvent.EventBackUpgradePrimWeap pEvent)
	{
		if (pEvent.IsSuc)
		{
			TGCData.Instance().GetPlayerData();
			GetWeaponData();
		}
		else
		{
			Debug.Log("Upgrad prim weap fal");
		}
	}

	// 0x15c798
	private void CraftWeap(object sender, UIDataEvent.EventCraftPrimWeapComp pEvent)
	{
		if (pEvent.GetCompleted())
		{
			Debug.Log("C CraftPrimWeap Suc");
			TGCData.Instance().GetPlayerData();
			m_craftCurrentItem = pEvent.GetPrimWeapId();
			m_getDataOthers = true;
			GetWeaponData();
		}
	}

	// 0x15c82c
	private void ChangeWeap(object sender, UIDataEvent.EventChagPrimWeapComp pEvent)
	{
		if (pEvent.GetCompleted())
		{
			Debug.Log("C ChangePrimWeap Suc");
			GetWeaponData();
			m_avatar_panel_controller.GetAvatarData();
		}
	}

	// 0x15c8a0
	private void BuyBulletComp(object sender, UIDataEvent.EventBuyBulletComp pEvent)
	{
		if (pEvent.Result)
		{
			m_currencyView.GetPlayerData();
			m_getDataOthers = true;
			GetWeaponData();
		}
		else
		{
			Debug.Log("buy bullet fal");
		}
	}
}
