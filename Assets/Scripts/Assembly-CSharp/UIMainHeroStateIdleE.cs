using UnityEngine;

public class UIMainHeroStateIdleE : UIMainHeroState
{
	private UI_WEAPON_ACTION_TYPE m_weapActType;

	// 0x1531f0
	public override void DoStateLogic(float deltaTime)
	{
		if (!AnimationManager.IsPlayingAnimation(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_e_lo))
		{
			AnimationManager.PlayAnimate(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_e_lo, WrapMode.Loop);
		}
		if (!AnimationManager.IsPlayingAnimation(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_e_up))
		{
			AnimationManager.PlayAnimate(m_avatar_controller.gameObject, m_avatar_controller.m_ani_idle_e_up, WrapMode.Loop);
		}
	}

	// 0x1532a8
	public override void OnEnterState()
	{
		m_avatar_controller.gameObject.GetComponent<Animation>()[m_avatar_controller.m_ani_idle_e_up].layer = 1;
		m_avatar_controller.gameObject.GetComponent<Animation>()[m_avatar_controller.m_ani_idle_e_up].AddMixingTransform(m_avatar_controller.m_node);
	}

	// 0x153364
	public override void OnExitState()
	{
	}
}
