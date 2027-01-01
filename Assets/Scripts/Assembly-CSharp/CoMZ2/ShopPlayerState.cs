using UnityEngine;

namespace CoMZ2
{
	public class ShopPlayerState : ObjectState
	{
		protected ShopPlayerStateType state_type;

		protected AvatarShopController m_player;

		// 0x10bad0
		public ShopPlayerStateType GetStateType()
		{
			return state_type;
		}

		// 0x10bb04
		public static ShopPlayerState Create(ShopPlayerStateType type, AvatarShopController player)
		{
			ShopPlayerState shopPlayerState;
			switch (type)
			{
			case ShopPlayerStateType.Idle:
				shopPlayerState = new ShopPlayerIdleState();
				break;
			case ShopPlayerStateType.IdleAfter:
				shopPlayerState = new ShopPlayerIdleAfterState();
				break;
			case ShopPlayerStateType.OnClick:
				shopPlayerState = new ShopPlayerOnClickState();
				break;
			case ShopPlayerStateType.OnWait:
				shopPlayerState = new ShopPlayerOnWaitState();
				break;
			default:
				shopPlayerState = new ShopPlayerIdleState();
				Debug.LogError("ShopPlayerState Create Error! Type:" + type);
				break;
			}
			shopPlayerState.state_type = type;
			shopPlayerState.m_player = player;
			return shopPlayerState;
		}

		// 0x10bc34
		public override void DoStateLogic(float deltaTime)
		{
		}
	}
}
