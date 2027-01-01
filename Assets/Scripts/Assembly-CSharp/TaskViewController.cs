using UnityEngine;

public class TaskViewController : MonoBehaviour
{
	public GameObject m_task_panel;

	public GameObject m_lab_token;

	public GameObject labGold;

	public GameObject labCrystal;

	public GameObject labRewardGold;

	public GameObject labRewardCrystal;

	public GameObject labPurpose;

	private static TaskViewController m_instance;

	public static TaskViewController Instance
	{
		// 0x16081c
		get
		{
			return m_instance;
		}
	}

	// 0x160854
	private void Awake()
	{
		m_instance = this;
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(PaseDataTask);
	}

	// 0x160918
	private void Start()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventplayer", "task"));
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventtask", "task"));
		EventCenter.Instance.Publish(this, new UIDataEvent.EventStoreIndex("eventtaskindex", 3));
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventindextask", "task"));
	}

	// 0x160b20
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(PaseDataTask);
	}

	// 0x160bbc
	private void Update()
	{
	}

	// 0x160be8
	private void PaseDataTask(object sender, UIDataEvent.EventSendData pEvent)
	{
		UIGameData gameData = pEvent.GetGameData();
		if (pEvent.GetEventName() == "eventplayer")
		{
			UIPlayerData playerData = gameData.GetPlayerData();
			m_lab_token.GetComponent<TUILabel>().Text = playerData.m_token.ToString();
			labGold.GetComponent<TUILabel>().Text = playerData.m_gold.ToString();
			labCrystal.GetComponent<TUILabel>().Text = playerData.m_crystal.ToString();
		}
		else if (pEvent.GetEventName() == "eventindextask")
		{
			UITaskData taskData = gameData.TaskData;
			labRewardGold.GetComponent<TUILabel>().Text = "X " + taskData.m_reward.m_gold.ToString();
			labRewardCrystal.GetComponent<TUILabel>().Text = "X " + taskData.m_reward.m_crystal.ToString();
			labPurpose.GetComponent<TUILabel>().Text = taskData.m_purpose;
		}
	}

	// 0x160e4c
	public void ShowTaskPanel(bool b_param)
	{
		m_task_panel.transform.localPosition = new Vector3(0f, 0f, base.transform.localPosition.z);
		m_task_panel.SetActive(b_param);
	}
}
