using UnityEngine;

namespace CoMZ2
{
	public class ShopPlayerOnWaitState : ShopPlayerState
	{
		// 0x10b9d8
		public override void DoStateLogic(float deltaTime)
		{
			if (!AnimationUtil.IsPlayingAnimation(m_player.gameObject, m_player.ANI_ONWAIT))
			{
				AnimationUtil.CrossAnimate(m_player.gameObject, m_player.ANI_ONWAIT, WrapMode.Loop);
			}
		}

		// 0x10ba4c
		public override void OnEnterState()
		{
		}

		// 0x10ba78
		public override void OnExitState()
		{
		}
	}
}
