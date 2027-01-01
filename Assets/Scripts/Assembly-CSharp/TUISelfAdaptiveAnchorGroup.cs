using System.Collections.Generic;
using UnityEngine;

public class TUISelfAdaptiveAnchorGroup : MonoBehaviour
{
	// 0x16ca8c
	public bool lock568x384 = true;

	public bool anchorWhenStart = true;

	public List<Transform> trans;

	// 0x16cad0
	private void Start()
	{
		if (anchorWhenStart)
		{
			Anchor();
		}
	}

	// 0x16cb14
	public void Anchor()
	{
		if (trans == null)
		{
			return;
		}
		foreach (Transform tran in trans)
		{
			TUISelfAdaptiveAnchor.CastAnchor(transform.root.GetComponent<TUI>().Camera, tran, lock568x384);
		}
	}
}
