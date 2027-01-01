using UnityEngine;

public class SceneRoamEvent : MonoBehaviour, IRoamEvent
{
	// 0xa6a14
	public void OnRoamTrigger()
	{
		Debug.Log("on roam triger!");
	}

	// 0xa6a54
	public void OnRoamStop()
	{
		Debug.Log("on roam stop!");
		if (!GameSceneController.Instance.IsSkipCg)
		{
			if (GetComponent<CameraFadeEvent>() != null)
			{
				if (GetComponent<CameraFadeEvent>().isFadeOut)
				{
					GetComponent<CameraFadeEvent>().on_fadeout_end = OnGameCgEnd;
				}
			}
			else
			{
				OnGameCgEnd();
			}
		}
	}

	// 0xa6b58
	private void OnGameCgEnd()
	{
		GameSceneController.Instance.OnGameCgEnd();
	}
}
