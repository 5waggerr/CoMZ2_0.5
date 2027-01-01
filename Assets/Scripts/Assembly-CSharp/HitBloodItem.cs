using UnityEngine;

public class HitBloodItem : PoolItem
{
	private ParticleSystem blood;

	// 0xb4ea0
	protected override void Awake()
	{
		base.Awake();
		blood = transform.Find("blood").GetComponent<ParticleSystem>();
	}

	// 0xb4f0c
	public override void OnItemCreate()
	{
		blood.Clear();
		blood.Stop();
	}

	// 0xb4f60
	public override void OnItemActive()
	{
		base.OnItemActive();
		blood.Clear();
		blood.Play();
	}

	// 0xb4fb4
	public override void OnItemDeactive()
	{
		blood.Stop();
		blood.Clear();
	}
}
