using UnityEngine;

public class NPCFactory
{
	// 0x10227c
	public static NPCController CreateNPC(NpcType type, Vector3 pos, Quaternion rot, AvatarType avatar_type = AvatarType.None)
	{
		GameObject gameObject = ((avatar_type != AvatarType.None) ? (Object.Instantiate(Resources.Load("Prefabs/NPC/NPC" + GameConfig.Instance.AvatarConfig_Set[avatar_type].avatar_name)) as GameObject) : (Object.Instantiate(Resources.Load("Prefabs/NPC/NPC")) as GameObject));
		GameObject gameObject2 = Object.Instantiate(gameObject.GetComponent<SinglePrefabReference>().Instance, pos, rot) as GameObject;
		Object.Destroy(gameObject);
		NPCController nPCController = gameObject2.AddComponent(System.Type.GetType(GetNpcTypeControllerName(type))) as NPCController;
		nPCController.npc_data = NPCData.CreateData(GameConfig.Instance.NpcConfig_Set[type]);
		nPCController.npc_id = GameSceneController.Instance.NPCIndex;
		gameObject2.name = "NPC_" + nPCController.npc_id;
		GameSceneController.Instance.NPC_Set.Add(nPCController.npc_id, nPCController);
		return nPCController;
	}

	// 0x1025e4
	public static string GetNpcTypeControllerName(NpcType type)
	{
		if (type == NpcType.N_FOLLOWER)
		{
			return "FollowerController";
		}
		if (type == NpcType.N_WORKER)
		{
			return "WorkerController";
		}
		return "NPCController";
	}
}
