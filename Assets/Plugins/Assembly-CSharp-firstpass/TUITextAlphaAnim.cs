using UnityEngine;

public class TUITextAlphaAnim : TUIValueAnim
{
	private Material m_Material;

	// 0x14524
	private void Start()
	{
		m_Material = base.gameObject.GetComponent<MeshRenderer>().material;
		m_fBeginValue = m_Material.color.a;
	}

	// 0x145c8
	protected override void OnValueUpdate(float value)
	{
		Color color = m_Material.color;
		color.a = value;
		m_Material.color = color;
	}
}
