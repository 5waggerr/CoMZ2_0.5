using UnityEngine;

namespace CoMZ2
{
	public class PlayerSwitchWeaponState : PlayerState
	{
		// 0x10b468
		public override void DoStateLogic(float deltaTime)
		{
			if (AnimationUtil.IsAnimationPlayedPercentage(m_player.gameObject, m_player.GetFireStateAnimation(m_player.MoveState, this), 1f))
			{
				m_player.FinishSwitchWeaponFire();
				m_player.SetFireState(m_player.SHOOT_STATE);
			}
		}

		// 0x10b52c
		public override void OnEnterState()
		{
			AnimationUtil.PlayAnimate(m_player.gameObject, m_player.GetFireStateAnimation(m_player.MoveState, this), WrapMode.ClampForever);
		}

		// 0x10b5a0
		public override void OnExitState()
		{
		}
	}
}
