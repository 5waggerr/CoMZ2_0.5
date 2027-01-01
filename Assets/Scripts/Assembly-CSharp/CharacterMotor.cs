using UnityEngine;

public abstract class CharacterMotor : MonoBehaviour
{
	// 0xb0b98
	public float maxForwardSpeed = 1.5f;

	public float maxBackwardsSpeed = 1.5f;

	public float maxSidewaysSpeed = 1.5f;

	public float maxVelocityChange = 0.2f;

	public float gravity = 10f;

	public bool canJump = true;

	public float jumpHeight = 1f;

	public Vector3 forwardVector = Vector3.forward;

	protected Quaternion alignCorrection;

	protected bool m_Grounded;

	protected bool m_Jumping;

	protected Vector3 m_desiredMovementDirection;

	protected Vector3 m_desiredFacingDirection;

	public bool grounded
	{
		// 0xb0c88
		get
		{
			return m_Grounded;
		}
		// 0xb0cbc
		protected set
		{
			m_Grounded = value;
		}
	}

	public bool jumping
	{
		// 0xb0cf8
		get
		{
			return m_Jumping;
		}
		// 0xb0d2c
		protected set
		{
			m_Jumping = value;
		}
	}

	public Vector3 desiredMovementDirection
	{
		// 0xb0e94
		get
		{
			return m_desiredMovementDirection;
		}
		// 0xb0f00
		set
		{
			m_desiredMovementDirection = value;
			if (m_desiredMovementDirection.magnitude > 1f)
			{
				m_desiredMovementDirection = m_desiredMovementDirection.normalized;
			}
		}
	}

	public Vector3 desiredFacingDirection
	{
		// 0xb0fac
		get
		{
			return m_desiredFacingDirection;
		}
		// 0xb1018
		set
		{
			m_desiredFacingDirection = value;
			if (m_desiredFacingDirection.magnitude > 1f)
			{
				m_desiredFacingDirection = m_desiredFacingDirection.normalized;
			}
		}
	}

	public virtual Vector3 desiredVelocity
	{
		// 0xb10c4
		get
		{
			if (m_desiredMovementDirection == Vector3.zero)
			{
				return Vector3.zero;
			}
			float num = ((!(m_desiredMovementDirection.z > 0f)) ? maxBackwardsSpeed : maxForwardSpeed) / maxSidewaysSpeed;
			Vector3 normalized = new Vector3(m_desiredMovementDirection.x, 0f, m_desiredMovementDirection.z / num).normalized;
			float num2 = new Vector3(normalized.x, 0f, normalized.z * num).magnitude * maxSidewaysSpeed;
			return transform.rotation * (m_desiredMovementDirection * num2);
		}
	}

	// 0xb0d68
	private void Start()
	{
		alignCorrection = default(Quaternion);
		alignCorrection.SetLookRotation(forwardVector, Vector3.up);
		alignCorrection = Quaternion.Inverse(alignCorrection);
	}
}
