using UnityEngine;

public class TAudioController : MonoBehaviour
{
	public delegate void OnAudioEventPlay(ref string eventName);

	// 0xba94
	public bool useAuidoEvent = true;

	private OnAudioEventPlay onAudioEventPlay;

	// 0xbad0
	public void PlayAudio(string objName)
	{
		if (!useAuidoEvent)
		{
			return;
		}
		if (onAudioEventPlay != null)
		{
			onAudioEventPlay(ref objName);
		}
		int num = objName.LastIndexOf('/');
		string text = objName.Substring(num + 1);
		Transform transform = base.transform.Find("Audio");
		if (transform == null)
		{
			GameObject gameObject = new GameObject("Audio");
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = Vector3.zero;
			transform = gameObject.transform;
		}
		GameObject gameObject2 = null;
		Transform transform2 = base.transform.Find("Audio/" + text);
		if (transform2 == null)
		{
			GameObject gameObject3 = Resources.Load("SoundEvent/" + objName) as GameObject;
			if (gameObject3 == null)
			{
				Debug.LogWarning(objName + " is null");
				return;
			}
			gameObject2 = Object.Instantiate(gameObject3) as GameObject;
			if (gameObject2 == null)
			{
				Debug.LogWarning(objName + " is null");
				return;
			}
			gameObject2.name = text;
			gameObject2.transform.parent = transform;
			gameObject2.transform.localPosition = Vector3.zero;
		}
		else
		{
			gameObject2 = transform2.gameObject;
		}
		ITAudioEvent component = gameObject2.GetComponent<ITAudioEvent>();
		if (component != null)
		{
			component.Trigger();
		}
	}

	// 0xbe90
	public void SetAudioEventPlayDelegate(OnAudioEventPlay onAudioEventDelegate)
	{
		onAudioEventPlay = onAudioEventDelegate;
	}

	// 0xbecc
	public void StopAudio(string audioName)
	{
		Transform transform = base.transform.Find("Audio/" + audioName);
		if ((bool)transform)
		{
			GameObject gameObject = transform.gameObject;
			ITAudioEvent component = gameObject.GetComponent<ITAudioEvent>();
			if (component != null)
			{
				component.Stop();
			}
		}
		else
		{
			Debug.LogWarning(GetComponent<AudioSource>() + " is null");
		}
	}

	// 0xbfc0
	[ContextMenu("PreLoad")]
	private void PreLoad()
	{
	}
}
