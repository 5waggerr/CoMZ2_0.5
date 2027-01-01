using UnityEngine;

public class SingBuyItemViewContrl : MonoBehaviour
{
	private int m_page;

	private UIBuyItemData m_data;

	public TUIMeshSprite m_photo;

	public TUILabel m_count;

	public TUILabel m_price;

	public int Page
	{
		// 0x144c58
		set
		{
			m_page = value;
		}
	}

	public UIBuyItemData Data
	{
		// 0x144c94
		set
		{
			m_data = value;
		}
	}

	// 0x144cd0
	private void Start()
	{
	}

	// 0x144cfc
	private void Update()
	{
	}

	// 0x144d28
	public void ExpressData(UIBuyItemData buy_item_data)
	{
		m_photo.texture = buy_item_data.m_photo;
		m_count.Text = buy_item_data.m_num.ToString();
		m_price.Text = buy_item_data.m_price.ToString();
	}
}
