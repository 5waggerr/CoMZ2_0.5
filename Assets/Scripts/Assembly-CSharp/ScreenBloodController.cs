using UnityEngine;

public class ScreenBloodController : MonoBehaviour
{
	// 0x10dfd4
	public float speed = 1f;

	private bool is_injure;

	private TUIMeshSprite m_sprite;

	public bool enable_scale = true;

	// 0x10e028
	private void Start()
	{
		m_sprite = GetComponent<TUIMeshSprite>();
		if (enable_scale && Mathf.Max(Screen.width, Screen.height) >= 960)
		{
			float num = Screen.width;
			float num2 = Screen.height;
			base.transform.localScale = new Vector3(base.transform.localScale.x * (num / 960f), base.transform.localScale.y * (num2 / 640f), 1f);
		}
	}

	// 0x10e224
	private void Update()
	{
		if (!(m_sprite == null) && is_injure)
		{
			m_sprite.color = new Color(1f, 1f, 1f, m_sprite.m_color.a - speed * Time.deltaTime);
			if (m_sprite.m_color.a <= 0.1f)
			{
				m_sprite.color = new Color(1f, 1f, 1f, 0f);
				is_injure = false;
			}
		}
	}

	// 0x10e54c
	public void OnInjured()
	{
		m_sprite.color = Color.white;
		is_injure = true;
	}
}
