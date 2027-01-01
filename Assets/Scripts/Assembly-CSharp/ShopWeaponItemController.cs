using UnityEngine;

public class ShopWeaponItemController : MonoBehaviour
{
	public WeaponData weapon;

	// 0x11305c
	public int page_index = -1;

	// 0x113098
	private void Start()
	{
	}

	// 0x1130c4
	private void Update()
	{
	}

	// 0x1130f0
	public void ResetWeaponData(WeaponData weapon_data)
	{
		weapon = weapon_data;
		GetComponent<TUIMeshSprite>().texture = weapon.weapon_name;
		base.gameObject.name = "Weapon_Item_" + weapon.weapon_name;
	}
}
