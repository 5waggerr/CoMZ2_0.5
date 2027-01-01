using UnityEngine;

namespace CoMZ2
{
	public class NPCTakeResState : NPCState
	{
		// 0x10321c
		public override void DoStateLogic(float deltaTime)
		{
			if (AnimationUtil.IsAnimationPlayedPercentage(m_npc.gameObject, m_npc.GetAnimationWithState(this), 0.95f))
			{
				(m_npc as WorkerController).FinishTakeUp();
			}
		}

		// 0x103300
		public override void OnEnterState()
		{
			m_npc.SetPathCatchState(false);
			(m_npc as WorkerController).TakeUpRes();
			AnimationUtil.CrossAnimate(m_npc.gameObject, m_npc.GetAnimationWithState(this), WrapMode.ClampForever);
		}

		// 0x1033d8
		public override void OnExitState()
		{
		}
	}
}
