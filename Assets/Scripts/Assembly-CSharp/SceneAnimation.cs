using UnityEngine;

public class SceneAnimation : MonoBehaviour
{
	// 0x10c8a4
	public string ani_name = string.Empty;

	public WrapMode mode = WrapMode.Once;

	// 0x10c8f8
	private void Start()
	{
		if (GetComponent<Animation>() != null)
		{
			GetComponent<Animation>()[ani_name].clip.wrapMode = mode;
			GetComponent<Animation>().Play(ani_name);
		}
	}

	// 0x10c994
	private void Update()
	{
	}
}
