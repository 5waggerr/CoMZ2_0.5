using UnityEngine;

public class MoScCamera : MonoBehaviour
{
	public Transform target;

	// 0x137C38
	private float distance = 10f;

	private float xSpeed = 250f;

	private float ySpeed = 120f;

	private int yMinLimit = -20;

	private int yMaxLimit = 80;

	private float x;

	private float y;

	private Vector2 oldPosition1;

	private Vector2 oldPosition2;

	// 0x137CC4
	private void Start()
	{
		Vector3 eulerAngles = transform.eulerAngles;
		x = eulerAngles.y;
		y = eulerAngles.x;
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().freezeRotation = true;
		}
	}

	// 0x137D70
	private void Update()
	{
		if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved)
		{
			x += Input.GetAxis("Mouse X") * xSpeed * 0.02f;
			y -= Input.GetAxis("Mouse Y") * ySpeed * 0.02f;
		}
		if (Input.touchCount > 1 && (Input.GetTouch(0).phase == TouchPhase.Moved || Input.GetTouch(1).phase == TouchPhase.Moved))
		{
			Vector3 vector = Input.GetTouch(0).position;
			Vector3 vector2 = Input.GetTouch(1).position;
			if (isEnlarge(oldPosition1, oldPosition2, vector, vector2))
			{
				if (distance > 3f)
				{
					distance -= 0.5f;
				}
			}
			else if (distance < 18.5f)
			{
				distance += 0.5f;
			}
			oldPosition1 = vector;
			oldPosition2 = vector2;
		}
	}

	// 0x138130
	private void LateUpdate()
	{
		if ((bool)target)
		{
			y = ClampAngle(y, yMinLimit, yMaxLimit);
			Quaternion quaternion = Quaternion.Euler(y, x, 0f);
			Vector3 position = quaternion * new Vector3(0f, 0f, 0f - distance) + target.position;
			transform.rotation = quaternion;
			transform.position = position;
		}
	}

	// 0x13839C
	private bool isEnlarge(Vector2 oP1, Vector2 oP2, Vector2 nP1, Vector2 nP2)
	{
		float num = Mathf.Sqrt((oP1.x - oP2.x) * (oP1.x - oP2.x) + (oP1.y - oP2.y) * (oP1.y - oP2.y));
		float num2 = Mathf.Sqrt((nP1.x - nP2.x) * (nP1.x - nP2.x) + (nP1.y - nP2.y) * (nP1.y - nP2.y));
		if (num < num2)
		{
			return true;
		}
		return false;
	}

	// 0x138520
	private static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}
}
