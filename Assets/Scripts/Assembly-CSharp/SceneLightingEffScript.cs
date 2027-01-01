using System.Collections.Generic;
using UnityEngine;

public class SceneLightingEffScript : MonoBehaviour
{
	public GameObject lighting_bar;

	// 0x10d390
	public float ani_rate = 0.1f;

	public List<SceneTUIMeshSprite> lighting_bar_list = new List<SceneTUIMeshSprite>();

	protected float unit_length;

	private float cur_ani_time;

	// 0x10d40c
	private void Start()
	{
		unit_length = 213f * base.transform.localScale.y;
	}

	// 0x10d49c
	private void Update()
	{
		cur_ani_time += Time.deltaTime;
		if (cur_ani_time >= ani_rate)
		{
			cur_ani_time = 0f;
			foreach (SceneTUIMeshSprite lighting_bar in lighting_bar_list)
			{
				int num = Random.Range(0, 100) % 4 + 1;
				lighting_bar.texture = "1000" + num;
			}
		}
	}
}
