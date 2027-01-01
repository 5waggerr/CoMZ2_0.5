using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleCharacterMotor : CharacterMotor
{
	// 0xb2b60
	private bool firstframe = true;

	private CharacterController m_controller;

	private float tem_angle;

	private float tem_speed;

	private float tem_a;

	private float tem_b;

	public override Vector3 desiredVelocity
	{
		// 0xb3144
		get
		{
			if (m_desiredMovementDirection == Vector3.zero)
			{
				return Vector3.zero;
			}
			return m_desiredMovementDirection * UpdateSpeedVal();
		}
	}

	// 0xb2b9c
	private void Start()
	{
		m_controller = GetComponent<CharacterController>();
	}

	// 0xb2c28
	private void UpdateVelocity()
	{
		Vector3 velocity = m_controller.velocity;
		if (firstframe)
		{
			velocity = Vector3.zero;
			firstframe = false;
		}
		if (m_Grounded)
		{
			velocity = Util.ProjectOntoPlane(velocity, transform.up);
		}
		Vector3 vector = velocity;
		m_Jumping = false;
		if (m_Grounded)
		{
			Vector3 vector2 = desiredVelocity - velocity;
			if (vector2.magnitude > maxVelocityChange)
			{
				vector2 = vector2.normalized * maxVelocityChange;
			}
			vector += vector2;
			if (canJump && Input.GetButton("Jump"))
			{
				vector += transform.up * Mathf.Sqrt(jumpHeight * 2f * gravity);
				m_Jumping = true;
			}
		}
		vector += transform.up * (0f - gravity) * Time.deltaTime;
		if (m_Jumping)
		{
			vector -= transform.up * (0f - gravity) * Time.deltaTime / 2f;
		}
		CollisionFlags collisionFlags = m_controller.Move(vector * Time.deltaTime);
		m_Grounded = (collisionFlags & CollisionFlags.Below) != 0;
	}

	// 0xb30bc
	public void DoLogic()
	{
		if (Time.deltaTime != 0f && Time.timeScale != 0f)
		{
			UpdateVelocity();
		}
	}

	// 0xb3280
	public float UpdateSpeedVal()
	{
		tem_angle = Vector3.Angle(transform.forward, m_desiredMovementDirection);
		if (tem_angle <= 90f)
		{
			tem_a = (maxSidewaysSpeed - maxForwardSpeed) / 90f;
			tem_b = maxForwardSpeed;
		}
		else
		{
			tem_a = (maxBackwardsSpeed - maxSidewaysSpeed) / 90f;
			tem_b = maxSidewaysSpeed * 2f - maxBackwardsSpeed;
		}
		tem_speed = tem_a * tem_angle + tem_b;
		return tem_speed;
	}
}
