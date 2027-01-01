using UnityEngine;

namespace CoMZ2
{
	public class EnemyCatchingState : EnemyState
	{
		// 0xc8344
		public override void DoStateLogic(float deltaTime)
		{
			if (!AnimationUtil.IsPlayingAnimation(m_enemy.gameObject, m_enemy.ANI_RUN))
			{
				AnimationUtil.CrossAnimate(m_enemy.gameObject, m_enemy.ANI_RUN, WrapMode.Loop);
			}
			m_enemy.DoSpecialCatching(deltaTime);
		}

		// 0xc83e0
		public override void OnEnterState()
		{
			m_enemy.SetPathCatchState(true);
		}

		// 0xc8428
		public override void OnExitState()
		{
		}
	}
}
