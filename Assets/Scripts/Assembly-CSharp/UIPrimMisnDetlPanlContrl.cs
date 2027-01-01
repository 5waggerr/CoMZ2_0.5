public class UIPrimMisnDetlPanlContrl : UIMisnDetlPanlContrl
{
	// 0x1592d8
	private void Start()
	{
	}

	// 0x159304
	private void OnDestroy()
	{
	}

	// 0x159330
	private void Update()
	{
	}

	// 0x15935c
	public override void ExprsData()
	{
		if (m_misnData.m_photo != string.Empty)
		{
			m_photo.texture = m_misnData.m_photo;
		}
		base.ExprsData();
	}
}
