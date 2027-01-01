using UnityEngine;

public class player : MonoBehaviour
{
	public GameObject[] enemyObj;

	// 0x120a8
	public KeyCode[] keys_Attack = new KeyCode[3]
	{
		KeyCode.Alpha1,
		KeyCode.Alpha2,
		KeyCode.Alpha3
	};

	private int index;

	public AnimationClip[] animations_Attack;

	public AnimationClip[] animations_Hurt;

	public bool thirdPersonView;

	public KeyCode[] keys_Move = new KeyCode[4]
	{
		KeyCode.W,
		KeyCode.S,
		KeyCode.A,
		KeyCode.D
	};

	public AnimationClip animations_Idle;

	public AnimationClip[] animations_Run;

	public float runSpeed = 0.2f;

	private Vector2 moveDirectionN = new Vector2(0f, 1f);

	public Transform cameraAimTrs;

	public Camera cmr;

	public float mouseMoveSensitivity = 6f;

	private float cmrToPlayerDis;

	// 0x1226c
	private void Start()
	{
		GetComponent<Animation>()[animations_Idle.name].layer = -1;
		GetComponent<Animation>().Play(animations_Idle.name);
		GetComponent<Animation>()[animations_Run[0].name].layer = -1;
		GetComponent<Animation>()[animations_Run[1].name].layer = -1;
		GetComponent<Animation>()[animations_Run[2].name].layer = -1;
		GetComponent<Animation>()[animations_Run[3].name].layer = -1;
		moveDirectionN = new Vector2(transform.forward.x, transform.forward.z);
		if (cmr != null)
		{
			cmrToPlayerDis = (cmr.transform.position - cameraAimTrs.position).magnitude;
		}
		Cursor.lockState = CursorLockMode.Locked;
	}

	// 0x125ec
	private void OnHit()
	{
		if (enemyObj != null)
		{
			for (int i = 0; i < enemyObj.Length; i++)
			{
				if (enemyObj[i].GetComponent<Animation>()[animations_Hurt[index].name] != null)
				{
					enemyObj[i].GetComponent<Animation>().CrossFade(animations_Hurt[index].name);
				}
			}
		}
	}

	// 0x12748
	private void Update()
	{
		for (int i = 0; i < keys_Attack.Length; i++)
		{
			if (Input.GetKeyDown(keys_Attack[i]))
			{
				index = i;
				GetComponent<Animation>().Stop(animations_Attack[i].name);
				GetComponent<Animation>().CrossFade(animations_Attack[i].name);
			}
		}
		if (Input.GetKeyDown(KeyCode.Mouse0))
		{
			index = 0;
			GetComponent<Animation>().Stop(animations_Attack[0].name);
			GetComponent<Animation>().CrossFade(animations_Attack[0].name);
		}
		Vector2 zero = Vector2.zero;
		if (Input.GetKey(keys_Move[0]))
		{
			zero += new Vector2(transform.forward.x, transform.forward.z) * runSpeed;
			GetComponent<Animation>().CrossFade(animations_Run[0].name);
		}
		if (Input.GetKey(keys_Move[1]))
		{
			zero -= new Vector2(transform.forward.x, transform.forward.z) * runSpeed;
			GetComponent<Animation>().CrossFade(animations_Run[1].name);
		}
		if (Input.GetKey(keys_Move[2]))
		{
			zero -= new Vector2(transform.forward.z, 0f - transform.forward.x) * runSpeed;
			GetComponent<Animation>().CrossFade(animations_Run[2].name);
		}
		if (Input.GetKey(keys_Move[3]))
		{
			zero += new Vector2(transform.forward.z, 0f - transform.forward.x) * runSpeed;
			GetComponent<Animation>().CrossFade(animations_Run[3].name);
		}
		if (Mathf.Abs(zero.x) > 0.01f || Mathf.Abs(zero.y) > 0.01f)
		{
			if (!thirdPersonView)
			{
				moveDirectionN = zero.normalized;
				transform.position += new Vector3(zero.x, 0f, zero.y) * runSpeed;
			}
			else
			{
				moveDirectionN = zero.normalized;
				Vector2 a = new Vector2(transform.forward.x, transform.forward.z);
				a = Vector2.Lerp(a, zero, 0.6f);
				transform.forward = new Vector3(a.x, transform.forward.y, a.y);
				transform.position += new Vector3(zero.x, 0f, zero.y) * runSpeed;
			}
		}
		else
		{
			GetComponent<Animation>().CrossFade(animations_Idle.name);
		}
		if (cmr != null)
		{
			Vector3 eulerAngles = cmr.transform.eulerAngles;
			eulerAngles += new Vector3((0f - Input.GetAxis("Mouse Y")) * mouseMoveSensitivity, Input.GetAxis("Mouse X") * mouseMoveSensitivity, 0f);
			if (eulerAngles.x < 0f)
			{
				eulerAngles.x = 0f;
			}
			if (eulerAngles.x > 80f)
			{
				eulerAngles.x = 80f;
			}
			cmr.transform.eulerAngles = eulerAngles;
			cmr.transform.position = cameraAimTrs.position - cmr.transform.forward * cmrToPlayerDis;
			if (!thirdPersonView)
			{
				Vector3 forward = cameraAimTrs.position - cmr.transform.position;
				forward.y = 0f;
				transform.forward = forward;
			}
		}
	}
}
