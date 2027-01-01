namespace CoMZ2
{
	public class HaokeSummonState : EnemyState
	{
		protected HaokeController haoke;

		// 0xc9fc0
		public override void DoStateLogic(float deltaTime)
		{
			haoke.FireUpdate(deltaTime);
		}

		// 0xca01c
		public override void OnEnterState()
		{
			if (haoke == null)
			{
				haoke = m_enemy as HaokeController;
			}
			haoke.SetPathCatchState(false);
			haoke.EnterSummonAttack();
		}

		// 0xca0d8
		public override void OnExitState()
		{
			haoke.StopEffSummon();
		}
	}
}
