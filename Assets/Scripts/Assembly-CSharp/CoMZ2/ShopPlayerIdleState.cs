using UnityEngine;

namespace CoMZ2
{
	public class ShopPlayerIdleState : ShopPlayerState
	{
		private float cur_time;

		// 0x10b730
		public override void DoStateLogic(float deltaTime)
		{
			if (!AnimationUtil.IsPlayingAnimation(m_player.gameObject, m_player.ANI_IDLE))
			{
				AnimationUtil.CrossAnimate(m_player.gameObject, m_player.ANI_IDLE, WrapMode.Loop);
			}
			cur_time += deltaTime;
			if (cur_time >= m_player.idle_time)
			{
				m_player.SetPlayerState(m_player.IDLE_AFTER_STATE);
			}
		}

		// 0x10b800
		public override void OnEnterState()
		{
			cur_time = 0f;
		}

		// 0x10b848
		public override void OnExitState()
		{
		}
	}
}
