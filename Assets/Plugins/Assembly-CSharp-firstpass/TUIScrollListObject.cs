using UnityEngine;

public class TUIScrollListObject : MonoBehaviour
{
	private Bounds borader;

	// 0x20538, 0x20598
	public Bounds Borader
	{
		get
		{
			RecalculateBorader();
			return borader;
		}
		set
		{
			borader = value;
		}
	}

	// 0x205fc
	public virtual void RecalculateBorader()
	{
		borader = TUITool.CalculateRelativeControlBounds(base.transform, false);
	}

	// 0x20654
	private void Awake()
	{
		RecalculateBorader();
	}
}
