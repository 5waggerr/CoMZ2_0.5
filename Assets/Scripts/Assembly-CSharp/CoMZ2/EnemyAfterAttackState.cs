using UnityEngine;

namespace CoMZ2
{
	public class EnemyAfterAttackState : EnemyState
	{
		// 0xc8128
		public override void DoStateLogic(float deltaTime)
		{
			m_enemy.AfterFireUpdate(deltaTime);
		}

		// 0xc8184
		public override void OnEnterState()
		{
			AnimationUtil.CrossAnimate(m_enemy.gameObject, m_enemy.ANI_IDLE, WrapMode.Loop);
		}

		// 0xc81d8
		public override void OnExitState()
		{
		}
	}
}
