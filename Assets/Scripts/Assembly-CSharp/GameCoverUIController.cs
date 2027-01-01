using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class GameCoverUIController : MonoBehaviour
{
	public TUIFade fade;

	// 0xd8078
	private void Awake()
	{
		GameConfig.CheckGameConfig();
		GameData.CheckGameData();
		MenuAudioController.CheckGameMenuAudio();
	}

	// 0xd80b0
	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return 3;
		yield return 1;
	}

	// 0xd80f0
	private void Update()
	{
	}

	// 0xd811c
	private void OnStartButton(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			UnityEngine.Debug.Log("Game start!");
			control.gameObject.SetActive(false);
			GameData.Instance.loading_to_scene = "UIMain";
			fade.FadeOut("Loading");
		}
	}
}
