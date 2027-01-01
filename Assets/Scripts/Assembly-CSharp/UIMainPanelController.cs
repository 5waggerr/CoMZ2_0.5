using UnityEngine;

public class UIMainPanelController : MonoBehaviour
{
	// 0x153d6c
	private void Start()
	{
	}

	// 0x153d98
	private void Update()
	{
	}

	// 0x153dc4
	public virtual void Show()
	{
		base.transform.localPosition = new Vector3(0f, 0f, base.transform.localPosition.z);
		base.gameObject.SetActive(true);
		if (MainViewController.Instance.m_panelStack == null)
		{
			MainViewController.Instance.m_panelStack = new ViewContrlStack();
		}
		if (MainViewController.Instance.m_panelStack.Count <= 0 || (UIMainPanelController)MainViewController.Instance.m_panelStack.Peek() != this)
		{
			MainViewController.Instance.m_panelStack.Push(this);
		}
	}

	// 0x153fd8
	public virtual void Hide()
	{
		base.transform.localPosition = new Vector3(0f, 0f, base.transform.localPosition.z);
		base.gameObject.SetActive(false);
	}
}
