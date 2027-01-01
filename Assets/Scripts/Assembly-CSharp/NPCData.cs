public class NPCData
{
	// 0x101ff4
	public string npc_name = string.Empty;

	public NpcType npc_type = NpcType.N_NONE;

	public float move_speed;

	public float hp_capacity;

	public float cur_hp;

	public NpcConfig config;

	// 0x102044
	public void InitData(NpcConfig nconfig)
	{
		config = nconfig;
		npc_type = nconfig.npc_type;
		move_speed = config.speed_val;
		hp_capacity = GameSceneController.Instance.player_controller.avatar_data.hp_capacity * config.hp_ratio;
		cur_hp = hp_capacity;
	}

	// 0x102100
	public static NPCData CreateData(NpcConfig config)
	{
		NPCData nPCData = new NPCData();
		nPCData.InitData(config);
		return nPCData;
	}

	// 0x102164
	public bool OnInjured(float damage)
	{
		cur_hp -= damage;
		return cur_hp <= 0f;
	}
}
