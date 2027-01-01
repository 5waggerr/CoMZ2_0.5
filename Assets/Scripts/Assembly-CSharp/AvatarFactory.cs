using UnityEngine;

public class AvatarFactory
{
	// 0xae9fc
	public static void CreateAvatar(AvatarType type)
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Player_Spawn");
		GameObject gameObject = array[0];
		GameObject gameObject2 = Object.Instantiate(Resources.Load("Prefabs/Avatar/" + GameData.Instance.AvatarData_Set[type].avatar_name)) as GameObject;
		GameObject instance = gameObject2.GetComponent<SinglePrefabReference>().Instance;
		GameObject gameObject3 = Object.Instantiate(instance, gameObject.transform.position, gameObject.transform.rotation) as GameObject;
		Object.Destroy(gameObject2);
		PlayerController component = gameObject3.GetComponent<PlayerController>();
		component.SetAvatarData(GameData.Instance.AvatarData_Set[type]);
		GameSceneController.Instance.main_camera.SetAngleH(gameObject.transform.rotation.eulerAngles.y);
	}
}
