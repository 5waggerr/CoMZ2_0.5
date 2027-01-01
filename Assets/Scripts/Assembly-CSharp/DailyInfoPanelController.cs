using System;
using UnityEngine;

public class DailyInfoPanelController : UIPanelController
{
	public TUILabel mission_title;

	public TUIButtonClick ok_button;

	public TUIButtonClick cancel_button;

	private double total_cd_second;

	private double last_total_cd_second;

	private bool update_time_show;

	// 0x111c08
	public void OnConnect()
	{
		ok_button.gameObject.SetActive(false);
		cancel_button.gameObject.SetActive(false);
		mission_title.Text = "CONNECTING...";
	}

	// 0x111c94
	public void OnConnectFinish()
	{
		ok_button.gameObject.SetActive(false);
		cancel_button.gameObject.SetActive(false);
		update_time_show = true;
		double totalSeconds = (GameData.Instance.next_cd_date - GameData.Instance.last_checked_date_now).TotalSeconds;
		total_cd_second = totalSeconds;
		last_total_cd_second = totalSeconds;
		mission_title.Text = TimeSpan.FromSeconds(total_cd_second).ToString();
	}

	// 0x111e1c
	public void OnConnectError()
	{
		ok_button.gameObject.SetActive(false);
		cancel_button.gameObject.SetActive(false);
		mission_title.Text = "CONNECTING FAILED";
	}

	// 0x111ea8
	private void Update()
	{
		if (update_time_show)
		{
			total_cd_second -= Time.deltaTime;
			if (last_total_cd_second - total_cd_second >= 1.0)
			{
				last_total_cd_second = total_cd_second;
				mission_title.Text = TimeSpan.FromSeconds((int)total_cd_second).ToString();
			}
		}
	}

	// 0x111f94
	public override void Show()
	{
		base.Show();
		update_time_show = false;
	}

	// 0x111fd4
	public override void Hide()
	{
		base.Hide();
		update_time_show = false;
	}
}
