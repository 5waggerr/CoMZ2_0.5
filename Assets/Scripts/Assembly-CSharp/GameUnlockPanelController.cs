using UnityEngine;

public class GameUnlockPanelController : UIPanelController
{
	public Transform render_obj_pos;

	public RenderToTextureSetting render_camera;

	public TUICameraTexture camera_texture;

	// 0x110434
	private void Start()
	{
	}

	// 0x110460
	private void Update()
	{
	}

	// 0x11048c
	public void EnableCameraTexture(GameObject render_obj)
	{
		render_camera.gameObject.SetActive(true);
		render_obj.transform.parent = render_obj_pos;
		render_obj.transform.localPosition = Vector3.zero;
		render_obj.transform.localRotation = Quaternion.identity;
		render_camera.StartRender();
		camera_texture.ResetCameraTexture();
	}
}
