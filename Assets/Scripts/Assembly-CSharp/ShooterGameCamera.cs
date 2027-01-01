using System.Collections;
using System.Diagnostics;
using CoMZ2;
using UnityEngine;

public class ShooterGameCamera : MonoBehaviour
{
	public GameObject shake_obj;

	public Transform player;

	public Transform target;

	// 0xaee4c
	public float smooth_speed = 5f;

	public Vector3 pivotOffset = new Vector3(0f, 1f, 0f);

	public Vector3 camOffset = new Vector3(1f, 0.6f, -2.5f);

	public Vector3 closeOffset = new Vector3(0f, 1.8f, 0f);

	public float cameraSwingSpeed = 100f;

	public float maxVerticalAngle = 20f;

	public float minVerticalAngle = -20f;

	private float angleH;

	private float angleV;

	private Transform camera_trans;

	private float maxCamDist = 1f;

	private LayerMask mask;

	private Vector3 smoothPlayerPos;

	private bool inited;

	protected float rx;

	protected float ry;

	public float CAMERA_CHAISAW_FOV = 55f;

	public float CAMERA_AIM_FOV = 50f;

	public float CAMERA_NORMAL_FOV = 70f;

	public float padding = 0.3f;

	public Vector3 camOffset_In = new Vector3(0.4f, 0.8f, -1.2f);

	public Vector3 camOffset_Out = new Vector3(0.6f, 1.1f, -2f);

	protected float winTime = -1f;

	public bool camera_pause;

	protected bool camera_shake;

	private string shake_ani = "CameraShake";

	// 0xb0624
	public float AngleV
	{
		get
		{
			return angleV;
		}
	}

	// 0xaf2cc, 0x16e9a4
	[DebuggerHidden]
	private IEnumerator Start()
	{
		GameSceneController.Instance.main_camera = this;
		mask = (1 << PhysicsLayer.WALL) | (1 << PhysicsLayer.WALL_METAL) | (1 << PhysicsLayer.WALL_WOOD);
		camera_trans = base.transform;
		maxCamDist = 3f;
		while (player == null)
		{
			yield return 1;
		}
		smoothPlayerPos = player.position;
		while (target == null)
		{
			yield return 1;
		}
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			cameraSwingSpeed *= 0.4f;
		}
		else if (Application.platform == RuntimePlatform.Android)
		{
			cameraSwingSpeed *= 0.6f;
		}
		inited = true;
	}

	// 0xaf314
	private void LateUpdate()
	{
		if (Time.deltaTime == 0f || Time.timeScale == 0f || player == null || !inited || camera_pause || GameSceneController.Instance.GamePlayingState == PlayingState.CG)
		{
			return;
		}
		if (GameSceneController.Instance.GamePlayingState == PlayingState.Gaming)
		{
			if (GetComponent<Camera>().nearClipPlane != 0.1f)
			{
				GetComponent<Camera>().nearClipPlane = 0.1f;
			}
			rx = GameSceneController.Instance.input_controller.rotationX;
			ry = GameSceneController.Instance.input_controller.rotationY;
			angleH += rx * cameraSwingSpeed * 0.03f;
			angleV += ry * cameraSwingSpeed * 0.03f;
			angleV = Mathf.Clamp(angleV, minVerticalAngle, maxVerticalAngle);
			float magnitude = (target.position - camera_trans.position).magnitude;
			Quaternion quaternion = Quaternion.Euler(0f - angleV, angleH, 0f);
			Quaternion quaternion2 = Quaternion.Euler(0f, angleH, 0f);
			camera_trans.rotation = quaternion;
			if (player == null)
			{
				player = GameSceneController.Instance.player_controller.transform;
			}
			player.rotation = Quaternion.Euler(0f, angleH, 0f);
			smoothPlayerPos = Vector3.MoveTowards(smoothPlayerPos, player.position, smooth_speed * Time.deltaTime);
			smoothPlayerPos.x = player.position.x;
			smoothPlayerPos.z = player.position.z;
			Vector3 a = smoothPlayerPos + quaternion2 * pivotOffset + quaternion * camOffset;
			Vector3 vector = player.position + quaternion2 * closeOffset;
			float num = Vector3.Distance(a, vector);
			maxCamDist = Mathf.Lerp(maxCamDist, num, 5f * Time.deltaTime);
			Vector3 vector2 = (a - vector) / num;
			RaycastHit hitInfo = default(RaycastHit);
			if (Physics.Raycast(vector, vector2, out hitInfo, maxCamDist + padding, mask))
			{
				maxCamDist = hitInfo.distance - padding;
			}
			camera_trans.position = vector + vector2 * maxCamDist;
			float num2 = ((!Physics.Raycast(camera_trans.position, camera_trans.forward, out hitInfo, 100f, mask)) ? Mathf.Max(5f, magnitude) : (hitInfo.distance + 0.05f));
			target.position = camera_trans.position + camera_trans.forward * num2;
			if (camera_shake)
			{
				camera_trans.Translate(shake_obj.transform.localPosition);
				camera_trans.Rotate(shake_obj.transform.localRotation.eulerAngles);
			}
		}
		else if (GameSceneController.Instance.GamePlayingState == PlayingState.Lose)
		{
			if (GetComponent<Camera>().nearClipPlane != 0.3f)
			{
				GetComponent<Camera>().nearClipPlane = 0.3f;
			}
			camera_trans.position = player.TransformPoint(3f * Mathf.Sin(Time.time * 0.3f), 4f, 3f * Mathf.Cos(Time.time * 0.3f));
			camera_trans.LookAt(player);
		}
		else if (GameSceneController.Instance.GamePlayingState == PlayingState.Win)
		{
			if (winTime == -1f)
			{
				winTime = Time.time;
			}
			float num3 = Time.time - winTime;
			camera_trans.position = player.TransformPoint(3f * Mathf.Sin((num3 - 1.7f) * 0.3f), 2f, 3f * Mathf.Cos((num3 - 1.7f) * 0.3f));
			camera_trans.LookAt(player);
		}
		GameSceneController.Instance.input_controller.rotationX = 0f;
		GameSceneController.Instance.input_controller.rotationY = 0f;
	}

	// 0xb03cc
	public virtual void ZoomIn(float deltaTime)
	{
		GetComponent<Camera>().fieldOfView = Mathf.MoveTowards(GetComponent<Camera>().fieldOfView, CAMERA_AIM_FOV, deltaTime * 120f);
	}

	// 0xb0494
	public virtual void ZoomOut(float deltaTime)
	{
		GetComponent<Camera>().fieldOfView = Mathf.MoveTowards(GetComponent<Camera>().fieldOfView, CAMERA_NORMAL_FOV, deltaTime * 120f);
	}

	// 0xb055c
	public virtual void ZoomChaisawSpecial(float deltaTime)
	{
		GetComponent<Camera>().fieldOfView = Mathf.MoveTowards(GetComponent<Camera>().fieldOfView, CAMERA_CHAISAW_FOV, deltaTime * 120f);
	}

	// 0xb0664
	public void SetAngleH(float h)
	{
		angleH = h;
	}

	// 0xb06a8
	public void StartShake()
	{
		camera_shake = true;
		AnimationUtil.Stop(shake_obj);
		CancelInvoke("StopShake");
		AnimationUtil.PlayAnimate(shake_obj, shake_ani, WrapMode.Once);
		Invoke("StopShake", shake_obj.GetComponent<Animation>()[shake_ani].length);
	}

	// 0xb0770
	public void StopShake()
	{
		camera_shake = false;
	}
}
