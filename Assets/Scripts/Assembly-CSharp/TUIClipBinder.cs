using UnityEngine;

public class TUIClipBinder : TUIControl
{
	[SerializeField]
	protected TUIRect clipRect;

	// 0x16c2bc
	private void Awake()
	{
		if (null != clipRect)
		{
			UpdateClipRect(clipRect);
		}
	}

	// 0x16c308
	public void SetClipRect(TUIRect rect)
	{
		clipRect = rect;
		UpdateClipRect(rect);
	}

	// 0x16c34c
	private void UpdateClipRect(TUIRect rect)
	{
		TUIMeshSprite[] componentsInChildren = GetComponentsInChildren<TUIMeshSprite>(true);
		if (componentsInChildren != null && componentsInChildren.Length > 0)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				TUIMeshSprite tUIMeshSprite = componentsInChildren[i];
				if (null == rect)
				{
					tUIMeshSprite.updateForever = false;
					tUIMeshSprite.m_showClipObj = null;
				}
				else
				{
					tUIMeshSprite.updateForever = true;
					tUIMeshSprite.m_showClipObj = rect.gameObject;
				}
			}
		}
		TUIDrawSprite[] componentsInChildren2 = GetComponentsInChildren<TUIDrawSprite>(true);
		if (componentsInChildren2 == null || componentsInChildren2.Length <= 0)
		{
			return;
		}
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			TUIDrawSprite tUIDrawSprite = componentsInChildren2[j];
			if (null == rect)
			{
				tUIDrawSprite.clippingType = TUIDrawSprite.Clipping.None;
				tUIDrawSprite.clippingRect = null;
			}
			else
			{
				tUIDrawSprite.clippingType = TUIDrawSprite.Clipping.HardClip;
				tUIDrawSprite.clippingRect = rect;
			}
		}
	}
}
