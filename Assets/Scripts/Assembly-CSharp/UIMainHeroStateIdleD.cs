using UnityEngine;

public class UIMainHeroStateIdleD : UIMainHeroState
{
	// 0x1530f8
	public override void DoStateLogic(float deltaTime)
	{
		if (!AnimationManager.IsPlayingAnimation(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_d))
		{
			AnimationManager.CrossAnimate(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_d, WrapMode.Loop);
		}
	}

	// 0x15316c
	public override void OnEnterState()
	{
	}

	// 0x153198
	public override void OnExitState()
	{
	}
}
