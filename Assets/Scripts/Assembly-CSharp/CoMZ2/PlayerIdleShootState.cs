using UnityEngine;

namespace CoMZ2
{
	public class PlayerIdleShootState : PlayerState
	{
		// 0x10a70c
		public override void DoStateLogic(float deltaTime)
		{
			if (GameSceneController.Instance.main_camera != null)
			{
				GameSceneController.Instance.main_camera.ZoomOut(deltaTime);
			}
			if (!AnimationUtil.IsPlayingAnimation(m_player.gameObject, m_player.GetFireStateAnimation(m_player.MoveState, this)))
			{
				AnimationUtil.CrossAnimate(m_player.gameObject, m_player.GetFireStateAnimation(m_player.MoveState, this), WrapMode.Loop);
				if (m_player.MoveState.GetStateType() == PlayerStateType.Run && m_player.avatar_data.avatar_type == AvatarType.Cowboy && (m_player.CurWeapon.weapon_type == WeaponType.PGM || m_player.CurWeapon.weapon_type == WeaponType.RocketLauncher))
				{
					AnimationUtil.CrossAnimate(m_player.CowboyCap, "Run01", WrapMode.Loop);
				}
				else if (m_player.avatar_data.avatar_type == AvatarType.Cowboy)
				{
					AnimationUtil.Stop(m_player.CowboyCap);
				}
			}
		}

		// 0x10a8f8
		public override void OnEnterState()
		{
			m_player.StopFire();
			m_player.ResetFireWeapon();
			m_player.GetMoveIdleAnimation(this);
			m_player.ResetWeaponFireReadyState();
		}

		// 0x10a968
		public override void OnExitState()
		{
			if (m_player.avatar_data.avatar_type == AvatarType.Cowboy)
			{
				AnimationUtil.Stop(m_player.CowboyCap);
			}
		}
	}
}
