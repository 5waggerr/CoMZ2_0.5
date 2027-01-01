using UnityEngine;

public class TUIIgnoreTimeScale : MonoBehaviour
{
	private float mTime;

	private float mDelta;

	public float realTimeDelta
	{
		// 0x3ff08
		get
		{
			return mDelta;
		}
	}

	// 0x3ff48
	protected float UpdateRealTimeDelta()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		mDelta = Mathf.Max(0f, realtimeSinceStartup - mTime);
		mTime = realtimeSinceStartup;
		return mDelta;
	}

	// 0x3fff8
	private void OnEnable()
	{
		mTime = Time.realtimeSinceStartup;
	}

	// 0x4003c
	private void Start()
	{
		mTime = Time.realtimeSinceStartup;
	}
}
