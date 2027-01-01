using UnityEngine;

namespace CoMZ2
{
	public class FatCookSummonState : EnemyState
	{
		protected FatCookController fat_cook;

		// 0xc99ec
		public override void DoStateLogic(float deltaTime)
		{
			fat_cook.AlwaysLookAtTarget();
			if (AnimationUtil.IsAnimationPlayedPercentage(fat_cook.gameObject, fat_cook.ANI_SKILL_SUMMON, 1f))
			{
				fat_cook.SetState(fat_cook.IDLE_STATE);
			}
		}

		// 0xc9a8c
		public override void OnEnterState()
		{
			if (fat_cook == null)
			{
				fat_cook = m_enemy as FatCookController;
			}
			m_enemy.SetPathCatchState(false);
			fat_cook.summon_enable = false;
			AnimationUtil.CrossAnimate(fat_cook.gameObject, fat_cook.ANI_SKILL_SUMMON, WrapMode.ClampForever);
			fat_cook.PlayEffSummon();
		}

		public override void OnExitState()
		{
		}
	}
}
