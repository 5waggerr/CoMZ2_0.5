public class AvatarShopPanelController : UIPanelController
{
	public AvatarShopController cur_avatar;

	public TUIButtonClick primary_weapon_button;

	public TUIButtonClick secondary_weapon_button;

	// 0x112b4c
	private void Start()
	{
	}

	// 0x112b78
	private void Update()
	{
	}

	// 0x112ba4
	public void ResetAvatarPanel(AvatarShopController avatar)
	{
		cur_avatar = avatar;
		primary_weapon_button.m_NormalObj.GetComponent<TUIMeshSprite>().texture = cur_avatar.avatar_data.primary_equipment;
		primary_weapon_button.m_PressObj.GetComponent<TUIMeshSprite>().texture = cur_avatar.avatar_data.primary_equipment;
		secondary_weapon_button.m_NormalObj.GetComponent<TUIMeshSprite>().texture = cur_avatar.avatar_data.secondary_equipment;
		secondary_weapon_button.m_PressObj.GetComponent<TUIMeshSprite>().texture = cur_avatar.avatar_data.secondary_equipment;
	}
}
