namespace CoMZ2
{
	public class PlayerGotHitState : PlayerState
	{
		// 0x10a5f0
		public override void DoStateLogic(float deltaTime)
		{
			if (!AnimationUtil.IsPlayingAnimation(m_player.gameObject, m_player.GetFireStateAnimation(m_player.MoveState, this)))
			{
				m_player.SetFireState(m_player.IDLE_SHOOT_STATE);
			}
		}

		// 0x10a688
		public override void OnEnterState()
		{
		}

		// 0x10a6b4
		public override void OnExitState()
		{
		}
	}
}
