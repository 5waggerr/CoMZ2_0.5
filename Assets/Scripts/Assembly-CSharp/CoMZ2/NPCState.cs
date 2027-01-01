using UnityEngine;

namespace CoMZ2
{
	public class NPCState : ObjectState
	{
		protected NPCStateType state_type;

		protected NPCController m_npc;

		// 0x102ff0
		public NPCStateType GetStateType()
		{
			return state_type;
		}

		// 0x103024
		public static NPCState Create(NPCStateType type, NPCController npc)
		{
			NPCState nPCState = null;
			switch (type)
			{
			case NPCStateType.Idle:
				nPCState = new NPCIdleState();
				break;
			case NPCStateType.Run:
				nPCState = new NPCRunState();
				break;
			case NPCStateType.Injured:
				nPCState = new NPCInjuredState();
				break;
			case NPCStateType.TakeUp:
				nPCState = new NPCTakeResState();
				break;
			case NPCStateType.PutDown:
				nPCState = new NPCPutDownResState();
				break;
			case NPCStateType.Fear:
				nPCState = new NPCFearState();
				break;
			case NPCStateType.Dead:
				nPCState = new NPCDeadState();
				break;
			default:
				nPCState = new NPCIdleState();
				Debug.LogError("NPCState Create Error! Type:" + type);
				break;
			}
			nPCState.state_type = type;
			nPCState.m_npc = npc;
			return nPCState;
		}

		// 0x1031c0
		public override void DoStateLogic(float deltaTime)
		{
		}
	}
}
