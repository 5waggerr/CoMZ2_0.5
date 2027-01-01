public class UISecdMisnDetlPanlContrl : UIMisnDetlPanlContrl
{
	// 0x159404
	private void Start()
	{
	}

	// 0x159430
	private void OnDestroy()
	{
	}

	// 0x15945c
	private void Update()
	{
	}

	// 0x159488
	public override void ExprsData()
	{
		if (m_misnData.m_photo != string.Empty)
		{
			m_photo.texture = m_misnData.m_photo;
		}
		base.ExprsData();
	}
}
