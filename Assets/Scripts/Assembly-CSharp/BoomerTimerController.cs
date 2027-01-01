public class BoomerTimerController : BoomerController
{
	private float cur_time;

	// 0xb6df0
	private float life_time = 5f;

	private bool is_bombed;

	// 0xb6e3c
	public override void Init()
	{
		life_time = (float)enemy_data.config.Ex_conf["LifeTime"];
		base.Init();
	}

	// 0xb6eec
	public override void Dologic(float deltaTime)
	{
		if (!is_bombed)
		{
			cur_time += deltaTime;
			if (cur_time >= life_time)
			{
				is_bombed = true;
				SetState(SHOOT_STATE);
			}
			else
			{
				base.Dologic(deltaTime);
			}
		}
		else
		{
			base.Dologic(deltaTime);
		}
	}
}
