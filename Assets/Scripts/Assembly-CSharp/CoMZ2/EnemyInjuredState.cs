namespace CoMZ2
{
	public class EnemyInjuredState : EnemyState
	{
		// 0xc88f4
		public override void DoStateLogic(float deltaTime)
		{
			if (AnimationUtil.IsAnimationPlayedPercentage(m_enemy.gameObject, m_enemy.ANI_INJURED, 0.9f))
			{
				m_enemy.SetState(m_enemy.IDLE_STATE);
			}
		}

		// 0xc8980
		public override void OnEnterState()
		{
			m_enemy.SetPathCatchState(false);
		}

		// 0xc89c8
		public override void OnExitState()
		{
		}
	}
}
