using UnityEngine;

public class NearestTargetInfo
{
	public enum NearestTargetType
	{
		None = 0,
		Enemy = 1,
		Box = 2
	}

	public NearestTargetType type;

	public Transform transform;

	// 0x10C314
	public Vector2 screenPos = Vector2.zero;

	public ObjectController target_obj;

	public bool enabel;

	// 0x10C3C8
	public Vector3 LockPosition
	{
		get
		{
			if (type == NearestTargetType.Enemy || type == NearestTargetType.Box)
			{
				return target_obj.centroid;
			}
			return transform.position;
		}
	}
}
