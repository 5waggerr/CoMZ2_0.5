using UnityEngine;

public class UIMainPanelControllerB : MonoBehaviour
{
	// 0x157f24
	private void Start()
	{
	}

	// 0x157f50
	private void Update()
	{
	}

	// 0x157f7c
	public virtual void Show()
	{
		base.transform.localPosition = new Vector3(0f, 0f, base.transform.localPosition.z);
		base.gameObject.SetActive(true);
	}

	// 0x1580b0
	public virtual void Hide()
	{
		base.transform.localPosition = new Vector3(0f, 0f, base.transform.localPosition.z);
		base.gameObject.SetActive(false);
	}
}
