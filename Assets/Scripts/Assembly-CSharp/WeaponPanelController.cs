using System.Collections.Generic;
using UnityEngine;

public class WeaponPanelController : UIPanelController
{
	public enum WeaponPanelType
	{
		None = 0,
		Primary = 1,
		Secondary = 2
	}

	public TUIScrollerEx weapon_scroller;

	public GameObject weapon_item;

	// 0x1133ec
	public float item_space = 230f;

	public TUIButtonClick unlock_button;

	public TUIButtonClick buy_button;

	public TUIButtonClick equip_button;

	public TUIButtonClick upgrade_button;

	public TUIButtonClick bullet_button;

	public WeaponInfoPanelController info_panel;

	public ShopWeaponItemController cur_choice_weapon;

	// 0x1133ec
	public List<ShopWeaponItemController> weapon_item_list = new List<ShopWeaponItemController>();

	// 0x1133ec
	protected Vector3 weapon_scroller_pos_ori = Vector3.zero;

	protected WeaponPanelType panel_type;

	// 0x11348c
	public virtual void Start()
	{
		weapon_scroller_pos_ori = weapon_scroller.scrollObject.transform.localPosition;
	}

	// 0x113504
	public void Update()
	{
	}

	// 0x113530
	public void InitWeaponList(List<WeaponData> weapon_list)
	{
		weapon_scroller.pageX = new float[weapon_list.Count];
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < weapon_list.Count; i++)
		{
			weapon_scroller.pageX[i] = num;
			num -= item_space;
			GameObject gameObject = Object.Instantiate(weapon_item) as GameObject;
			gameObject.transform.parent = weapon_scroller.scrollObject.transform;
			gameObject.transform.localPosition = new Vector3(num2, 0f, gameObject.transform.position.z);
			num2 += item_space;
			gameObject.GetComponent<ShopWeaponItemController>().ResetWeaponData(weapon_list[i]);
			gameObject.GetComponent<ShopWeaponItemController>().page_index = i;
			weapon_item_list.Add(gameObject.GetComponent<ShopWeaponItemController>());
		}
		weapon_scroller.rangeXMax = 0f;
		weapon_scroller.rangeXMin = num;
		weapon_scroller.borderXMax = 0f;
		weapon_scroller.borderXMin = num;
	}

	// 0x1138ec
	public void InitWeaponChoice(string cur_weapon)
	{
		ShopWeaponItemController shopWeaponItemController = null;
		for (int i = 0; i < weapon_item_list.Count; i++)
		{
			if (cur_weapon == weapon_item_list[i].weapon.weapon_name)
			{
				shopWeaponItemController = weapon_item_list[i];
			}
		}
		if (shopWeaponItemController != null)
		{
			ResetChoiceWeapon(shopWeaponItemController);
		}
		if (cur_choice_weapon != null)
		{
			weapon_scroller.position = new Vector2(0f - cur_choice_weapon.transform.position.x, weapon_scroller.scrollObject.transform.position.y);
			weapon_scroller.cur_page = cur_choice_weapon.page_index;
			weapon_scroller.scrollObject.transform.position = new Vector3(0f - cur_choice_weapon.transform.position.x, weapon_scroller.scrollObject.transform.position.y, weapon_scroller.scrollObject.transform.position.z);
		}
	}

	// 0x113c4c
	public virtual void ResetWeaponScroller(List<WeaponData> weapon_list, string cur_weapon)
	{
		cur_choice_weapon = null;
		weapon_scroller.scrollObject.transform.localPosition = weapon_scroller_pos_ori;
		InitWeaponList(weapon_list);
		InitWeaponChoice(cur_weapon);
	}

	// 0x113cec
	public void ResetChoiceWeapon(ShopWeaponItemController weapon)
	{
		cur_choice_weapon = weapon;
		ResetButtonsState();
	}

	// 0x113d2c
	public void ResetButtonsState()
	{
		if (cur_choice_weapon != null)
		{
			if (cur_choice_weapon.weapon.exist_state == WeaponExistState.Owned)
			{
				unlock_button.gameObject.SetActive(false);
				buy_button.gameObject.SetActive(false);
				equip_button.gameObject.SetActive(true);
				upgrade_button.gameObject.SetActive(true);
				bullet_button.gameObject.SetActive(true);
			}
			else if (cur_choice_weapon.weapon.exist_state == WeaponExistState.Unlocked)
			{
				unlock_button.gameObject.SetActive(false);
				buy_button.gameObject.SetActive(true);
				equip_button.gameObject.SetActive(false);
				upgrade_button.gameObject.SetActive(false);
				bullet_button.gameObject.SetActive(false);
			}
			else if (cur_choice_weapon.weapon.exist_state == WeaponExistState.Locked)
			{
				unlock_button.gameObject.SetActive(false);
				buy_button.gameObject.SetActive(false);
				equip_button.gameObject.SetActive(false);
				upgrade_button.gameObject.SetActive(false);
				bullet_button.gameObject.SetActive(false);
			}
		}
		if (info_panel != null)
		{
			info_panel.ResetWeaponInfo(cur_choice_weapon);
		}
		if (panel_type == WeaponPanelType.Secondary)
		{
			bullet_button.gameObject.SetActive(false);
		}
	}

	// 0x113fe4
	public ShopWeaponItemController GetCurChoiceWeapon(int index)
	{
		foreach (ShopWeaponItemController item in weapon_item_list)
		{
			if (item.page_index == index)
			{
				return item;
			}
		}
		return null;
	}

	// 0x114138
	public void OnScrollEnd()
	{
		ResetChoiceWeapon(GetCurChoiceWeapon(weapon_scroller.cur_page));
	}

	// 0x114180
	public void OnBuyButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3 && !(cur_choice_weapon == null))
		{
			cur_choice_weapon.weapon.Buy();
			Debug.Log("buy weapon:" + cur_choice_weapon.weapon.weapon_name);
			ResetButtonsState();
		}
	}

	// 0x114228
	public void OnEquipButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3 && !(cur_choice_weapon == null))
		{
			if (ShopUISceneController.Instance.cur_avatar != null)
			{
				ShopUISceneController.Instance.cur_avatar.avatar_data.EquipWeapon(cur_choice_weapon.weapon);
				ShopUISceneController.Instance.cur_avatar.ResetPrimaryWeapon();
			}
			Debug.Log("equip weapon:" + cur_choice_weapon.weapon.weapon_name);
			ResetButtonsState();
		}
	}

	// 0x114338
	public void OnUnlockButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3 && !(cur_choice_weapon == null))
		{
			cur_choice_weapon.weapon.Unlock();
			Debug.Log("unlock weapon:" + cur_choice_weapon.weapon.weapon_name);
			ResetButtonsState();
		}
	}

	// 0x1143e0
	public void OnUpgradeButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3 && !(cur_choice_weapon == null))
		{
			cur_choice_weapon.weapon.Upgrade();
			Debug.Log("upgrade weapon:" + cur_choice_weapon.weapon.weapon_name);
			ResetButtonsState();
		}
	}

	// 0x114488
	public void OnBulletButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3 && !(cur_choice_weapon == null))
		{
			cur_choice_weapon.weapon.BuyBulletShop();
			ResetButtonsState();
		}
	}
}
