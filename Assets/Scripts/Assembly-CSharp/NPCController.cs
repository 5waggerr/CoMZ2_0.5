using CoMZ2;
using UnityEngine;

public class NPCController : ObjectController
{
	// 0x100aa0
	public string ANI_IDLE = "Idle01";

	public string ANI_RUN = "Forward01";

	public string ANI_INJURED = "Damage01";

	public string ANI_DEAD = "Death01";

	public string ANI_FEAR = "Fear01";

	public string ani_injured = "Damage01";

	public string ani_injured_res = "Take_Damage01";

	public NPCState IDLE_STATE;

	public NPCState RUN_STATE;

	public NPCState INJURED_STATE;

	public NPCState DEAD_STATE;

	public NPCState FEAR_STATE;

	protected NPCState npcState;

	public NPCData npc_data;

	public ControllerNavPath nav_pather;

	public int npc_id;

	protected float injured_time;

	public SceneTUIMeshSprite hp_bar;

	public TUIRect hp_rect;

	protected float hp_width = 49f;

	protected float last_hp_update_time;

	protected bool is_hp_update;

	protected float hp_target_width;

	protected float hp_ori_width;

	public float hp_lerp_speed = 2f;

	// 0x100b90
	public NPCState Npc_State
	{
		get
		{
			return npcState;
		}
	}

	// 0x100bc4
	public float LastInjuredTime
	{
		get
		{
			return injured_time;
		}
	}

	// 0x100c04
	protected override void Start()
	{
		nav_pather = GetComponent<ControllerNavPath>();
		nav_pather.SetSpeed(npc_data.move_speed);
		Init();
		hp_bar = transform.Find("Hp_Bar").GetComponent<SceneTUIMeshSprite>();
		hp_rect = hp_bar.m_showClipObj.GetComponent<TUIRect>();
		SetHpBar(1f);
	}

	// 0x100d14
	protected override void Update()
	{
		Dologic(Time.deltaTime);
	}

	// 0x100d6c
	public virtual void Init()
	{
		IDLE_STATE = NPCState.Create(NPCStateType.Idle, this);
		RUN_STATE = NPCState.Create(NPCStateType.Run, this);
		INJURED_STATE = NPCState.Create(NPCStateType.Injured, this);
		DEAD_STATE = NPCState.Create(NPCStateType.Dead, this);
		FEAR_STATE = NPCState.Create(NPCStateType.Fear, this);
		npcState = IDLE_STATE;
	}

	// 0x100df0
	public virtual void Dologic(float deltaTime)
	{
		if (npcState != null)
		{
			npcState.DoStateLogic(deltaTime);
		}
		DetermineState();
		UpdateHpBar();
	}

	// 0x100e6c
	public virtual void DetermineState()
	{
	}

	// 0x100e98
	public override void OnDead(float damage, WeaponController weapon, ObjectController controller, Vector3 hit_point, Vector3 hit_normal)
	{
	}

	// 0x100f00
	public virtual void SetState(NPCState state)
	{
		if (npcState != null && npcState.GetStateType() != state.GetStateType())
		{
			npcState.OnExitState();
			npcState = state;
			state.OnEnterState();
		}
	}

	// 0x100f84
	public virtual bool FinishedInjuredCD()
	{
		return Time.time - injured_time >= GetComponent<Animation>()[ANI_INJURED].clip.length;
	}

	// 0x101038
	public void SetNpcData(NPCData data)
	{
		npc_data = data;
	}

	// 0x101074
	public virtual void SetPathCatchState(bool status)
	{
		if (nav_pather.GetCatchingState() != status)
		{
			nav_pather.Catching(status);
		}
	}

	// 0x1010e0
	public virtual string GetAnimationWithState(NPCState state)
	{
		return string.Empty;
	}

	// 0x101124
	public void UpdateHpBar()
	{
		if (is_hp_update)
		{
			hp_rect.Size = new Vector2(Mathf.Lerp(hp_ori_width, hp_target_width, (Time.time - last_hp_update_time) * hp_lerp_speed), hp_rect.Size.y);
			hp_rect.NeedUpdate = true;
			hp_bar.NeedUpdate = true;
			if (Time.time - last_hp_update_time >= hp_lerp_speed * 1f)
			{
				is_hp_update = false;
			}
		}
	}

	// 0x1012ec
	public void SetHpBar(float percent)
	{
		last_hp_update_time = Time.time;
		is_hp_update = true;
		hp_target_width = hp_width * percent;
		hp_ori_width = hp_rect.Size.x;
	}

	// 0x101394
	public void Recover(float hp)
	{
		npc_data.cur_hp += hp;
		npc_data.cur_hp = Mathf.Clamp(npc_data.cur_hp, 0f, npc_data.hp_capacity);
		SetHpBar(npc_data.cur_hp / npc_data.hp_capacity);
	}
}
