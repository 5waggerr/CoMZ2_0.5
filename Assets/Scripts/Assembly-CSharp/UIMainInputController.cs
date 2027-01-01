using UnityEngine;

public class UIMainInputController : MonoBehaviour
{
	public const int CommandBegin = 1;

	public const int CommandMove = 2;

	public const int CommandEnd = 3;

	public TUICamera m_camera;

	// 0x1535a8
	private Vector3 m_touch_pos = Vector3.zero;

	private Vector3 m_target_point = Vector3.zero;

	private Ray m_ray;

	public GameObject m_avatar_panel;

	public MainUIEvent m_mainUIEvent;

	// 0x153624
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
	}

	// 0x153660
	private void Start()
	{
	}

	// 0x15368c
	private void Update()
	{
	}

	// 0x1536b8
	private void OnTouchEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		RaycastHit hitInfo = default(RaycastHit);
		TUIInput tUIInput = (TUIInput)data;
		if (tUIInput.inputType == TUIInputType.Began)
		{
			Camera camera = m_camera.GetComponent<Camera>();
			m_touch_pos = camera.WorldToScreenPoint(new Vector3(tUIInput.position.x, tUIInput.position.y, 0.3f));
			m_target_point = Camera.main.ScreenToWorldPoint(new Vector3(m_touch_pos.x, m_touch_pos.y, m_touch_pos.z));
			m_ray = new Ray(Camera.main.transform.position, m_target_point - Camera.main.transform.position);
			Debug.DrawRay(m_ray.origin, m_ray.direction * 600f, Color.red);
			hitInfo = default(RaycastHit);
			if (Physics.Raycast(m_ray, out hitInfo))
			{
				if (hitInfo.collider.gameObject.GetComponent<MainAvatarController>() != null)
				{
					EventCenter.Instance.Publish(this, new UIDataEvent.EventStoreIndex("eventheroindex", (int)hitInfo.collider.gameObject.GetComponent<MainAvatarController>().m_avatar_type));
					MainViewController.Instance.ShowAvatarPanel(hitInfo.collider.gameObject.GetComponent<MainAvatarController>());
					if (hitInfo.collider.gameObject.GetComponent<MainAvatarController>().HeroData.m_ava_own_state == UI_AVA_OWN_STATE.STATE_OWN)
					{
						EventCenter.Instance.Publish(this, new UIDataEvent.EventSelectAva("eventselectavatar", hitInfo.collider.gameObject.GetComponent<MainAvatarController>().HeroData.m_avatar_type));
					}
				}
				else
				{
					m_mainUIEvent.GoToMapScene();
				}
			}
		}
	}
}
