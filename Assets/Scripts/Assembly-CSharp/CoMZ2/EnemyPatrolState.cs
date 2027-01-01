using UnityEngine;

namespace CoMZ2
{
	public class EnemyPatrolState : EnemyState
	{
		// 0xc8a20
		public override void DoStateLogic(float deltaTime)
		{
			if (!AnimationUtil.IsPlayingAnimation(m_enemy.gameObject, m_enemy.ANI_RUN))
			{
				AnimationUtil.CrossAnimate(m_enemy.gameObject, m_enemy.ANI_RUN, WrapMode.Loop);
			}
			m_enemy.DoPatrol(deltaTime);
		}

		// 0xc8abc
		public override void OnEnterState()
		{
			m_enemy.EnterPatrol();
			m_enemy.SetPathCatchState(true);
		}

		// 0xc8b1c
		public override void OnExitState()
		{
			m_enemy.IsPartol = false;
			m_enemy.SetTargetPlayer();
		}
	}
}
