using UnityEngine;

namespace CoMZ2
{
	public class EnemyState : ObjectState
	{
		protected EnemyStateType state_type;

		protected EnemyController m_enemy;

		// 0xc8fcc
		public static EnemyState Create(EnemyStateType type, EnemyController enemy)
		{
			EnemyState enemyState = null;
			switch (type)
			{
			case EnemyStateType.Idle:
				enemyState = new EnemyIdleState();
				break;
			case EnemyStateType.Patrol:
				enemyState = new EnemyPatrolState();
				break;
			case EnemyStateType.Catching:
				enemyState = new EnemyCatchingState();
				break;
			case EnemyStateType.Shoot:
				enemyState = new EnemyAttackState();
				break;
			case EnemyStateType.Injured:
				enemyState = new EnemyInjuredState();
				break;
			case EnemyStateType.Dead:
				enemyState = new EnemyDeadState();
				break;
			case EnemyStateType.Show:
				enemyState = new EnemyShowState();
				break;
			case EnemyStateType.AfterShoot:
				enemyState = new EnemyAfterAttackState();
				break;
			case EnemyStateType.Perceive:
				enemyState = new EnemyPerceiveState();
				break;
			case EnemyStateType.Rail:
				enemyState = new EnemyRailState();
				break;
			case EnemyStateType.NurseSkill:
				enemyState = new NurseSkillState();
				break;
			case EnemyStateType.Crow_Rush:
				enemyState = new CrowRushState();
				break;
			case EnemyStateType.FatCook_Skill_Attack:
				enemyState = new FatCookSkillAttackState();
				break;
			case EnemyStateType.FatCook_Combo:
				enemyState = new FatCookComboState();
				break;
			case EnemyStateType.FatCook_Summon:
				enemyState = new FatCookSummonState();
				break;
			case EnemyStateType.Haoke_Rush:
				enemyState = new HaokeRushState();
				break;
			case EnemyStateType.Haoke_Summon:
				enemyState = new HaokeSummonState();
				break;
			case EnemyStateType.Haoke_Tank:
				enemyState = new HaokeTankState();
				break;
			case EnemyStateType.ChaisawInjured:
				enemyState = new EnemyChaisawInjuredState();
				break;
			default:
				enemyState = new EnemyIdleState();
				Debug.LogError("EnemyState Create Error! Type:" + type);
				break;
			}
			enemyState.state_type = type;
			enemyState.m_enemy = enemy;
			return enemyState;
		}

		// 0xc92e8
		public EnemyStateType GetStateType()
		{
			return state_type;
		}

		public override void DoStateLogic(float deltaTime)
		{
		}
	}
}
