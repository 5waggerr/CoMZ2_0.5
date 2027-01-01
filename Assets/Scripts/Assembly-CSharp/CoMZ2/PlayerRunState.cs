using UnityEngine;

namespace CoMZ2
{
	public class PlayerRunState : PlayerState
	{
		// 0x10ace4
		public override void DoStateLogic(float deltaTime)
		{
			m_player.UpdateRunAni(deltaTime);
			if (!AnimationUtil.IsPlayingAnimation(m_player.gameObject, m_player.ANI_MOVE_RUN))
			{
				AnimationUtil.CrossAnimate(m_player.gameObject, m_player.ANI_MOVE_RUN, WrapMode.Loop);
			}
		}

		// 0x10ad7c
		public override void OnEnterState()
		{
			m_player.ResetSightOriPosRun();
		}

		// 0x10adbc
		public override void OnExitState()
		{
		}
	}
}
