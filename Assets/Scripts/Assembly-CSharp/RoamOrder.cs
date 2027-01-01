using System;
using System.Collections.Generic;
using UnityEngine;

public class RoamOrder : MonoBehaviour
{
	[Serializable]
	public class RoamInfo
	{
		public CameraRoam cameraRoam;

		public float delaytime;

		public float lasttime;
	}

	public bool isAutoStart;

	public List<RoamInfo> roamlist;

	protected int count;

	protected bool isShow;

	protected CameraRoam curRoam;

	// 0xa4ae4
	public void OnShow()
	{
		if (isShow)
		{
			OnEnd();
		}
		isShow = true;
		count = 0;
		Trigger();
		Next();
	}

	// 0xa4b44
	public void OnShow(Camera camera, bool isstart = false)
	{
		SetCamera(camera);
		if (isstart)
		{
			SetCameraStart(camera);
		}
		OnShow();
	}

	// 0xa4ba4
	public void OnEnd()
	{
		if (curRoam != null)
		{
			curRoam.OnStop();
			curRoam = null;
		}
		CancelInvoke("Show");
		End();
	}

	// 0xa4c1c
	private void Show()
	{
		RoamOrderEvent roamOrderEvent = roamlist[count].cameraRoam.gameObject.AddComponent<RoamOrderEvent>();
		roamOrderEvent.m_order = this;
		curRoam = roamlist[count].cameraRoam;
		roamlist[count].cameraRoam.OnRoam(roamlist[count].lasttime);
		count++;
	}

	// 0xa4d08
	public void Next()
	{
		curRoam = null;
		if (count < roamlist.Count)
		{
			Invoke("Show", roamlist[count].delaytime);
		}
		else
		{
			End();
		}
	}

	// 0xa4dac
	private void End()
	{
		isShow = false;
		count = 0;
		Stop();
	}

	// 0xa4df0
	private void Start()
	{
		if (isAutoStart)
		{
			OnShow();
		}
	}

	// 0xa4e34
	private void SetCamera(Camera camera)
	{
		foreach (RoamInfo item in roamlist)
		{
			item.cameraRoam.m_camera = camera;
		}
	}

	// 0xa4f74
	private void SetCameraStart(Camera camera)
	{
		CameraRoam cameraRoam = roamlist[0].cameraRoam;
		camera.transform.position = ((cameraRoam.cameraTrackPathType != Track.TrackPathType.Normal) ? cameraRoam.cameraPath.GetEnd() : cameraRoam.cameraPath.GetStart());
	}

	// 0xa5020
	protected void Trigger()
	{
		Component[] components = base.gameObject.GetComponents(typeof(IRoamEvent));
		for (int i = 0; i < components.Length; i++)
		{
			((IRoamEvent)components[i]).OnRoamTrigger();
		}
	}

	// 0xa51d0
	protected void Stop()
	{
		Component[] components = base.gameObject.GetComponents(typeof(IRoamEvent));
		for (int i = 0; i < components.Length; i++)
		{
			((IRoamEvent)components[i]).OnRoamStop();
		}
	}
}
