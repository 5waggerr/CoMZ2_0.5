using UnityEngine;

public class ShopUICamera : MonoBehaviour
{
	public Transform tar_trans;

	// 0xb07a8
	public float pos_speed = 10f;

	public float rot_speed = 10f;

	public float smooth_speed = 1f;

	private bool is_smooth;

	private float start_smooth_time;

	private Vector3 last_pos = Vector3.zero;

	private Quaternion last_rot = Quaternion.identity;

	private float lerp_time;

	// 0xb0874
	private void Start()
	{
		ShopUISceneController.Instance.main_camera = this;
	}

	// 0xb08bc
	private void Update()
	{
		if (is_smooth && tar_trans != null)
		{
			lerp_time = (Time.time - start_smooth_time) * smooth_speed;
			GetComponent<Camera>().transform.position = Vector3.Lerp(last_pos, tar_trans.position, lerp_time);
			GetComponent<Camera>().transform.rotation = Quaternion.Lerp(last_rot, tar_trans.rotation, lerp_time);
			if (lerp_time >= 1f)
			{
				is_smooth = false;
			}
		}
	}

	// 0xb0acc
	public void SmoothCameraTo(Transform target)
	{
		tar_trans = target;
		is_smooth = true;
		start_smooth_time = Time.time;
		last_pos = base.transform.position;
		last_rot = base.transform.rotation;
	}
}
