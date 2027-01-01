using UnityEngine;

namespace CoMZ2
{
	public class EnemyChaisawInjuredState : EnemyState
	{
		// 0xc8480
		public override void DoStateLogic(float deltaTime)
		{
		}

		// 0xc84b0
		public override void OnEnterState()
		{
			m_enemy.SetPathCatchState(false);
			AnimationUtil.PlayAnimate(m_enemy.gameObject, m_enemy.ANI_CHAISAW_INJURED, WrapMode.Loop);
		}

		// 0xc8514
		public override void OnExitState()
		{
		}
	}
}
