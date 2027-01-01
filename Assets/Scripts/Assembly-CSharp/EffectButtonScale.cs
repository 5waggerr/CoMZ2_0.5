using UnityEngine;

[RequireComponent(typeof(TUIScaleAnim))]
public class EffectButtonScale : MonoBehaviour
{
	[SerializeField]
	protected float upScale;

	[SerializeField]
	protected float downScale;

	protected TUIScaleAnim scaleAnim;

	// 0x16a8d4
	private void Awake()
	{
		scaleAnim = GetComponent<TUIScaleAnim>();
	}

	// 0x16a924
	private void OnDown()
	{
		scaleAnim.m_fEndValue = downScale;
		scaleAnim.m_bFinished = false;
		scaleAnim.UpdateImmdietly();
	}

	// 0x16a984
	private void OnUp()
	{
		scaleAnim.m_fEndValue = upScale;
		scaleAnim.m_bFinished = false;
		scaleAnim.UpdateImmdietly();
	}
}
