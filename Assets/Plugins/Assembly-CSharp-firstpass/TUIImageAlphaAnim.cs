public class TUIImageAlphaAnim : TUIValueAnim
{
	private TUIMeshSprite m_Sprite;

	// 0x140a8
	private void Start()
	{
		m_Sprite = gameObject.GetComponent<TUIMeshSprite>();
		m_fBeginValue = m_Sprite.m_color.a;
	}

	// 0x14128
	protected override void OnValueUpdate(float value)
	{
		m_Sprite.alpha = value;
	}
}
