using UnityEngine;

namespace CoMZ2
{
	public class ShopPlayerOnClickState : ShopPlayerState
	{
		// 0x10b8a0
		public override void DoStateLogic(float deltaTime)
		{
			if (AnimationUtil.IsAnimationPlayedPercentage(m_player.gameObject, m_player.ANI_ONCLICK, 0.85f))
			{
				m_player.SetPlayerState(m_player.ONWAIT_STATE);
			}
		}

		// 0x10b92c
		public override void OnEnterState()
		{
			AnimationUtil.CrossAnimate(m_player.gameObject, m_player.ANI_ONCLICK, WrapMode.Once);
		}

		// 0x10b980
		public override void OnExitState()
		{
		}
	}
}
