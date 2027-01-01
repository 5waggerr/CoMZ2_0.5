using UnityEngine;

public class EnemyAnimationEvent : MonoBehaviour
{
	protected EnemyController enemy;

	// 0xc6410
	private void Start()
	{
	}

	// 0xc643c
	private void Update()
	{
	}

	// 0xc6468
	private void OnAttack()
	{
		if (enemy != null)
		{
			enemy.CheckHit();
		}
	}

	// 0xc64c4
	private void OnAttackAfter()
	{
		if (enemy != null)
		{
			enemy.CheckHitAfter();
		}
	}

	// 0xc6520
	private void OnHaokeRush()
	{
		if (enemy != null)
		{
			HaokeController haokeController = enemy as HaokeController;
			if (haokeController != null)
			{
				haokeController.OnHaokeRushReady();
			}
		}
	}

	// 0xc65cc
	private void OnHaokeTank()
	{
		if (enemy != null)
		{
			HaokeController haokeController = enemy as HaokeController;
			if (haokeController != null)
			{
				haokeController.OnHaokeTankStart();
			}
		}
	}

	// 0xc6678
	private void OnHaokeSummon()
	{
		if (enemy != null)
		{
			HaokeController haokeController = enemy as HaokeController;
			if (haokeController != null)
			{
				haokeController.OnHaokeSummonReady();
			}
		}
	}

	// 0xc6724
	private void OnFatFocus()
	{
		if (enemy != null)
		{
			FatCookController fatCookController = enemy as FatCookController;
			if (fatCookController != null)
			{
				fatCookController.PlayEffRing();
			}
		}
	}

	// 0xc67d0
	private void OnFatComboEff1()
	{
		if (enemy != null)
		{
			FatCookController fatCookController = enemy as FatCookController;
			if (fatCookController != null)
			{
				fatCookController.PlayEffCombo1();
			}
		}
	}

	// 0xc687c
	private void OnFatComboEff2()
	{
		if (enemy != null)
		{
			FatCookController fatCookController = enemy as FatCookController;
			if (fatCookController != null)
			{
				fatCookController.PlayEffCombo2();
			}
		}
	}

	// 0xc6928
	public void SetController(EnemyController eController)
	{
		enemy = eController;
	}
}
