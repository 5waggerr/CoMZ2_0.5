using UnityEngine;

public class SceneAwake : MonoBehaviour
{
	public GameObject scene_base;

	// 0xe526c
	private void Awake()
	{
		GameObject gameObject = Object.Instantiate(scene_base, Vector3.zero, Quaternion.identity) as GameObject;
		gameObject.transform.Find("TUI").gameObject.transform.parent = null;
		Object.Destroy(base.gameObject);
	}
}
