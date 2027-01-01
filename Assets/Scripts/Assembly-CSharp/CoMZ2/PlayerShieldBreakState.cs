using UnityEngine;

namespace CoMZ2
{
	public class PlayerShieldBreakState : PlayerState
	{
		// 0x10ae14
		public override void DoStateLogic(float deltaTime)
		{
			if (AnimationUtil.IsAnimationPlayedPercentage(m_player.gameObject, m_player.ANI_SHIELD_BREAK, 1f))
			{
				m_player.SetFireState(m_player.IDLE_SHOOT_STATE);
			}
		}

		// 0x10aea0
		public override void OnEnterState()
		{
			AnimationUtil.PlayAnimate(m_player.gameObject, m_player.ANI_SHIELD_BREAK, WrapMode.ClampForever);
		}

		// 0x10aef4
		public override void OnExitState()
		{
		}
	}
}
