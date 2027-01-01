using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMapPanelController : UIMainPanelController
{
	private Transform m_trans;

	private List<Transform> m_misnsTrans;

	private List<Transform> m_misnsTransBack;

	public GameObject m_misn;

	public LevelIconController m_iconContrl;

	public UIPrimMisnDetlPanlContrl m_primMisnDetlPanlContrl;

	public UISecdMisnDetlPanlContrl m_secdMisnDetPanlContrl;

	public UIDailyMisinDetPanlContrl m_dailyMisinDetPanlContrl;

	private UIMisnData m_dailyMisinData;

	public Transform m_pot;

	public GameObject m_mesh;

	public TUIFade m_fade_out;

	private float m_fade_out_time_should;

	private float m_fade_out_time;

	private bool m_fade_out_flag;

	// 0x1571f8
	private void Awake()
	{
		GameConfig.CheckGameConfig();
		GameData.CheckGameData();
		MenuAudioController.CheckGameMenuAudio();
	}

	// 0x157230
	private void Start()
	{
		m_trans = base.gameObject.transform;
		m_iconContrl = m_misn.GetComponent<LevelIconController>();
		m_misn.SetActive(false);
		GameObject[] array = GameObject.FindGameObjectsWithTag("Map_Mission_Tag");
		m_misnsTrans = new List<Transform>(12);
		m_misnsTransBack = new List<Transform>(12);
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = array[i];
			m_misnsTrans.Add(gameObject.transform);
			m_misnsTransBack.Add(gameObject.transform);
		}
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ExpresData);
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventmission", "mapcontrl"));
		GameData.Instance.reset_nist_time_finish = OnResetNistTimeFinish;
		GameData.Instance.reset_nist_time_error = OnResetNistTimeError;
	}

	// 0x157570
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(ExpresData);
		GameData.Instance.reset_nist_time_finish = null;
		GameData.Instance.reset_nist_time_error = null;
	}

	// 0x157644
	private void Update()
	{
		if (m_fade_out_flag)
		{
			m_fade_out_time += Time.deltaTime;
			if (m_fade_out_time > m_fade_out_time_should)
			{
				m_fade_out_flag = false;
				SceneManager.LoadScene("UIMain");
			}
		}
	}

	// 0x1576e0
	private void ExpresData(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (pEvent.GetUISenderName() != "mapcontrl")
		{
			return;
		}
		UIGameData gameData = pEvent.GetGameData();
		if (!(pEvent.GetEventName() == "eventmission"))
		{
			return;
		}
		List<UIMisnData> misnData = gameData.MisnData;
		for (int i = 0; i < misnData.Count; i++)
		{
			int index = Random.Range(0, m_misnsTrans.Count - 1);
			Transform transform = m_misnsTrans[index];
			m_misnsTrans.Remove(transform);
			if (i == misnData.Count - 1)
			{
				m_misnsTrans = m_misnsTransBack;
			}
			UIMisnData uIMisnData = misnData[i];
			GameObject gameObject = Object.Instantiate(m_misn) as GameObject;
			gameObject.SetActive(true);
			gameObject.transform.parent = m_trans;
			gameObject.transform.localPosition = transform.localPosition;
			GameObject gameObject2 = Object.Instantiate(m_mesh) as GameObject;
			m_iconContrl.meshFilter = gameObject2.GetComponent<MeshFilter>();
			m_iconContrl.meshRenderer = gameObject2.GetComponent<MeshRenderer>();
			gameObject.GetComponent<LevelIconController>().MisnData = uIMisnData;
			Debug.Log("Change Mission button frame here.");
			if (uIMisnData.m_type == MisnType.DAIL)
			{
				gameObject.GetComponent<TUIMeshSprite>().color = Color.green;
			}
			else if (uIMisnData.m_type == MisnType.PRIM)
			{
				gameObject.GetComponent<TUIMeshSprite>().color = Color.red;
			}
			else if (uIMisnData.m_type == MisnType.SECD)
			{
			}
		}
	}

	// 0x157aac
	private void OnButtonClickBackEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickBackEvent");
			m_fade_out_flag = true;
			m_fade_out_time_should = m_fade_out.fadeOutTime;
			m_fade_out.FadeOut();
		}
	}

	// 0x157b40
	private void OnButtonClickMisnEvent(TUIControl control, int eventType, float lparam, float wparam, object data)
	{
		if (eventType == 3)
		{
			Debug.Log("OnButtonClickMisnEvent");
			UIMisnData misnData = control.GetComponent<LevelIconController>().MisnData;
			if (misnData.m_type == MisnType.PRIM)
			{
				m_primMisnDetlPanlContrl.MisnData = misnData;
				m_primMisnDetlPanlContrl.ExprsData();
				UIMapContrl.Inst.ShowPanel(0);
			}
			else if (misnData.m_type == MisnType.SECD)
			{
				m_secdMisnDetPanlContrl.MisnData = misnData;
				m_secdMisnDetPanlContrl.ExprsData();
				UIMapContrl.Inst.ShowPanel(1);
			}
			else if (misnData.m_type == MisnType.DAIL)
			{
				m_dailyMisinData = misnData;
				Connect();
			}
		}
	}

	// 0x157cac
	public void Connect()
	{
		UIMapContrl.Inst.ShowPanel(3);
		UIDailMisinConnPanlContrl.Instance.ChangeConntStat(0);
		ResetCurNistTime();
	}

	// 0x157d28
	private void ResetCurNistTime()
	{
		Debug.Log("ResetCurNistTime...");
		StartCoroutine(GameData.Instance.ResetCurServerTime());
	}

	// 0x157dac
	private void OnResetNistTimeFinish()
	{
		Debug.Log("OnResetNistTimeFinish");
		UIDailMisinConnPanlContrl.Instance.Hide();
		UIMapContrl.Inst.ShowMask(false);
		m_dailyMisinDetPanlContrl.MisnData = m_dailyMisinData;
		m_dailyMisinDetPanlContrl.ExprsData();
		m_dailyMisinDetPanlContrl.OnConnectFinish();
		UIMapContrl.Inst.ShowPanel(2);
	}

	// 0x157e8c
	private void OnResetNistTimeError()
	{
		Debug.Log("OnResetNistTimeError");
		UIDailMisinConnPanlContrl.Instance.ChangeConntStat(2);
	}
}
