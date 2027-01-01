using UnityEngine;

public class CameraRoam : MonoBehaviour, IRoamEvent
{
	public enum RoamType
	{
		FixedFocus = 0,
		DefinedFocus = 1,
		TargetFocus = 2,
		NoFocus = 3,
		FollowFocus = 4
	}

	public enum FocusType
	{
		LookAt = 0,
		SlerpTo = 1,
		LerpTo = 2
	}

	public RoamType type;

	public Camera m_camera;

	public Path cameraPath;

	public Track.TrackType cameraTrackType;

	public float cameraTime;

	public bool isCameraSmooth;

	public FocusType cameraFocusType;

	public Track.TrackPathType cameraTrackPathType;

	public GameObject m_focus;

	public Path focusPath;

	public Track.TrackType focusTrackType;

	public float focusTime;

	public bool isFocusSmooth;

	public Track.TrackPathType focusTrackPathType;

	public bool isEvent;

	protected bool isTempFocus;

	protected bool islookat;

	protected ICameraMove m_cameraMove;

	protected GameObject lookAtFocus;

	// 0xa3ac0
	public void SetCameraMove(ICameraMove cameraMove)
	{
		m_cameraMove = cameraMove;
	}

	// 0xa3afc
	public void OnRoamTrigger()
	{
		islookat = true;
		Roam();
	}

	// 0xa3b38
	public void OnRoamStop()
	{
		islookat = false;
		Clear();
	}

	// 0xa3b74
	protected void Trigger()
	{
		Component[] components = gameObject.GetComponents(typeof(IRoamEvent));
		for (int i = 0; i < components.Length; i++)
		{
			((IRoamEvent)components[i]).OnRoamTrigger();
		}
	}

	// 0xa3d24
	protected void Stop()
	{
		Component[] components = gameObject.GetComponents(typeof(IRoamEvent));
		for (int i = 0; i < components.Length; i++)
		{
			((IRoamEvent)components[i]).OnRoamStop();
		}
	}

	// 0xa3ed4
	public void OnRoam(float aliveTime)
	{
		Trigger();
		Invoke("OnStop", aliveTime);
	}

	// 0xa3f38
	public void OnStop()
	{
		CancelInvoke("OnStop");
		Stop();
	}

	// 0xa3f84
	private void Roam()
	{
		Track track = null;
		switch (type)
		{
		case RoamType.FixedFocus:
			track = Track.MoveTrack(m_camera.transform, cameraPath, cameraTrackType, cameraTime, 0f, isCameraSmooth, cameraTrackPathType);
			break;
		case RoamType.DefinedFocus:
			if (cameraPath != null)
			{
				track = Track.MoveTrack(m_camera.transform, cameraPath, cameraTrackType, cameraTime, 0f, isCameraSmooth, cameraTrackPathType);
			}
			m_focus = CreateDefinedFocus();
			Track.MoveTrack(m_focus.transform, focusPath, focusTrackType, focusTime, 0f, isFocusSmooth, focusTrackPathType);
			break;
		case RoamType.TargetFocus:
			if (cameraPath != null)
			{
				track = Track.MoveTrack(m_camera.transform, cameraPath, cameraTrackType, cameraTime, 0f, isCameraSmooth, cameraTrackPathType);
			}
			break;
		case RoamType.NoFocus:
			if (cameraPath != null)
			{
				track = Track.MoveTrack(m_camera.transform, cameraPath, cameraTrackType, cameraTime, 0f, isCameraSmooth, cameraTrackPathType);
			}
			m_focus = null;
			break;
		case RoamType.FollowFocus:
			m_focus = CreateFollowFocus();
			track = Track.MoveTrack(m_camera.transform, cameraPath, cameraTrackType, cameraTime, 0f, isCameraSmooth, cameraTrackPathType);
			Track.MoveTrack(m_focus.transform, cameraPath, cameraTrackType, cameraTime, -0.1f, isCameraSmooth, cameraTrackPathType);
			break;
		}
		if (isEvent)
		{
			TrackEvent.OnTrackEvent(gameObject, track);
		}
	}

	// 0xa4334
	private void Clear()
	{
		if (isTempFocus)
		{
			Object.Destroy(m_focus);
			isTempFocus = false;
		}
		Object.Destroy(lookAtFocus);
		lookAtFocus = null;
		Track.CancelTrack(m_camera.transform);
	}

	// 0xa43a0
	private GameObject CreateDefinedFocus()
	{
		isTempFocus = true;
		GameObject gameObject = new GameObject("CameraRoamTarget");
		if (focusTrackPathType == Track.TrackPathType.Normal)
		{
			gameObject.transform.position = focusPath.GetStart();
		}
		else
		{
			gameObject.transform.position = focusPath.GetEnd();
		}
		return gameObject;
	}

	// 0xa447c
	private GameObject CreateFollowFocus()
	{
		isTempFocus = true;
		GameObject gameObject = new GameObject("CameraRoamTarget");
		gameObject.transform.position = m_camera.transform.position;
		return gameObject;
	}

	// 0xa4548
	private void LateUpdate()
	{
		if (islookat && m_focus != null)
		{
			if (lookAtFocus == null)
			{
				lookAtFocus = new GameObject("LookAtFocus");
				lookAtFocus.transform.parent = m_camera.transform;
				lookAtFocus.transform.localPosition = Vector3.zero;
				lookAtFocus.transform.localRotation = Quaternion.identity;
			}
			lookAtFocus.transform.LookAt(m_focus.transform.position, Vector3.up);
			Quaternion rotation = Quaternion.identity;
			switch (cameraFocusType)
			{
			case FocusType.LookAt:
				rotation = lookAtFocus.transform.rotation;
				break;
			case FocusType.SlerpTo:
				rotation = Quaternion.Slerp(m_camera.transform.rotation, lookAtFocus.transform.rotation, 0.1f);
				break;
			case FocusType.LerpTo:
				rotation = Quaternion.Lerp(m_camera.transform.rotation, lookAtFocus.transform.rotation, 0.1f);
				break;
			}
			m_camera.transform.rotation = rotation;
		}
		if (m_cameraMove != null)
		{
			m_cameraMove.OnPoisitonMove(m_camera, m_camera.transform.position);
			m_cameraMove.OnRotationMove(m_camera, m_camera.transform.rotation);
		}
	}
}
