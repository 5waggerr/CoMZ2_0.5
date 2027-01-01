using UnityEngine;

public class UIMainHeroStateIdleB : UIMainHeroState
{
	private float m_cur_time;

	// 0x152e50
	public override void DoStateLogic(float deltaTime)
	{
		if (!AnimationManager.IsPlayingAnimation(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_b))
		{
			AnimationManager.CrossAnimate(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_b, WrapMode.Loop);
		}
		m_cur_time += deltaTime;
		if (m_cur_time >= m_avatar_controller.m_idle_time)
		{
			m_avatar_controller.SetHeroState(m_avatar_controller.m_hero_state_idle_a);
		}
	}

	// 0x152f20
	public override void OnEnterState()
	{
		m_cur_time = 0f;
	}

	// 0x152f68
	public override void OnExitState()
	{
	}
}
