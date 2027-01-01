using System.Collections;

public class EnemyConfig
{
	public string enemy_name;

	// 0xc6c50
	public EnemyType enemy_type = EnemyType.E_NONE;

	public float view_range;

	public float attack_range;

	public float speed_val;

	public float missionWeight;

	public float attack_frequency;

	public float hp_ratio;

	public float damage_ratio;

	public float reward_ratio;

	public EnemyAttackPriority attack_priority;

	public Hashtable Ex_conf;
}
