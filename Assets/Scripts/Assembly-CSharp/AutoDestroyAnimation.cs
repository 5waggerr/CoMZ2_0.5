using UnityEngine;

public class AutoDestroyAnimation : MonoBehaviour
{
	// 0xb4434
	public string ani_name = string.Empty;

	// 0xb4480
	private void Start()
	{
		AnimationUtil.PlayAnimate(base.gameObject, ani_name, WrapMode.ClampForever);
	}

	// 0xb44c4
	private void Update()
	{
		if (AnimationUtil.IsAnimationPlayedPercentage(base.gameObject, ani_name, 1f))
		{
			Object.Destroy(base.gameObject);
		}
	}
}
