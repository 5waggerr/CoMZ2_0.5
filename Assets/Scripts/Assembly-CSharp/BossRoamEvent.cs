using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class BossRoamEvent : MonoBehaviour, IRoamEvent
{
	private float fade_time;

	public GameObject boss_view_obj;

	// 0xa6434
	public void OnRoamTrigger()
	{
		UnityEngine.Debug.Log("on roam triger!");
	}

	// 0xa6474
	public void OnRoamStop()
	{
		UnityEngine.Debug.Log("on roam stop!");
		if (GameSceneController.Instance.IsSkipCg)
		{
			return;
		}
		if (GetComponent<CameraFadeEvent>() != null)
		{
			CameraFadeEvent component = GetComponent<CameraFadeEvent>();
			if (component.isFadeOut)
			{
				component.on_fadeout_end = OnBossSpawn;
			}
		}
		else
		{
			OnBossSpawn();
		}
	}

	// 0xa6578
	private void OnBossSpawn()
	{
		AnimationUtil.PlayAnimate(boss_view_obj.transform.parent.gameObject, "Take 001", WrapMode.Once);
		GameSceneController.Instance.enable_boss_spawn = true;
		Invoke("OnCamerShakeBegin", 0.05f);
		Invoke("OnCamerShakeOver", boss_view_obj.transform.parent.gameObject.GetComponent<Animation>()["Take 001"].length);
	}

	// 0xa66c8, 0x16e550
	[DebuggerHidden]
	private IEnumerator OnGameCgEnd()
	{
		yield return new WaitForSeconds(fade_time);
		GameSceneController.Instance.OnGameCgEnd();
		yield return 1;
		CameraFade.Clear();
	}

	// 0xa6710
	private void OnCamerShakeOver()
	{
		UnityEngine.Debug.Log("OnCamerShakeOver");
		GameSceneController.Instance.OnGameCgEnd();
	}

	// 0xa6770
	private void OnCamerShakeBegin()
	{
		UnityEngine.Debug.Log("OnCamerShakeBegin");
		Camera.main.transform.parent = boss_view_obj.transform;
		Camera.main.transform.localPosition = Vector3.zero;
		Camera.main.transform.localRotation = Quaternion.identity;
	}
}
