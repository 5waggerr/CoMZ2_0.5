using UnityEngine;

public class AnimCallBack : MonoBehaviour
{
	public GameObject[] targetObj;

	// 0x1613c4
	private void Awake()
	{
		if (targetObj == null)
		{
			Debug.LogError("targetObj is null!!");
		}
		for (int i = 0; i < targetObj.Length; i++)
		{
			int childCount = targetObj[i].transform.childCount;
			for (int j = 0; j < childCount; j++)
			{
				targetObj[i].transform.GetChild(j).gameObject.SetActive(false);
			}
			targetObj[i].SetActive(false);
		}
	}

	// 0x161510
	private void Start()
	{
	}

	// 0x16153c
	private void PlayEffect(int index)
	{
		if (targetObj[index] == null)
		{
			Debug.LogError("targetObj[" + index + "] is null!!");
		}
		int childCount = targetObj[index].transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			targetObj[index].transform.GetChild(i).gameObject.SetActive(true);
		}
		targetObj[index].SetActive(true);
	}
}
