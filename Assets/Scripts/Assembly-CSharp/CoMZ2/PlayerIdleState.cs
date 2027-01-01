using UnityEngine;

namespace CoMZ2
{
	public class PlayerIdleState : PlayerState
	{
		// 0x10a9f0
		public override void DoStateLogic(float deltaTime)
		{
			m_player.ResetSpineRot(deltaTime);
			if (!AnimationUtil.IsPlayingAnimation(m_player.gameObject, m_player.ANI_MOVE_IDLE))
			{
				AnimationUtil.CrossAnimate(m_player.gameObject, m_player.ANI_MOVE_IDLE, WrapMode.Loop);
			}
		}

		// 0x10aa88
		public override void OnEnterState()
		{
			m_player.ResetSightOriPos();
		}

		// 0x10aac8
		public override void OnExitState()
		{
		}
	}
}
