using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopUISceneController : MonoBehaviour
{
	private static ShopUISceneController instance;

	public ShopUICamera main_camera;

	public UIPlatformInputController input_controller;

	private bool is_inited;

	public Transform camera_ori_tans;

	public UIPanelController avatar_panel;

	public UIPanelController main_panel;

	public UIPanelController primary_weapon_panel;

	public UIPanelController secondary_weapon_panel;

	// 0xe538c
	public List<AvatarShopController> avatar_set = new List<AvatarShopController>();

	private List<UIPanelController> panel_set = new List<UIPanelController>();

	public AvatarShopController cur_avatar;

	public GameObject cur_avatar_eff;

	// 0xe5444
	public static ShopUISceneController Instance
	{
		get
		{
			return instance;
		}
	}

	// 0xe547c
	public bool Inited
	{
		get
		{
			return is_inited;
		}
	}

	// 0xe54b0
	private void Awake()
	{
		instance = this;
		GameConfig.CheckGameConfig();
		GameData.CheckGameData();
		GameData.Instance.scene_state = GameData.GameSceneState.Shop;
		GameObject gameObject = base.transform.Find("AvatarSet").gameObject;
		int childCount = gameObject.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			AvatarShopController component = gameObject.transform.GetChild(i).gameObject.GetComponent<AvatarShopController>();
			if (component != null)
			{
				component.InitAvatarData(GameData.Instance.AvatarData_Set[component.avatar_type]);
				avatar_set.Add(component);
				if (GameData.Instance.AvatarData_Set[component.avatar_type].exist_state == AvatarExistState.Owned)
				{
					component.gameObject.SetActive(true);
				}
				else
				{
					component.gameObject.SetActive(false);
				}
				if (component.avatar_type == GameData.Instance.cur_avatar && cur_avatar_eff != null)
				{
					cur_avatar_eff.transform.position = component.transform.position;
				}
			}
		}
	}

	// 0xe572c, 0x173b80
	[DebuggerHidden]
	private IEnumerator Start()
	{
		while (input_controller == null)
		{
			yield return 1;
			input_controller = GetComponent<UIPlatformInputController>();
		}
		while (main_camera == null)
		{
			yield return 1;
		}
		yield return 1;
		while (!GameConfig.Instance.Load_finished)
		{
			yield return 1;
		}
		yield return 1;
		panel_set.Add(avatar_panel);
		panel_set.Add(main_panel);
		panel_set.Add(primary_weapon_panel);
		panel_set.Add(secondary_weapon_panel);
		HidePanels();
		main_panel.Show();
		is_inited = true;
		LoadingUIController.FinishedLoading();
	}

	// 0xe5774
	private void Update()
	{
	}

	// 0xe57a0
	private void OnDestroy()
	{
		instance = null;
	}

	// 0xe57e4
	public void MoveCameraTo(Transform trans)
	{
	}

	// 0xe5814
	public void OnPrimeWeaponButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			ShowPrimaryWeaponPanel(cur_avatar.avatar_data.primary_equipment);
		}
	}

	// 0xe587c
	public void OnSecondaryWeaponButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			ShowSecondaryWeaponPanel();
		}
	}

	// 0xe58d8
	public void ShowAvatarPanel(AvatarShopController avatar)
	{
		cur_avatar = avatar;
		main_camera.SmoothCameraTo(cur_avatar.camera_view_pos);
		cur_avatar.SetPlayerState(cur_avatar.ONCLICK_STATE);
		if (cur_avatar_eff != null)
		{
			cur_avatar_eff.transform.position = cur_avatar.transform.position;
		}
		HidePanels();
		((AvatarShopPanelController)avatar_panel).ResetAvatarPanel(cur_avatar);
		avatar_panel.Show();
		GameData.Instance.cur_avatar = cur_avatar.avatar_type;
	}

	// 0xe5a44
	public void ShowPrimaryWeaponPanel(string cur_weapon)
	{
		HidePanels();
		primary_weapon_panel.Show();
		((PrimaryWeaponPanelController)primary_weapon_panel).ResetWeaponScroller(GameData.Instance.GetPrimaryWeapons(), cur_weapon);
	}

	// 0xe5b18
	public void ShowSecondaryWeaponPanel()
	{
		HidePanels();
		secondary_weapon_panel.Show();
		((SecondaryWeaponPanelController)secondary_weapon_panel).ResetWeaponScroller(GameData.Instance.GetSecondaryWeaponsFor(cur_avatar.avatar_type), cur_avatar.avatar_data.secondary_equipment);
	}

	// 0xe5bf4
	public void HidePanels()
	{
		foreach (UIPanelController item in panel_set)
		{
			item.Hide();
		}
	}

	// 0xe5d38
	private void OnWeaponPanelBackButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			HidePanels();
			((AvatarShopPanelController)avatar_panel).ResetAvatarPanel(cur_avatar);
			avatar_panel.Show();
		}
	}

	// 0xe5e04
	private void OnAvatarPanelBackButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			HidePanels();
			main_panel.Show();
			main_camera.SmoothCameraTo(camera_ori_tans);
			cur_avatar.SetPlayerState(cur_avatar.IDLE_STATE);
		}
	}

	// 0xe5ea4
	public void OnGoButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			UnityEngine.Debug.Log("go!");
			SceneManager.LoadScene("UIMap");
		}
	}
}
