using UnityEngine;

public class UIMainHeroStateIdleA : UIMainHeroState
{
	private float m_cur_time;

	// 0x152ce0
	public override void DoStateLogic(float deltaTime)
	{
		if (!AnimationManager.IsPlayingAnimation(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_a))
		{
			AnimationManager.CrossAnimate(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_a, WrapMode.Loop);
		}
		m_cur_time += deltaTime;
		if (m_cur_time >= m_avatar_controller.m_idle_time)
		{
			m_avatar_controller.SetHeroState(m_avatar_controller.m_hero_state_idle_b);
		}
	}

	// 0x152db0
	public override void OnEnterState()
	{
		m_cur_time = 0f;
	}

	// 0x152df8
	public override void OnExitState()
	{
	}
}
