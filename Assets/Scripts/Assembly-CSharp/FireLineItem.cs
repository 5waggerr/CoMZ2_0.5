using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class FireLineItem : PoolItem
{
	private ParticleSystem fire_line;

	private GameObject trail_obj;

	// 0xb4a70
	protected override void Awake()
	{
		base.Awake();
		fire_line = GetComponent<ParticleSystem>();
		trail_obj = transform.Find("bullet_02").gameObject;
	}

	// 0xb4ae8
	public override void OnItemCreate()
	{
		fire_line.Stop();
		StartCoroutine(TrailRendererClean());
	}

	// 0xb4b48
	public override void OnItemActive()
	{
		base.OnItemActive();
		fire_line.Play();
		StartCoroutine(TrailRendererStart());
	}

	// 0xb4bb0
	public override void OnItemDeactive()
	{
		fire_line.Stop();
		StartCoroutine(TrailRendererClean());
	}

	// 0xb4c10, 0x16ef38
	[DebuggerHidden]
	private IEnumerator TrailRendererClean()
	{
		((TrailRenderer)trail_obj.GetComponent<Renderer>()).time = 0f;
		yield return 1;
		trail_obj.SetActive(false);
	}

	// 0xb4c58, 0x16f180
	[DebuggerHidden]
	private IEnumerator TrailRendererStart()
	{
		((TrailRenderer)trail_obj.GetComponent<Renderer>()).time = 0f;
		trail_obj.SetActive(true);
		yield return 1;
		((TrailRenderer)trail_obj.GetComponent<Renderer>()).time = 1.3f;
	}
}
