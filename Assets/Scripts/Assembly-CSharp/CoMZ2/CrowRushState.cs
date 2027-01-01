using UnityEngine;

namespace CoMZ2
{
	public class CrowRushState : EnemyState
	{
		protected CrowController crow;

		// 0xc7fa4
		public override void DoStateLogic(float deltaTime)
		{
			if (!AnimationUtil.IsPlayingAnimation(crow.gameObject, crow.ANI_RUSH))
			{
				AnimationUtil.CrossAnimate(crow.gameObject, crow.ANI_RUSH, WrapMode.Loop);
			}
			crow.DoRush(deltaTime);
		}

		// 0xc803c
		public override void OnEnterState()
		{
			if (crow == null)
			{
				crow = m_enemy as CrowController;
			}
		}

		// 0xc80d0
		public override void OnExitState()
		{
		}
	}
}
