using UnityEngine;

namespace CoMZ2
{
	public class NPCPutDownResState : NPCState
	{
		// 0x102ce0
		public override void DoStateLogic(float deltaTime)
		{
			if (AnimationUtil.IsAnimationPlayedPercentage(m_npc.gameObject, m_npc.GetAnimationWithState(this), 0.95f))
			{
				(m_npc as WorkerController).FinishPutDown();
			}
		}

		// 0x102dc4
		public override void OnEnterState()
		{
			m_npc.SetPathCatchState(false);
			if (!AnimationUtil.IsPlayingAnimation(m_npc.gameObject, m_npc.GetAnimationWithState(this)))
			{
				AnimationUtil.CrossAnimate(m_npc.gameObject, m_npc.GetAnimationWithState(this), WrapMode.ClampForever);
			}
		}

		// 0x102e84
		public override void OnExitState()
		{
		}
	}
}
