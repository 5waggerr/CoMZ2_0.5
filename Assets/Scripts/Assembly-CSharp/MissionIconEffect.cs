using UnityEngine;

public class MissionIconEffect : MonoBehaviour
{
	// 0x1120D4
	public bool updown = true;

	public bool brightness;

	public bool frameBrightness;

	public float speed = 200f;

	public float minValue;

	public float maxValue = 10f;

	private float deltaTime;

	private bool positiveDirection = true;

	private float startValue;

	public OnFrameBrightnessMax onFrameBrightnessMax;

	public OnFrameBrightnessMin onFrameBrightnessMin;

	// 0x112148
	private void Start()
	{
		if (updown)
		{
			startValue = transform.localPosition.y;
		}
	}

	// 0x1121C4
	private void Update()
	{
		deltaTime += Time.deltaTime;
		if (deltaTime < 0.02f)
		{
			return;
		}
		if (updown)
		{
			float y = transform.localPosition.y;
			if (positiveDirection)
			{
				y = Mathf.Clamp(y + deltaTime * speed, startValue + minValue, startValue + maxValue);
				if (y == startValue + maxValue)
				{
					positiveDirection = false;
				}
			}
			else
			{
				y = Mathf.Clamp(y - deltaTime * speed, startValue + minValue, startValue + maxValue);
				if (y == startValue + minValue)
				{
					positiveDirection = true;
				}
			}
			transform.localPosition = new Vector3(transform.localPosition.x, y, transform.localPosition.z);
		}
		if (brightness)
		{
			float a = GetComponent<Renderer>().material.GetColor("_Color").a;
			if (positiveDirection)
			{
				a = Mathf.Clamp(a + deltaTime * speed, minValue, maxValue);
				if (a == maxValue)
				{
					positiveDirection = false;
				}
			}
			else
			{
				a = Mathf.Clamp(a - deltaTime * speed, minValue, maxValue);
				if (a == minValue)
				{
					positiveDirection = true;
				}
			}
			GetComponent<Renderer>().material.SetColor("_Color", new Color(a, a, a, a));
		}
		if (frameBrightness)
		{
			float a2 = gameObject.GetComponent<TUIMeshSprite>().color.a;
			if (positiveDirection)
			{
				a2 = Mathf.Clamp(a2 + deltaTime * speed, minValue, maxValue);
				if (a2 == maxValue)
				{
					positiveDirection = false;
					if (onFrameBrightnessMax != null)
					{
						onFrameBrightnessMax();
					}
				}
			}
			else
			{
				a2 = Mathf.Clamp(a2 - deltaTime * speed, minValue, maxValue);
				if (a2 == minValue)
				{
					positiveDirection = true;
					if (onFrameBrightnessMin != null)
					{
						onFrameBrightnessMin();
					}
				}
			}
			gameObject.GetComponent<TUIMeshSprite>().color = new Color(1f, 1f, 1f, a2);
		}
		deltaTime = 0f;
	}
}
