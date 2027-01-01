using UnityEngine;

public class UIMisinRewadItemCurrcContrl : MonoBehaviour
{
	public TUIMeshSprite m_icon;

	public TUILabel m_value;

	// 0x158218
	private void Start()
	{
	}

	// 0x158244
	private void Update()
	{
	}

	// 0x158270
	public void ChangeValue(string pIcon, string pVal)
	{
		m_icon.texture = pIcon;
		m_value.Text = pVal;
	}
}
