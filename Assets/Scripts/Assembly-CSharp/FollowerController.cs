using CoMZ2;
using UnityEngine;

public class FollowerController : NPCController
{
	public Transform target_trans;

	public bool arrived_home;

	// 0x10093c
	public float SqrDistanceFromPlayer
	{
		get
		{
			if (target_trans != null)
			{
				return (target_trans.transform.position - transform.position).sqrMagnitude;
			}
			return 9999f;
		}
	}

	// 0x10047c
	public override void Init()
	{
		ANI_IDLE = "Fear01";
		base.Init();
	}

	// 0x1004c4
	public override void DetermineState()
	{
		if (npcState.GetStateType() == NPCStateType.Dead || npcState.GetStateType() == NPCStateType.Injured || npcState.GetStateType() == NPCStateType.Fear)
		{
			return;
		}
		if (target_trans == null)
		{
			SetState(IDLE_STATE);
		}
		else if (ArrivedTarget())
		{
			SetState(IDLE_STATE);
			if (!arrived_home)
			{
				arrived_home = true;
				GameSceneController.Instance.game_main_panel.npc_convoy_panel.SetContent(1 + " / " + 1);
			}
		}
		else
		{
			SetState(RUN_STATE);
		}
	}

	// 0x100650
	public override void OnHit(float damage, WeaponController weapon, ObjectController controller, Vector3 hit_point, Vector3 hit_normal)
	{
		if (GameSceneController.Instance.GamePlayingState != PlayingState.Gaming || npcState == DEAD_STATE)
		{
			return;
		}
		injured_time = Time.time;
		if (npc_data.OnInjured(damage))
		{
			OnDead(damage, weapon, controller, hit_point, hit_normal);
			SetState(DEAD_STATE);
		}
		else if (npcState.GetStateType() != NPCStateType.Injured && npcState.GetStateType() != NPCStateType.Fear)
		{
			if (Random.Range(0, 100) % 2 == 0)
			{
				AnimationUtil.CrossAnimate(gameObject, ANI_INJURED, WrapMode.ClampForever);
				SetState(INJURED_STATE);
			}
			else
			{
				SetState(FEAR_STATE);
			}
		}
		SetHpBar(npc_data.cur_hp / npc_data.hp_capacity);
	}

	// 0x10085c
	public override void OnDead(float damage, WeaponController weapon, ObjectController controller, Vector3 hit_point, Vector3 hit_normal)
	{
	}

	// 0x1008d4
	public virtual bool ArrivedTarget()
	{
		return SqrDistanceFromPlayer < 2f;
	}

	// 0x100a34
	public void StartConvoyed(Transform trans)
	{
		target_trans = trans;
		nav_pather.SetTarget(target_trans);
		GameSceneController.Instance.OnStartConvoyed();
	}
}
