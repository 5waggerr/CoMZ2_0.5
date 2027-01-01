using UnityEngine;

namespace CoMZ2
{
	public class EnemyIdleState : EnemyState
	{
		// 0xc87d4
		public override void DoStateLogic(float deltaTime)
		{
			if (!AnimationUtil.IsPlayingAnimation(m_enemy.gameObject, m_enemy.ANI_IDLE))
			{
				AnimationUtil.CrossAnimate(m_enemy.gameObject, m_enemy.ANI_IDLE, WrapMode.Loop);
			}
		}

		// 0xc8848
		public override void OnEnterState()
		{
			AnimationUtil.CrossAnimate(m_enemy.gameObject, m_enemy.ANI_IDLE, WrapMode.Loop);
		}

		// 0xc889c
		public override void OnExitState()
		{
		}
	}
}
