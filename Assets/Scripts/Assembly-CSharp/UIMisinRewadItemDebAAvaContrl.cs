using UnityEngine;

public class UIMisinRewadItemDebAAvaContrl : MonoBehaviour
{
	public TUIMeshSprite m_icon;

	// 0x158308
	private void Start()
	{
	}

	// 0x158334
	private void Update()
	{
	}

	// 0x158360
	public void ChangeValue(string pIcon)
	{
		m_icon.texture = pIcon;
	}
}
