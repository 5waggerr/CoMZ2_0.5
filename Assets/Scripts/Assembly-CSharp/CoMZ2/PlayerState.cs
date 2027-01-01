using UnityEngine;

namespace CoMZ2
{
	public class PlayerState : ObjectState
	{
		protected PlayerStateType state_type;

		protected PlayerController m_player;

		// 0x10b1cc
		public PlayerStateType GetStateType()
		{
			return state_type;
		}

		// 0x10b200
		public static PlayerState Create(PlayerStateType type, PlayerController player)
		{
			PlayerState playerState;
			switch (type)
			{
			case PlayerStateType.Idle:
				playerState = new PlayerIdleState();
				break;
			case PlayerStateType.Run:
				playerState = new PlayerRunState();
				break;
			case PlayerStateType.IdleShoot:
				playerState = new PlayerIdleShootState();
				break;
			case PlayerStateType.Shoot:
				playerState = new PlayerShootState();
				break;
			case PlayerStateType.AfterShoot:
				playerState = new PlayerAfterShootState();
				break;
			case PlayerStateType.Reload:
				playerState = new PlayerReloadState();
				break;
			case PlayerStateType.SwitchWeapon:
				playerState = new PlayerSwitchWeaponState();
				break;
			case PlayerStateType.GotHit:
				playerState = new PlayerGotHitState();
				break;
			case PlayerStateType.ShieldBreak:
				playerState = new PlayerShieldBreakState();
				break;
			case PlayerStateType.ChaisawSkill:
				playerState = new PlayerChaisawSkillState();
				break;
			case PlayerStateType.Dead:
				playerState = new PlayerDeadState();
				break;
			default:
				playerState = new PlayerIdleState();
				Debug.LogError("PlayerState Create Error! Type:" + type);
				break;
			}
			playerState.state_type = type;
			playerState.m_player = player;
			return playerState;
		}

		// 0x10b40c
		public override void DoStateLogic(float deltaTime)
		{
		}
	}
}
