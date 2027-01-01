using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class WoodBoxController : ObjectController
{
	// 0x10e6cc
	public float cur_hp = 10f;

	// 0x10e6cc
	public List<GameObject> Accessory = new List<GameObject>();

	public int[] RateTables;

	private bool is_broken;

	private Transform item_pos;

	public bool Broken
	{
		// 0x10e748
		get
		{
			return is_broken;
		}
	}

	// 0x10e77c
	protected override void Start()
	{
		item_pos = base.transform.Find("Item_pos");
		if (item_pos == null)
		{
			UnityEngine.Debug.LogError("woodbox item_pos can not find.");
		}
	}

	// 0x10e7f8
	protected override void Update()
	{
	}

	// 0x10e824
	public override void OnHit(float damage, WeaponController weapon, ObjectController controller, Vector3 hit_point, Vector3 hit_normal)
	{
		if (!is_broken)
		{
			cur_hp -= damage;
			if (cur_hp <= 0f)
			{
				is_broken = true;
				OnDead(damage, weapon, controller, hit_point, hit_normal);
			}
		}
	}

	// 0x10e940
	public override void OnDead(float damage, WeaponController weapon, ObjectController controller, Vector3 hit_point, Vector3 hit_normal)
	{
		StartCoroutine(OnSpawnItem());
	}

	// 0x10e9cc, 0x17b4ec
	[DebuggerHidden]
	private IEnumerator OnSpawnItem()
	{
		yield return 1;
		GameSceneController.Instance.wood_box_list.Remove(base.gameObject);
		int num = 0;
		int[] rateTables = RateTables;
		foreach (int num2 in rateTables)
		{
			num += num2;
		}
		int num3 = Random.Range(0, num);
		int num4 = 0;
		int num5 = 0;
		bool flag = false;
		int[] rateTables2 = RateTables;
		foreach (int num6 in rateTables2)
		{
			num4 += num6;
			if (num3 < num4)
			{
				flag = true;
				break;
			}
			num5++;
		}
		if (flag && num5 < Accessory.Count)
		{
			Vector3 vector = Vector3.up * 0.5f;
			Object.Instantiate(Accessory[num5], base.transform.position + vector, Quaternion.identity);
		}
		else
		{
			UnityEngine.Debug.Log("Spawn game item Error, index:" + num5);
		}
		Object.Destroy(base.gameObject);
	}
}
