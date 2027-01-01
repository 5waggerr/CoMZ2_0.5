using UnityEngine;

namespace CoMZ2
{
	public class NPCFearState : NPCState
	{
		private float cur_time;

		// 0x1028d0
		public float fear_time = 5f;

		// 0x102918
		public override void DoStateLogic(float deltaTime)
		{
			cur_time += deltaTime;
			if (cur_time >= fear_time)
			{
				m_npc.SetState(m_npc.IDLE_STATE);
			}
			if (!AnimationUtil.IsPlayingAnimation(m_npc.gameObject, m_npc.ANI_FEAR))
			{
				AnimationUtil.CrossAnimate(m_npc.gameObject, m_npc.ANI_FEAR, WrapMode.Loop);
			}
		}

		// 0x1029e4
		public override void OnEnterState()
		{
			m_npc.SetPathCatchState(false);
			cur_time = 0f;
		}

		public override void OnExitState()
		{
		}
	}
}
