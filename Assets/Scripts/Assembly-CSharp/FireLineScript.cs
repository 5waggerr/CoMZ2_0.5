using UnityEngine;

public class FireLineScript : MonoBehaviour
{
	public float speed;

	protected Vector3 begin_pos;

	protected Vector3 end_pos;

	protected Vector3 direct;

	protected float startTime;

	protected float life_time;

	protected bool inited;

	// 0x11e414
	private void Start()
	{
	}

	// 0x11e440
	private void Update()
	{
		if (inited)
		{
			if (Time.time - startTime >= life_time)
			{
				GetComponent<FireLineItem>().OnItemDeactive();
			}
			transform.Translate(speed * direct * Time.deltaTime, Space.World);
		}
	}

	// 0x11e578
	public void Init(Vector3 beginPos, Vector3 endPos)
	{
		begin_pos = beginPos;
		end_pos = endPos;
		direct = (end_pos - begin_pos).normalized;
		transform.position = begin_pos;
		startTime = Time.time;
		life_time = (end_pos - begin_pos).magnitude / speed;
		inited = true;
	}
}
