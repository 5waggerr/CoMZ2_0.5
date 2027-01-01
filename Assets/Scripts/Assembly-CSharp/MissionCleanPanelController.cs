using UnityEngine;

public class MissionCleanPanelController : UIPanelController
{
	public TUILabel mission_content;

	// 0x1106e0
	protected float mission_width = 86f;

	private float last_mission_update_time;

	private bool is_mission_update;

	private float mission_target_width;

	private float mission_ori_width;

	public float mission_lerp_speed = 2f;

	public TUIMeshSprite mission_bar;

	public TUIRect mission_rect;

	// 0x110744
	private void Start()
	{
	}

	// 0x110770
	private void Update()
	{
		UpdateMissionBar();
	}

	// 0x1107a4
	public void SetContent(string content)
	{
		if (mission_content != null)
		{
			mission_content.Text = content;
		}
	}

	// 0x110804
	private void UpdateMissionBar()
	{
		if (is_mission_update)
		{
			mission_rect.Size = new Vector2(Mathf.Lerp(mission_ori_width, mission_target_width, (Time.time - last_mission_update_time) * mission_lerp_speed), mission_rect.Size.y);
			mission_rect.NeedUpdate = true;
			mission_bar.NeedUpdate = true;
			if (Time.time - last_mission_update_time >= 1f / mission_lerp_speed)
			{
				is_mission_update = false;
			}
		}
	}

	// 0x1109cc
	public void SetMissionBar(float percent)
	{
		last_mission_update_time = Time.time;
		is_mission_update = true;
		mission_target_width = mission_width * percent;
		mission_ori_width = mission_rect.Size.x;
	}
}
