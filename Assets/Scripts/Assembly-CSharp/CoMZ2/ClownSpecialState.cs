namespace CoMZ2
{
	public class ClownSpecialState : EnemyState
	{
		protected ClownController clown;

		// 0xc7e70
		public override void DoStateLogic(float deltaTime)
		{
		}

		// 0xc7ea0
		public override void OnEnterState()
		{
			if (clown == null)
			{
				clown = m_enemy as ClownController;
			}
			m_enemy.SetPathCatchState(false);
		}

		// 0xc7f4c
		public override void OnExitState()
		{
		}
	}
}
