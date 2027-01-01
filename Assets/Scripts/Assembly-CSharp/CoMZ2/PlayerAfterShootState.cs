namespace CoMZ2
{
	public class PlayerAfterShootState : PlayerState
	{
		private float cur_time;

		// 0x109fbc
		public float interval_time = 0.8f;

		// 0x10a004
		public override void DoStateLogic(float deltaTime)
		{
			m_player.ResetSpineRotFire();
			cur_time += deltaTime;
			if (cur_time >= interval_time)
			{
				m_player.SetFireState(m_player.IDLE_SHOOT_STATE);
			}
		}

		// 0x10a09c
		public override void OnEnterState()
		{
			cur_time = 0f;
			m_player.GetMoveIdleAnimation(this);
			m_player.OnEnterAfterFire();
		}

		// 0x10a104
		public override void OnExitState()
		{
		}
	}
}
