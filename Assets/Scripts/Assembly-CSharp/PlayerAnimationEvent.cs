using UnityEngine;

public class PlayerAnimationEvent : MonoBehaviour
{
	protected PlayerController player;

	// 0x104068
	private void Start()
	{
	}

	// 0x104094
	private void Update()
	{
	}

	// 0x1040c0
	private void OnAttack()
	{
		if (player != null)
		{
			player.CheckHit();
		}
	}

	// 0x10411c
	private void OnSpecialAttack()
	{
		if (player != null)
		{
			player.ReleaseChaisawTarget();
		}
	}

	// 0x104174
	public void SetController(PlayerController pController)
	{
		player = pController;
	}
}
