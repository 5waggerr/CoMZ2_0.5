using UnityEngine;

public class IapCenter : MonoBehaviour
{
	private static IapCenter instance;

	public static IapCenter Instance
	{
		// 0xe403c
		get
		{
			return instance;
		}
	}

	// 0xe4074
	private void Awake()
	{
		instance = this;
		Object.DontDestroyOnLoad(gameObject);
	}

	// 0xe40c0
	public static void CheckGameData()
	{
		if (!GameObject.Find("IapCenter"))
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("IapCenter")) as GameObject;
			gameObject.name = "IapCenter";
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
