using UnityEngine;

public class SinglePrimaryWeaponViewController : MonoBehaviour
{
	private Transform cacheTrans;

	public TUIMeshSprite m_photo;

	public TUIMeshSprite m_frame;

	public Transform TransScrollView;

	private UIWeaponData m_weapon_data;

	private int m_page;

	public int Page
	{
		// 0x15c990
		get
		{
			return m_page;
		}
		// 0x15c9c4
		set
		{
			m_page = value;
		}
	}

	// 0x15c950
	public void SetWeaponData(UIWeaponData weapon_data)
	{
		m_weapon_data = weapon_data;
		ExpresData();
	}

	// 0x15ca00
	private void Awake()
	{
		cacheTrans = transform;
	}

	// 0x15ca40
	private void Start()
	{
		TransScrollView = cacheTrans.parent;
	}

	// 0x15ca8c
	private void Update()
	{
		Vector3 vector = TransScrollView.localPosition + cacheTrans.localPosition;
		float num = 1f - Mathf.Abs(vector.x) * 0.6f / 300f;
		cacheTrans.localScale = new Vector3(num, num, 1f);
		float a = 1f - Mathf.Abs(vector.x) * 1f / 300f;
		Color color = new Color(1f, 1f, 1f, a);
		m_frame.color = color;
		m_photo.color = color;
		float num2 = 0f;
		if (Mathf.Abs(vector.x) < 100f)
		{
			num2 = ((!(Mathf.Abs(vector.x) < 50f)) ? (-19f) : (-20f));
		}
		else
		{
			num2 = Mathf.Abs(900f / vector.x);
			num2 = 0f - num2;
		}
		cacheTrans.localPosition = new Vector3(cacheTrans.localPosition.x, cacheTrans.localPosition.y, num2);
	}

	// 0x15cfc4
	private void ExpresData()
	{
		m_photo.texture = m_weapon_data.m_photo;
		if (!m_weapon_data.m_own)
		{
			m_photo.GrayStyle = true;
		}
	}
}
