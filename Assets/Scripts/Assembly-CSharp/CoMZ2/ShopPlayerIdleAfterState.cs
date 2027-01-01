using UnityEngine;

namespace CoMZ2
{
	public class ShopPlayerIdleAfterState : ShopPlayerState
	{
		// 0x10b5f8
		public override void DoStateLogic(float deltaTime)
		{
			if (AnimationUtil.IsAnimationPlayedPercentage(m_player.gameObject, m_player.ANI_IDLE_AFTER, 0.85f))
			{
				m_player.SetPlayerState(m_player.IDLE_STATE);
			}
		}

		// 0x10b684
		public override void OnEnterState()
		{
			AnimationUtil.CrossAnimate(m_player.gameObject, m_player.ANI_IDLE_AFTER, WrapMode.Once);
		}

		// 0x10b6d8
		public override void OnExitState()
		{
		}
	}
}
