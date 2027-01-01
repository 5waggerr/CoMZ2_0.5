public class WeaponFragmentProbsCfg : GameProbsCfg
{
	public string weapon_name = string.Empty;

	public int weight;

	public string image_name = string.Empty;

	// 0xde580
	public WeaponFragmentProbsCfg()
	{
		prob_type = ProbType.WeaponFragment;
	}
}
