using UnityEngine;

public class UIMainHeroStateIdleC : UIMainHeroState
{
	// 0x152fc0
	public override void DoStateLogic(float deltaTime)
	{
		if (AnimationManager.IsAnimationPlayedPercentage(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_c, 0.85f))
		{
			m_avatar_controller.SetHeroState(m_avatar_controller.m_hero_state_idle_d);
		}
	}

	// 0x15304c
	public override void OnEnterState()
	{
		AnimationManager.CrossAnimate(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_c, WrapMode.Once);
	}

	// 0x1530a0
	public override void OnExitState()
	{
	}
}
