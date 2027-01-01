using UnityEngine;

public class DeAndAvaViewContrl : MonoBehaviour
{
	public TUIMeshSprite m_photo;

	// 0x1550f4
	private void Start()
	{
	}

	// 0x155120
	private void Update()
	{
	}

	// 0x15514c
	public void DisplayPhoto(string texture_name)
	{
		m_photo.texture = texture_name;
	}
}
