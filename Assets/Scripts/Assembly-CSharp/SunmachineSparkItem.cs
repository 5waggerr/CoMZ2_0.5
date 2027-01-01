using UnityEngine;

public class SunmachineSparkItem : PoolItem
{
	// 0xb5cac
	public override void OnItemCreate()
	{
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
	}
}
