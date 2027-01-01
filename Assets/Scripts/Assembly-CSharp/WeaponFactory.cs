using UnityEngine;

public class WeaponFactory : MonoBehaviour
{
	// 0x136a2c
	public static WeaponController CreateWeapon(string weapon_name)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("Prefabs/Weapon/" + weapon_name)) as GameObject;
		GameObject gameObject2 = Object.Instantiate(gameObject.GetComponent<SinglePrefabReference>().Instance) as GameObject;
		WeaponController weaponController = gameObject2.AddComponent(System.Type.GetType(GetWeaponTypeControllerName(GameData.Instance.WeaponData_Set[weapon_name].weapon_type))) as WeaponController;
		weaponController.ori_pos = gameObject2.transform.position;
		weaponController.SetWeaponData(GameData.Instance.WeaponData_Set[weapon_name]);
		weaponController.Accessory = gameObject.GetComponent<SinglePrefabReference>().Accessory;
		Object.Destroy(gameObject);
		return weaponController;
	}

	// 0x136c54
	public static string GetWeaponTypeControllerName(WeaponType type)
	{
		string result = "WeaponController";
		switch (type)
		{
		case WeaponType.AssaultRifle:
			result = "AssaultRifleController";
			break;
		case WeaponType.Saw:
			result = "ChaisawController";
			break;
		case WeaponType.Baseball:
			result = "BaseballController";
			break;
		case WeaponType.ShotGun:
			result = "ShotGunController";
			break;
		case WeaponType.RocketLauncher:
			result = "RPGController";
			break;
		case WeaponType.PGM:
			result = "PGMController";
			break;
		case WeaponType.Gatling:
			result = "GatlingController";
			break;
		case WeaponType.Pistol:
			result = "PistolController";
			break;
		case WeaponType.Flame:
			result = "FlameController";
			break;
		case WeaponType.Mines:
			result = "MinesController";
			break;
		case WeaponType.Medicine:
			result = "MedicineController";
			break;
		case WeaponType.Shield:
			result = "ShieldController";
			break;
		}
		return result;
	}
}
