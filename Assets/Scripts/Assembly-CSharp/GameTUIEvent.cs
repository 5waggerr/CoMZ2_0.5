using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTUIEvent : MonoBehaviour
{
	// 0xe39d8
	private void Start()
	{
	}

	// 0xe3a04
	private void Update()
	{
	}

	// 0xe3a30
	private void OnPauseButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			GameSceneController.Instance.OnGamePause();
		}
	}

	// 0xe3aa4
	private void OnWeaponButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3 && GameSceneController.Instance.player_controller.EnableReload())
		{
			GameSceneController.Instance.player_controller.WeaponReload();
		}
	}

	// 0xe3b48
	private void OnFinishButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			GameData.Instance.loading_to_scene = "UIMain";
			SceneManager.LoadScene("Loading");
		}
	}

	// 0xe3bd8
	private void OnQuitButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			GameSceneController.Instance.OnGameQuit();
		}
	}

	// 0xe3c4c
	private void OnResumeButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			GameSceneController.Instance.OnGameResume();
		}
	}

	// 0xe3cc0
	private void OnAddBulletButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			GameSceneController.Instance.OnAddBulletButton();
		}
	}

	// 0xe3d34
	private void OnMusicButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 1)
		{
			TAudioManager.instance.isMusicOn = true;
		}
		else if (eventType == 2)
		{
			TAudioManager.instance.isMusicOn = false;
		}
	}

	// 0xe3dc0
	private void OnSoudnButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 1)
		{
			TAudioManager.instance.isSoundOn = true;
		}
		else if (eventType == 2)
		{
			TAudioManager.instance.isSoundOn = false;
		}
	}

	// 0xe3e4c
	private void OnSliderChange(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 1)
		{
			GameData.Instance.sensitivity_ratio = wparam;
			GameData.Instance.sensitivity_ratio = Mathf.Clamp(GameData.Instance.sensitivity_ratio, 0.01f, 1f);
		}
	}

	// 0xe3f54
	private void OnCgSkip(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			control.gameObject.SetActive(false);
			GameSceneController.Instance.StopCameraRoam();
		}
	}
}
