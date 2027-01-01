using UnityEngine;

public class ImageSaveAniEvent : MonoBehaviour
{
	// 0x16d918
	public void OnAniEnd()
	{
		Camera.main.GetComponent<ImageSaveEffectManager>().eff_set.Remove(gameObject);
	}
}
