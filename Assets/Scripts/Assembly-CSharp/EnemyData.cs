public class EnemyData
{
	// 0xc6964
	public string enemy_name = string.Empty;

	public EnemyType enemy_type = EnemyType.E_NONE;

	public float move_speed;

	public float hp_capacity;

	public float cur_hp;

	public float damage_val;

	public float frequency_val;

	public float attack_range;

	public float view_range;

	public EnemyAttackPriority attack_priority;

	public int loot_cash;

	public int exp;

	public EnemyConfig config;

	// 0xc69b4
	public void InitData(EnemyConfig econfig)
	{
		config = econfig;
		enemy_type = econfig.enemy_type;
		move_speed = config.speed_val;
		attack_range = config.attack_range;
		view_range = config.view_range;
		frequency_val = config.attack_frequency;
		attack_priority = config.attack_priority;
		hp_capacity = GameSceneController.Instance.enemy_standard_hp * config.hp_ratio;
		cur_hp = hp_capacity;
		damage_val = GameSceneController.Instance.enemy_standard_dps * frequency_val * config.damage_ratio;
		exp = (int)(GameSceneController.Instance.enemy_standard_reward * config.reward_ratio);
		loot_cash = exp;
	}

	// 0xc6b30
	public static EnemyData CreateData(EnemyConfig config)
	{
		EnemyData enemyData = new EnemyData();
		enemyData.InitData(config);
		return enemyData;
	}

	// 0xc6b94
	public bool OnInjured(float damage)
	{
		cur_hp -= damage;
		return cur_hp <= 0f;
	}
}
