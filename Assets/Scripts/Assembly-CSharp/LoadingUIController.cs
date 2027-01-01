using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingUIController : MonoBehaviour
{
	private static LoadingUIController instance;

	public GameObject scene_tui_obj;

	public GameObject scene_camera_obj;

	public bool loading_finished;

	public static LoadingUIController Instance
	{
		// 0xe422c
		get
		{
			return instance;
		}
	}

	// 0xe4264
	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		Object.DontDestroyOnLoad(scene_tui_obj);
		instance = this;
		GameConfig.CheckGameConfig();
		GameData.CheckGameData();
	}

	// 0xe42c0, 0x172df4
	[DebuggerHidden]
	private IEnumerator Start()
	{
		while (!GameConfig.Instance.Load_finished)
		{
			yield return 1;
		}
		yield return 3;
		SceneManager.LoadScene(GameData.Instance.loading_to_scene);
		yield return 1;
		while (!loading_finished)
		{
			yield return 1;
		}
		Object.Destroy(scene_tui_obj);
		yield return 1;
		Object.Destroy(scene_camera_obj);
		yield return 1;
		Object.Destroy(base.gameObject);
		yield return 1;
	}

	// 0xe4308
	private void Update()
	{
	}

	// 0xe4334
	private void OnDestroy()
	{
		instance = null;
	}

	// 0xe4378
	public static void FinishedLoading()
	{
		if (instance != null)
		{
			instance.loading_finished = true;
		}
	}
}
