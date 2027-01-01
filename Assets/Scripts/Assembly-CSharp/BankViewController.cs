using System.Collections.Generic;
using UnityEngine;

public class BankViewController : MonoBehaviour
{
	public HHTUIScrollerEx m_scroll_view_buy_items;

	public Transform m_scroll_view_buy_item;

	public GameObject m_view_single_item;

	private List<GameObject> m_buyItems;

	// 0x1441e4
	private float m_itemSpace = 150f;

	public float m_scrollViewOffsetXMax;

	public float m_scrollViewOffsetXMin;

	// 0x144230
	private void Awake()
	{
		UIDataServer.Instance().Initialize();
		EventCenter.Instance.Register<UIDataEvent.EventSendData>(ParseDataBank);
	}

	// 0x1442dc
	private void Start()
	{
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("eventplayer", "bank"));
		EventCenter.Instance.Publish(this, new UIDataEvent.EventGetData("bank", "eventbank"));
	}

	// 0x144400
	private void OnDestroy()
	{
		EventCenter.Instance.Unregister<UIDataEvent.EventSendData>(ParseDataBank);
	}

	// 0x14449c
	private void Update()
	{
	}

	// 0x1444c8
	public void ParseDataBank(object sender, UIDataEvent.EventSendData pEvent)
	{
		if (pEvent.GetUISenderName() != "bank")
		{
			return;
		}
		UIGameData gameData = pEvent.GetGameData();
		if (pEvent.GetEventName() == "eventbank")
		{
			List<UIBuyItemData> buyItemData = gameData.GetBuyItemData();
			if (m_buyItems == null)
			{
				m_buyItems = new List<GameObject>(15);
				float num = 0f;
				float num2 = 0f;
				for (int i = 0; i < buyItemData.Count; i++)
				{
					UIBuyItemData uIBuyItemData = buyItemData[i];
					if (m_scroll_view_buy_items.pageX.Length != 0)
					{
						m_scroll_view_buy_items.pageX[i] = num;
					}
					num -= m_itemSpace;
					GameObject gameObject = (GameObject)Object.Instantiate(m_view_single_item);
					gameObject.SetActive(true);
					m_buyItems.Add(gameObject);
					SingBuyItemViewContrl component = gameObject.GetComponent<SingBuyItemViewContrl>();
					Transform transform = gameObject.transform;
					component.ExpressData(uIBuyItemData);
					component.Page = i;
					transform.parent = m_scroll_view_buy_item;
					transform.localPosition = new Vector3(num2, 0f, transform.localPosition.z);
					num2 += m_itemSpace;
					component.Data = uIBuyItemData;
				}
				m_scroll_view_buy_items.position = new Vector2(m_scrollViewOffsetXMax, m_scroll_view_buy_items.position.y);
				m_scroll_view_buy_item.localPosition = new Vector3(m_scrollViewOffsetXMax, m_scroll_view_buy_item.localPosition.y, m_scroll_view_buy_item.localPosition.z);
				HHTUIScrollerEx scroll_view_buy_items = m_scroll_view_buy_items;
				float scrollViewOffsetXMax = m_scrollViewOffsetXMax;
				m_scroll_view_buy_items.borderXMax = scrollViewOffsetXMax;
				scroll_view_buy_items.rangeXMax = scrollViewOffsetXMax;
				HHTUIScrollerEx scroll_view_buy_items2 = m_scroll_view_buy_items;
				float scrollViewOffsetXMin = m_scrollViewOffsetXMin;
				m_scroll_view_buy_items.borderXMin = scrollViewOffsetXMin;
				scroll_view_buy_items2.rangeXMin = scrollViewOffsetXMin;
				m_scroll_view_buy_items.rangeYMax = 17f;
				m_scroll_view_buy_items.rangeYMin = 17f;
				m_scroll_view_buy_items.borderYMax = 17f;
				m_scroll_view_buy_items.borderYMin = 17f;
			}
			else
			{
				for (int j = 0; j < buyItemData.Count; j++)
				{
					UIBuyItemData uIBuyItemData2 = buyItemData[j];
					GameObject gameObject2 = m_buyItems[j];
					SingBuyItemViewContrl component2 = gameObject2.GetComponent<SingBuyItemViewContrl>();
					_ = gameObject2.transform;
					component2.ExpressData(uIBuyItemData2);
					component2.Data = uIBuyItemData2;
				}
			}
		}
		else if (pEvent.GetEventName() == "eventplayer")
		{
			UIPlayerData playerData = gameData.GetPlayerData();
			TGCData component3 = base.gameObject.transform.Find("TokenGoldCrystal").GetComponent<TGCData>();
			component3.Display(playerData.m_token, playerData.m_gold, playerData.m_crystal);
		}
	}
}
