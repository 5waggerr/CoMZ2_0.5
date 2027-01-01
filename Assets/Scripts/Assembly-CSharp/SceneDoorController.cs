using UnityEngine;

public class SceneDoorController : MonoBehaviour
{
	public enum DoorState
	{
		None = 0,
		Rise = 1,
		Drop = 2
	}

	// 0x10cb8c
	public float door_speed = 3f;

	protected GameObject trap_door;

	protected DoorState door_state;

	public EnemyRailController enemy_rail;

	// 0x10cbd8
	private void Start()
	{
		if (trap_door == null)
		{
			trap_door = base.transform.Find("railing").gameObject;
		}
	}

	// 0x10cc50
	private void Update()
	{
		if (door_state == DoorState.Rise)
		{
			trap_door.transform.localPosition += Vector3.up * Time.deltaTime * door_speed;
			if (trap_door.transform.localPosition.y >= 4f)
			{
				trap_door.transform.localPosition = new Vector3(0f, 4f, 0f);
				door_state = DoorState.None;
			}
		}
		else if (door_state == DoorState.Drop)
		{
			trap_door.transform.localPosition -= Vector3.up * Time.deltaTime * door_speed;
			if (trap_door.transform.localPosition.y <= 0f)
			{
				trap_door.transform.localPosition = new Vector3(0f, 0f, 0f);
				door_state = DoorState.None;
			}
		}
	}

	// 0x10d070
	public void RiseDoor()
	{
		door_state = DoorState.Rise;
		enemy_rail.ReleaseRailEnemys();
	}

	// 0x10d0b8
	public void DropDoor()
	{
		door_state = DoorState.Drop;
		enemy_rail.rail_triger = true;
	}
}
