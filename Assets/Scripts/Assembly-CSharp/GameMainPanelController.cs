using System.Collections.Generic;
using UnityEngine;

public class GameMainPanelController : UIPanelController
{
	public TUIMeshSprite avatar_icon;

	public TUIMeshSprite Hp_bar;

	public TUIRect Hp_rect;

	public TUIMeshSprite Exp_bar;

	public TUIRect Exp_rect;

	public TUIMeshSprite Combo_bar;

	public TUIRect Combo_rect;

	// 0x10ebcc
	private List<TUIMeshSprite> combo_stars = new List<TUIMeshSprite>();

	private List<ParticleSystem> combo_stars_eff = new List<ParticleSystem>();

	public TUILabel bullet_label;

	public TUILabel level_label;

	public TUILabel combo_label;

	public TUIButtonClick add_bullet_button;

	public TUIButtonClick weapon_button;

	private TUIMeshSprite weapon_frame_n;

	private TUIMeshSprite weapon_frame_p;

	public TUIButtonClick secondary_weapon_button;

	private TUIMeshSprite secondary_weapon_frame_n;

	private TUIMeshSprite secondary_weapon_frame_p;

	protected float hp_width = 158f;

	private float last_hp_update_time;

	private bool is_hp_update;

	private float hp_target_width;

	private float hp_ori_width;

	public float hp_lerp_speed = 2f;

	protected float exp_width = 151f;

	private float last_exp_update_time;

	private bool is_exp_update;

	private float exp_target_width;

	private float exp_ori_width;

	public float exp_lerp_speed = 2f;

	protected float combo_width = 160f;

	private float last_combo_update_time;

	private bool is_combo_update;

	private float combo_target_width;

	private float combo_ori_width;

	public float combo_lerp_speed = 2f;

	public MissionCleanPanelController clean_panel;

	public MissionTimeAlivePanelController time_alive_panel;

	public MissionBossPanelController boss_panel;

	public MissionNpcResPanelController npc_res_panel;

	public MissionNpcConvoyPanelController npc_convoy_panel;

	private List<UIPanelController> panel_list = new List<UIPanelController>();

	// 0x10ed20
	private void Start()
	{
		if (weapon_button != null)
		{
			weapon_frame_n = weapon_button.transform.Find("button_n").GetComponent<TUIMeshSprite>();
			weapon_frame_p = weapon_button.transform.Find("button_p").GetComponent<TUIMeshSprite>();
		}
		if (secondary_weapon_button != null)
		{
			secondary_weapon_frame_n = secondary_weapon_button.transform.Find("button_n").GetComponent<TUIMeshSprite>();
			secondary_weapon_frame_p = secondary_weapon_button.transform.Find("button_p").GetComponent<TUIMeshSprite>();
		}
		if (Combo_bar != null)
		{
			TUIMeshSprite component = Combo_bar.transform.Find("star_1").GetComponent<TUIMeshSprite>();
			TUIMeshSprite component2 = Combo_bar.transform.Find("star_2").GetComponent<TUIMeshSprite>();
			TUIMeshSprite component3 = Combo_bar.transform.Find("star_3").GetComponent<TUIMeshSprite>();
			ParticleSystem component4 = component.transform.Find("star_eff").GetComponent<ParticleSystem>();
			ParticleSystem component5 = component2.transform.Find("star_eff").GetComponent<ParticleSystem>();
			ParticleSystem component6 = component3.transform.Find("star_eff").GetComponent<ParticleSystem>();
			combo_stars.Add(component);
			combo_stars.Add(component2);
			combo_stars.Add(component3);
			combo_stars_eff.Add(component4);
			combo_stars_eff.Add(component5);
			combo_stars_eff.Add(component6);
		}
		panel_list.Add(clean_panel);
		panel_list.Add(time_alive_panel);
		panel_list.Add(boss_panel);
		panel_list.Add(npc_res_panel);
		panel_list.Add(npc_convoy_panel);
	}

	// 0x10f148
	private void Update()
	{
		UpdateHpBar();
		UpdateExpBar();
		UpdateComboBar();
	}

	// 0x10f18c
	private void UpdateHpBar()
	{
		if (is_hp_update)
		{
			Hp_rect.Size = new Vector2(Mathf.Lerp(hp_ori_width, hp_target_width, (Time.time - last_hp_update_time) * hp_lerp_speed), Hp_rect.Size.y);
			Hp_rect.NeedUpdate = true;
			Hp_bar.NeedUpdate = true;
			if (Time.time - last_hp_update_time >= 1f / hp_lerp_speed)
			{
				is_hp_update = false;
			}
		}
	}

	// 0x10f354
	private void UpdateExpBar()
	{
		if (is_exp_update)
		{
			Exp_rect.Size = new Vector2(Mathf.Lerp(exp_ori_width, exp_target_width, (Time.time - last_exp_update_time) * exp_lerp_speed), Exp_rect.Size.y);
			Exp_rect.NeedUpdate = true;
			Exp_bar.NeedUpdate = true;
			if (Time.time - last_exp_update_time >= 1f / exp_lerp_speed)
			{
				is_exp_update = false;
			}
		}
	}

	// 0x10f51c
	private void UpdateComboBar()
	{
		if (is_combo_update)
		{
			Combo_rect.Size = new Vector2(combo_target_width, Combo_rect.Size.y);
			Combo_rect.NeedUpdate = true;
			Combo_bar.NeedUpdate = true;
			is_combo_update = false;
		}
	}

	// 0x10f62c
	public void UpdateBulletLabel(string content)
	{
		if (bullet_label != null)
		{
			bullet_label.Text = content;
		}
	}

	// 0x10f68c
	public void UpdateWeaponFrame(string frame)
	{
		if (weapon_frame_n != null)
		{
			weapon_frame_n.texture = frame;
		}
		if (weapon_frame_p != null)
		{
			weapon_frame_p.texture = frame;
		}
	}

	// 0x10f70c
	public void SetHpBar(float percent)
	{
		last_hp_update_time = Time.time;
		is_hp_update = true;
		hp_target_width = hp_width * percent;
		hp_ori_width = Hp_rect.Size.x;
	}

	// 0x10f7b4
	public void SetExpBar(float percent)
	{
		last_exp_update_time = Time.time;
		is_exp_update = true;
		exp_target_width = exp_width * percent;
		exp_ori_width = Exp_rect.Size.x;
	}

	// 0x10f85c
	public void SetComboBar(float percent)
	{
		last_combo_update_time = Time.time;
		is_combo_update = true;
		combo_target_width = combo_width * percent;
		combo_ori_width = Combo_rect.Size.x;
	}

	// 0x10f904
	public void SetLevelLabel(int level)
	{
		if (level_label != null)
		{
			level_label.Text = "lv " + level;
		}
	}

	// 0x10f9a8
	public void SetComboLabel(string combo)
	{
		if (combo_label != null)
		{
			combo_label.Text = "Combo:" + combo;
		}
	}

	// 0x10fa28
	public void HidePanels()
	{
		foreach (UIPanelController item in panel_list)
		{
			item.Hide();
		}
	}

	// 0x10fb6c
	public void ShowAddBulletButton(bool state)
	{
		add_bullet_button.Disable(!state);
	}

	// 0x10fbc4
	public void UpdateSecondaryWeaponFrame(string frame)
	{
		if (secondary_weapon_frame_n != null)
		{
			secondary_weapon_frame_n.texture = frame;
		}
		if (secondary_weapon_frame_p != null)
		{
			secondary_weapon_frame_p.texture = frame;
		}
	}

	// 0x10fc44
	public void SetComboBarStar(int star_count)
	{
		for (int i = 0; i < combo_stars.Count; i++)
		{
			if (i < star_count)
			{
				combo_stars[i].texture = "xx-2";
				if (i == star_count - 1)
				{
					combo_stars_eff[i].Play();
				}
			}
			else
			{
				combo_stars[i].texture = "xx-1";
			}
		}
	}

	// 0x10fd38
	public void SetIcon(string frame)
	{
		if (avatar_icon != null)
		{
			avatar_icon.texture = frame;
		}
	}
}
