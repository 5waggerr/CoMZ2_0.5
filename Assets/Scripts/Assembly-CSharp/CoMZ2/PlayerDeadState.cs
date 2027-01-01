using UnityEngine;

namespace CoMZ2
{
	public class PlayerDeadState : PlayerState
	{
		// 0x10a430
		public override void DoStateLogic(float deltaTime)
		{
			if (GameSceneController.Instance.main_camera != null)
			{
				GameSceneController.Instance.main_camera.ZoomOut(deltaTime);
			}
			if (!AnimationUtil.IsPlayingAnimation(m_player.gameObject, m_player.GetFireStateAnimation(m_player.MoveState, this)))
			{
				AnimationUtil.Stop(m_player.gameObject);
				AnimationUtil.CrossAnimate(m_player.gameObject, m_player.GetFireStateAnimation(m_player.MoveState, this), WrapMode.ClampForever);
			}
		}

		// 0x10a56c
		public override void OnEnterState()
		{
		}

		// 0x10a598
		public override void OnExitState()
		{
		}
	}
}
