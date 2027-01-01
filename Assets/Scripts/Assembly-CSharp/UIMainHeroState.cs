public class UIMainHeroState : ObjectState
{
	protected UI_MAIN_HERO_STATE m_hero_state_type;

	protected MainAvatarController m_avatar_controller;

	// 0x152af8
	public UI_MAIN_HERO_STATE GetHeroStateType()
	{
		return m_hero_state_type;
	}

	// 0x152b2c
	public static UIMainHeroState Create(UI_MAIN_HERO_STATE state, MainAvatarController avatar_controller)
	{
		UIMainHeroState uIMainHeroState = null;
		switch (state)
		{
		case UI_MAIN_HERO_STATE.STATE_IDLE_A:
			uIMainHeroState = new UIMainHeroStateIdleA();
			break;
		case UI_MAIN_HERO_STATE.STATE_IDLE_B:
			uIMainHeroState = new UIMainHeroStateIdleB();
			break;
		case UI_MAIN_HERO_STATE.STATE_IDLE_C:
			uIMainHeroState = new UIMainHeroStateIdleC();
			break;
		case UI_MAIN_HERO_STATE.STATE_IDLE_D:
			uIMainHeroState = new UIMainHeroStateIdleD();
			break;
		case UI_MAIN_HERO_STATE.STATE_IDLE_E:
			uIMainHeroState = new UIMainHeroStateIdleE();
			break;
		}
		uIMainHeroState.m_hero_state_type = state;
		uIMainHeroState.m_avatar_controller = avatar_controller;
		return uIMainHeroState;
	}

	// 0x152c2c
	public override void DoStateLogic(float deltaTime)
	{
	}

	// 0x152c5c
	public override void OnEnterState()
	{
	}

	// 0x152c88
	public override void OnExitState()
	{
	}
}
