using UnityEngine;

namespace CoMZ2
{
	public class NPCRunState : NPCState
	{
		// 0x102edc
		public override void DoStateLogic(float deltaTime)
		{
			if (!AnimationUtil.IsPlayingAnimation(m_npc.gameObject, m_npc.ANI_RUN))
			{
				AnimationUtil.CrossAnimate(m_npc.gameObject, m_npc.ANI_RUN, WrapMode.Loop);
			}
		}

		// 0x102f50
		public override void OnEnterState()
		{
			m_npc.SetPathCatchState(true);
		}

		// 0x102f98
		public override void OnExitState()
		{
		}
	}
}
