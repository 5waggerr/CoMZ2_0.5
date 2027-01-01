using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class MainMapUIController : MonoBehaviour
{
	private static MainMapUIController instance;

	private bool is_inited;

	// 0xe43dc
	private List<UIPanelController> panel_set = new List<UIPanelController>();

	public TUIFade fade_panel;

	public GameObject main_mission_button;

	public GameObject side_mission_button1;

	public GameObject side_mission_button2;

	public GameObject daily_mission_button;

	public MissionInfoPanelController mission_info_panel;

	public DailyInfoPanelController daily_info_panel;

	public GameObject[] mission_tags;

	public TUILabel cash_label;

	// 0xe4468
	public static MainMapUIController Instance
	{
		get
		{
			return instance;
		}
	}

	// 0xe44a0
	public bool Inited
	{
		get
		{
			return is_inited;
		}
	}

	// 0xe44d4
	private void Awake()
	{
		instance = this;
		GameConfig.CheckGameConfig();
		GameData.CheckGameData();
	}

	// 0xe4520, 0x173120
	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return 1;
		while (!GameConfig.Instance.Load_finished)
		{
			yield return 1;
		}
		yield return 1;
		mission_tags = GameObject.FindGameObjectsWithTag("Map_Mission_Tag");
		List<GameObject> list = new List<GameObject>();
		GameObject[] array = mission_tags;
		foreach (GameObject item in array)
		{
			list.Add(item);
		}
		if (GameConfig.Instance.Main_Quest_Order.ContainsKey(GameData.Instance.main_mission_level))
		{
			int index = Random.Range(0, list.Count);
			main_mission_button.transform.position = list[index].transform.position;
			list.Remove(list[index]);
			main_mission_button.GetComponent<MapMissionButton>().quest_info = GameConfig.Instance.Main_Quest_Order[GameData.Instance.main_mission_level];
		}
		else
		{
			main_mission_button.SetActive(false);
		}
		if (GameData.Instance.side_quest_list.Count == 0)
		{
			GameData.Instance.ResetSideQuestOrder();
			GameData.Instance.SaveData();
		}
		int index2 = Random.Range(0, list.Count);
		side_mission_button1.transform.position = list[index2].transform.position;
		list.Remove(list[index2]);
		int index3 = GameData.Instance.side_quest_list[0];
		side_mission_button1.GetComponent<MapMissionButton>().quest_info = GameConfig.Instance.Side_Quest_Order[index3];
		side_mission_button1.GetComponent<MapMissionButton>().quest_info.RandomQuestScene();
		if (GameData.Instance.side_quest_list.Count > 1)
		{
			index2 = Random.Range(0, list.Count);
			side_mission_button2.transform.position = list[index2].transform.position;
			list.Remove(list[index2]);
			index3 = GameData.Instance.side_quest_list[1];
			side_mission_button2.GetComponent<MapMissionButton>().quest_info = GameConfig.Instance.Side_Quest_Order[index3];
			side_mission_button2.GetComponent<MapMissionButton>().quest_info.RandomQuestScene();
		}
		else
		{
			side_mission_button2.SetActive(false);
		}
		int index4 = Random.Range(0, list.Count);
		daily_mission_button.transform.position = list[index4].transform.position;
		list.Remove(list[index4]);
		panel_set.Add(mission_info_panel);
		panel_set.Add(daily_info_panel);
		HidePanels();
		if (cash_label != null)
		{
			cash_label.Text = GameData.Instance.total_cash.ToString();
		}
		GameData.Instance.reset_nist_time_finish = OnResetNistTimeFinish;
		GameData.Instance.reset_nist_time_error = OnResetNistTimeError;
		is_inited = true;
	}

	// 0xe4568
	private void Update()
	{
	}

	// 0xe4594
	private void OnDestroy()
	{
		GameData.Instance.reset_nist_time_finish = null;
		GameData.Instance.reset_nist_time_error = null;
		instance = null;
	}

	// 0xe4610
	public void MoveCameraTo(Transform trans)
	{
	}

	// 0xe4640
	public void HidePanels()
	{
		foreach (UIPanelController item in panel_set)
		{
			item.Hide();
		}
	}

	// 0xe4784
	public void OnBackButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			UnityEngine.Debug.Log("Back!");
			if (fade_panel != null)
			{
				fade_panel.FadeOut("UIMain");
			}
		}
	}

	// 0xe4828
	public void OnSideMissionButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			GameData.Instance.cur_quest_info = control.GetComponent<MapMissionButton>().quest_info;
			HidePanels();
			mission_info_panel.Show();
			mission_info_panel.mission_title.Text = "Mission type:" + GameData.Instance.cur_quest_info.mission_type;
			UnityEngine.Debug.Log("mission comment:" + GameData.Instance.cur_quest_info.mission_tag + " scene:" + GameData.Instance.cur_quest_info.scene_name);
		}
	}

	// 0xe49bc
	public void OnMainMissionButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			GameData.Instance.cur_quest_info = control.GetComponent<MapMissionButton>().quest_info;
			HidePanels();
			mission_info_panel.Show();
			mission_info_panel.mission_title.Text = "Mission type:" + GameData.Instance.cur_quest_info.mission_type;
			UnityEngine.Debug.Log("mission comment:" + GameData.Instance.cur_quest_info.mission_tag + " scene:" + GameData.Instance.cur_quest_info.scene_name);
		}
	}

	// 0xe4b50
	public void OnDailyMissionButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			GameData.Instance.StopActivityIndicator();
		}
	}

	// 0xe4bc4
	public void OnMissionCancelButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			UnityEngine.Debug.Log("OnMissionCancelButton!");
			HidePanels();
		}
	}

	// 0xe4c34
	public void OnMissionGoButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			UnityEngine.Debug.Log("OnMissionGoButton!");
			if (fade_panel != null)
			{
				GameData.Instance.loading_to_scene = GameData.Instance.cur_quest_info.scene_name;
				if (GameData.Instance.cur_quest_info.mission_type == MissionType.Daily)
				{
					GameData.Instance.daily_mission_count++;
					GameData.Instance.SaveDailyData();
				}
				fade_panel.FadeOut("Loading");
			}
		}
	}

	// 0xe4d70
	private void ResetCurNistTime()
	{
		UnityEngine.Debug.Log("ResetCurNistTime...");
		StartCoroutine(GameData.Instance.ResetCurServerTime());
	}

	// 0xe4df4
	private void OnResetNistTimeFinish()
	{
		daily_info_panel.OnConnectFinish();
	}

	// 0xe4e34
	private void OnResetNistTimeError()
	{
		daily_info_panel.OnConnectError();
	}
}
