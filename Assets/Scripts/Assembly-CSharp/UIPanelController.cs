using UnityEngine;

public class UIPanelController : MonoBehaviour
{
	// 0x114540
	private void Start()
	{
	}

	// 0x11456c
	private void Update()
	{
	}

	// 0x114598
	public virtual void Show()
	{
		base.transform.localPosition = new Vector3(0f, 0f, base.transform.localPosition.z);
		base.gameObject.SetActive(true);
	}

	// 0x1146cc
	public virtual void Hide()
	{
		base.transform.localPosition = new Vector3(0f, 0f, base.transform.localPosition.z);
		base.gameObject.SetActive(false);
	}
}
