using UnityEngine;

public static class GameObjectCompat
{
	public static void SetActiveRecursive(this GameObject go, bool state)
	{
		go.SetActive(state);
		foreach (Transform child in go.transform)
		{
			SetActiveRecursive(child.gameObject, state);
		}
	}
}
