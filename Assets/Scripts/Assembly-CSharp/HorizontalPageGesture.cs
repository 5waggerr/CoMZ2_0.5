using UnityEngine;

public class HorizontalPageGesture : TUIPageGestureEx
{
	// 0x16a9e4
	public float xDistance = 1f;

	public float forwardDistance = 120f;

	public float backwardDistance = 120f;

	public Vector2 size;

	[SerializeField]
	private int fingerId = -1;

	private Vector3 beganPos;

	private float x_dist;

	// 0x16ac2c
	public override float CurrentProgress
	{
		get
		{
			return -x_dist / xDistance;
		}
	}

	// 0x16ac7c
	public override bool IsGesturing
	{
		get
		{
			return fingerId != -1;
		}
	}

	// 0x16accc
	public override float ForwardProgress
	{
		get
		{
			return forwardDistance / xDistance;
		}
	}

	// 0x16ad18
	public override float BackwardProgress
	{
		get
		{
			return backwardDistance / xDistance;
		}
	}

	// 0x16aa68
	public override bool HandleInput(TUIInput input)
	{
		switch (input.inputType)
		{
		case TUIInputType.Began:
			if (fingerId == -1 && PointtIn(input.position))
			{
				beganPos = input.position;
				fingerId = input.fingerId;
				x_dist = 0f;
			}
			return false;
		case TUIInputType.Moved:
			if (fingerId == input.fingerId)
			{
				x_dist = input.position.x - beganPos.x;
				return true;
			}
			return false;
		case TUIInputType.Ended:
			if (fingerId == input.fingerId)
			{
				x_dist = input.position.x - beganPos.x;
				fingerId = -1;
				return false;
			}
			return false;
		default:
			return false;
		}
	}

	// 0x16ad64
	public void OnDrawGizmos()
	{
		float num = size.x / 2f;
		float num2 = size.y / 2f;
		Vector3[] array = new Vector3[4];
		array[0] = transform.TransformPoint(-num, num2, 0f);
		array[1] = transform.TransformPoint(num, num2, 0f);
		array[2] = transform.TransformPoint(num, -num2, 0f);
		array[3] = transform.TransformPoint(-num, -num2, 0f);
		Gizmos.color = Color.red;
		Gizmos.DrawLine(array[0], array[1]);
		Gizmos.DrawLine(array[1], array[2]);
		Gizmos.DrawLine(array[2], array[3]);
		Gizmos.DrawLine(array[3], array[0]);
		Gizmos.DrawLine(array[0], array[2]);
	}

	// 0x16b3d8
	public void OnDrawGizmosSelected()
	{
		float num = size.x / 2f;
		float num2 = size.y / 2f;
		Vector3[] array = new Vector3[4];
		array[0] = transform.TransformPoint(-num, num2, 0f);
		array[1] = transform.TransformPoint(num, num2, 0f);
		array[2] = transform.TransformPoint(num, -num2, 0f);
		array[3] = transform.TransformPoint(-num, -num2, 0f);
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(array[0], array[1]);
		Gizmos.DrawLine(array[1], array[2]);
		Gizmos.DrawLine(array[2], array[3]);
		Gizmos.DrawLine(array[3], array[0]);
		Gizmos.DrawLine(array[0], array[2]);
	}

	// 0x16ba4c
	public virtual bool PointtIn(Vector2 point)
	{
		Rect rect = default(Rect);
		float num = size.x / 2f;
		float num2 = size.y / 2f;
		Vector3[] array = new Vector3[4];
		rect.xMin = -num;
		rect.xMax = num;
		rect.yMin = -num2;
		rect.yMax = num2;
		array[0] = transform.TransformPoint(rect.xMin, rect.yMax, 0f);
		array[1] = transform.TransformPoint(rect.xMax, rect.yMax, 0f);
		array[2] = transform.TransformPoint(rect.xMax, rect.yMin, 0f);
		array[3] = transform.TransformPoint(rect.xMin, rect.yMin, 0f);
		return PointInPolygon(array, point);
	}

	// 0x16bf38
	protected bool PointInPolygon(Vector3[] v, Vector2 point)
	{
		bool flag = false;
		int num = v.Length;
		for (int i = 0; i < num; i++)
		{
			if (v[i].y <= point.y || v[(i + 1) % num].y <= point.y)
			{
				if (v[i].x <= point.x && v[(i + 1) % num].x <= point.x)
				{
					continue;
				}
				float num2 = v[(i + 1) % num].x - v[i].x;
				float num3 = v[(i + 1) % num].y - v[i].y;
				float num4 = (point.x - v[i].x) / num2;
				float num5 = num4 * num3 + v[i].y;
				if (num5 <= point.y && num4 >= 0f && num4 <= 1f)
				{
					flag = !flag;
				}
			}
		}
		return flag;
	}
}
