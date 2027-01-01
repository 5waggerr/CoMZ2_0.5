using UnityEngine;
using UnityEngine.SceneManagement;

public class MainUIEvent : MonoBehaviour
{
	public TUIFade fade_bg;

	private bool open_fade;

	private float fade_time;

	private float fade_total_time;

	// 0x14f910
	private string next_scene = string.Empty;

	// 0x14f95c
	private void Start()
	{
	}

	// 0x14f988
	private void Update()
	{
		if (open_fade)
		{
			fade_total_time += Time.deltaTime;
			if (fade_total_time >= fade_time)
			{
				SceneManager.LoadScene(next_scene);
			}
		}
	}

	// 0x14fa10
	public void OnButtonClickHonorRoomEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickHonorRoomEvent");
			MainViewController.Instance.HidePanels();
			MainViewController.Instance.ShowHonorRoomPanel();
		}
	}

	// 0x14fab8
	public void OnButtonClickSettingsEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickSettingsEvent");
			MainViewController.Instance.HidePanels();
			MainViewController.Instance.ShowSettingsPanel();
		}
	}

	// 0x14fb60
	public void OnButtonClickDailyRecordEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickDailyRecordEvent");
			MainViewController.Instance.HidePanels();
			MainViewController.Instance.ShowDailyRecordPanel();
		}
	}

	// 0x14fc08
	public void OnButtonClickBankEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickBankEvent");
			MainViewController.Instance.HidePanels();
			MainViewController.Instance.ShowBankPanel();
		}
	}

	// 0x14fcb0
	public void OnButtonClickMapEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickMapEvent");
			if (!open_fade)
			{
				open_fade = true;
				if (fade_bg != null)
				{
					fade_time = fade_bg.fadeOutTime;
					next_scene = "UIMap";
					fade_bg.FadeOut();
				}
				else
				{
					Debug.Log("error! no fade!");
				}
			}
		}
	}

	// 0x14fd90
	public void GoToMapScene()
	{
		if (!open_fade)
		{
			open_fade = true;
			if (fade_bg != null)
			{
				fade_time = fade_bg.fadeOutTime;
				next_scene = "UIMap";
				fade_bg.FadeOut();
				GameData.Instance.SaveData();
			}
			else
			{
				Debug.Log("error! no fade!");
			}
		}
	}

	// 0x14fe54
	public void OnButtonClickBackEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickBackEvent");
			MainViewController.Instance.BackPanel();
			MainViewController component = base.gameObject.GetComponent<MainViewController>();
			component.m_main_camera.MoveCamera(component.m_camera_ori_trans);
			component.m_cur_avatar_controller.SetHeroState(component.m_cur_avatar_controller.m_hero_state_idle_a);
		}
	}

	// 0x14ff34
	public void OnButtonClickSettingEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickSettingEvent");
		}
	}
}
