using UnityEngine;

public class ShopWeaponScrollerList : MonoBehaviour
{
	public WeaponPanelController panel_controller;

	// 0xe5f54
	private void Start()
	{
	}

	// 0xe5f80
	private void Update()
	{
	}

	// 0xe5fac
	public void OnScrollEnd()
	{
		if (panel_controller != null)
		{
			panel_controller.OnScrollEnd();
		}
	}
}
