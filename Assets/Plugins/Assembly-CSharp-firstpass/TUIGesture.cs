using UnityEngine;

public abstract class TUIGesture : MonoBehaviour
{
	protected Bounds area;

	protected float progress;

	// 0x18dcc
	protected bool ended = true;

	protected bool penetrate = true;

	public float Progress
	{
		// 0x18e10
		get
		{
			return progress;
		}
	}

	public bool Ended
	{
		// 0x18e50
		get
		{
			return ended;
		}
	}

	public bool Penetrate
	{
		// 0x18e84
		get
		{
			return penetrate;
		}
	}

	// 0x18eb8
	public virtual void Reset()
	{
		progress = 0f;
	}

	public abstract void HandleInput(TUIInput input);
}
