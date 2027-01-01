using System.Collections.Generic;
using UnityEngine;

public class ImageSaveEffectManager : MonoBehaviour
{
	// 0x16dbb0
	public List<GameObject> eff_set = new List<GameObject>();

	private ImageSaveEffect eff;

	// 0x16dc18
	private void Start()
	{
		eff = GetComponent<ImageSaveEffect>();
	}

	// 0x16dc68
	private void Update()
	{
		if (eff_set.Count > 0 && !eff.enabled)
		{
			eff.StartEff();
		}
		else if (eff_set.Count == 0 && eff.enabled)
		{
			eff.StopEff();
		}
	}
}
