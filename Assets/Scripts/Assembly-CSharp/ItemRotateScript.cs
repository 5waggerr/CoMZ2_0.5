using UnityEngine;

public class ItemRotateScript : MonoBehaviour
{
	private bool moveUp;

	// 0xb50c8
	public Vector3 rotationSpeed = new Vector3(0f, 45f, 0f);

	public bool enableUpandDown = true;

	protected float deltaTime;

	public float moveSpeed = 0.2f;

	public float HighPos = 1.2f;

	public float LowPos = 1f;

	private float ori_y;

	// 0xb51f4
	private void Start()
	{
		ori_y = transform.position.y;
	}

	// 0xb5268
	private void Update()
	{
		deltaTime += Time.deltaTime;
		if (deltaTime >= 0.03f)
		{
			transform.Rotate(rotationSpeed * deltaTime);
			if (enableUpandDown)
			{
				if (!moveUp)
				{
					float num = Mathf.MoveTowards(transform.position.y, ori_y + LowPos, moveSpeed * deltaTime);
					transform.position = new Vector3(transform.position.x, num, transform.position.z);
					if (num <= ori_y + LowPos)
					{
						moveUp = true;
					}
				}
				else
				{
					float num2 = Mathf.MoveTowards(transform.position.y, ori_y + HighPos, moveSpeed * deltaTime);
					transform.position = new Vector3(transform.position.x, num2, transform.position.z);
					if (num2 >= ori_y + HighPos)
					{
						moveUp = false;
					}
				}
			}
			deltaTime = 0f;
		}
	}
}
