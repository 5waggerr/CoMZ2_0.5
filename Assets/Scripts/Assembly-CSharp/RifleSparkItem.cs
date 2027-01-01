using UnityEngine;

public class RifleSparkItem : PoolItem
{
	// 0xb5a24
	public override void OnItemCreate()
	{
		base.transform.localPosition = Vector3.zero;
		base.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
	}
}
