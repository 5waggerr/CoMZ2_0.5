using UnityEngine;

public class UIMainCamera : MonoBehaviour
{
	// 0x1526b0
	public Transform m_transform;

	public float m_pos_speed = 10f;

	public float m_rot_speed = 10f;

	public float m_smooth_speed = 2f;

	private bool m_is_smooth;

	private float m_start_smooth_time;

	private Vector3 m_last_pos = Vector3.zero;

	private Quaternion m_last_rot = Quaternion.identity;

	private float m_lerp_time;

	// 0x15277c
	private void Start()
	{
		MainViewController.Instance.m_main_camera = this;
	}

	// 0x1527c4
	private void Update()
	{
		if (m_is_smooth && m_transform != null)
		{
			m_lerp_time = (Time.time - m_start_smooth_time) * m_smooth_speed;
			GetComponent<Camera>().transform.position = Vector3.Lerp(m_last_pos, m_transform.position, m_lerp_time);
			GetComponent<Camera>().transform.rotation = Quaternion.Lerp(m_last_rot, m_transform.rotation, m_lerp_time);
			if (m_lerp_time >= 1f)
			{
				m_is_smooth = false;
			}
		}
	}

	// 0x1529d4
	public void MoveCamera(Transform target)
	{
		m_transform = target;
		m_is_smooth = true;
		m_start_smooth_time = Time.time;
		m_last_pos = transform.position;
		m_last_rot = transform.rotation;
	}
}
