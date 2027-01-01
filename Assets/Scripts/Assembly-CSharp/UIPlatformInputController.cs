using UnityEngine;

public class UIPlatformInputController : MonoBehaviour
{
	public TUICamera tuiCamera;

	private Vector3 screen_touch_pos;

	// 0xb341c
	private Vector3 tempTargetPoint = Vector3.zero;

	private Ray ray;

	public GameObject avatar_panel;

	// 0xb3474
	private void Start()
	{
	}

	// 0xb34a0
	private void Update()
	{
	}

	// 0xb34cc
	private void OnTouchEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		RaycastHit hitInfo = default(RaycastHit);
		TUIInput tUIInput = (TUIInput)data;
		if (tUIInput.inputType == TUIInputType.Began)
		{
			Camera camera = tuiCamera.GetComponent<Camera>();
			screen_touch_pos = camera.WorldToScreenPoint(new Vector3(tUIInput.position.x, tUIInput.position.y, 0.3f));
			tempTargetPoint = Camera.main.ScreenToWorldPoint(new Vector3(screen_touch_pos.x, screen_touch_pos.y, screen_touch_pos.z));
			ray = new Ray(Camera.main.transform.position, tempTargetPoint - Camera.main.transform.position);
			hitInfo = default(RaycastHit);
			if (Physics.Raycast(ray, out hitInfo, 1000f, 1 << PhysicsLayer.UI_OBJECT) && hitInfo.collider.gameObject.GetComponent<AvatarShopController>() != null)
			{
				ShopUISceneController.Instance.ShowAvatarPanel(hitInfo.collider.gameObject.GetComponent<AvatarShopController>());
			}
		}
	}
}
