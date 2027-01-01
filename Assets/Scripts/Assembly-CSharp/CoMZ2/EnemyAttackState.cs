namespace CoMZ2
{
	public class EnemyAttackState : EnemyState
	{
		// 0xc8230
		public override void DoStateLogic(float deltaTime)
		{
			m_enemy.FireUpdate(deltaTime);
		}

		// 0xc828c
		public override void OnEnterState()
		{
			m_enemy.SetPathCatchState(false);
			m_enemy.EnterAttack();
		}

		// 0xc82ec
		public override void OnExitState()
		{
		}
	}
}
