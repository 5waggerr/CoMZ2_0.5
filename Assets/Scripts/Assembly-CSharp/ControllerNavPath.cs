using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public class ControllerNavPath : MonoBehaviour
{
	public Transform target;

	protected NavMeshAgent nav_agent;

	protected float repath_interval;

	// 0xc5f2c
	public float drop_speed = 2f;

	public float jump_height = 2f;

	public bool just_rush_to;

	// 0xc5f90, 0x16f894
	[DebuggerHidden]
	private IEnumerator Start()
	{
		nav_agent = GetComponent<NavMeshAgent>();
		nav_agent.updatePosition = false;
		nav_agent.updateRotation = false;
		nav_agent.autoTraverseOffMeshLink = false;
		if (EnsureAgentOnNavMesh())
		{
			nav_agent.isStopped = true;
			nav_agent.nextPosition = base.transform.position;
		}
		while (Application.isPlaying)
		{
			yield return StartCoroutine(LocomotionJumpLogic());
		}
	}

	// 0xc5fd8
	private void Update()
	{
		repath_interval += Time.deltaTime;
		if (repath_interval >= 0.25f)
		{
			if (target != null && !just_rush_to && EnsureAgentOnNavMesh())
			{
				if (!nav_agent.updatePosition)
				{
					nav_agent.isStopped = true;
					nav_agent.nextPosition = base.transform.position;
				}
				nav_agent.SetDestination(target.position);
			}
			repath_interval = 0f;
		}
	}

	private bool EnsureAgentOnNavMesh()
	{
		if (nav_agent == null || !nav_agent.enabled)
		{
			return false;
		}
		if (nav_agent.isOnNavMesh)
		{
			return true;
		}
		NavMeshHit hit;
		if (NavMesh.SamplePosition(base.transform.position, out hit, 5f, NavMesh.AllAreas))
		{
			return nav_agent.Warp(hit.position) && nav_agent.isOnNavMesh;
		}
		return false;
	}

	// 0xc60dc, 0x16fae8
	[DebuggerHidden]
	private IEnumerator LocomotionJumpLogic()
	{
		if (!IsOnOffMeshLink() || !nav_agent.updatePosition)
		{
			yield break;
		}
		nav_agent.isStopped = true;
		Vector3 linkEnd = nav_agent.currentOffMeshLinkData.endPos;
		Vector3 linkStart = nav_agent.currentOffMeshLinkData.startPos;
		Vector3 posStart = base.transform.position;
		float t = 0f;
		while (Mathf.Abs(base.transform.position.y - linkEnd.y) > 0.3f)
		{
			t += Time.deltaTime;
			Vector3 newPos = Vector3.Lerp(posStart, linkEnd, t);
			newPos.y += jump_height * Mathf.Sin(3.14159f * t);
			base.transform.position = newPos;
			yield return 1;
		}
		base.transform.position = linkEnd;
		if (nav_agent != null && nav_agent.enabled && nav_agent.isOnNavMesh)
		{
			nav_agent.CompleteOffMeshLink();
			nav_agent.nextPosition = base.transform.position;
			nav_agent.isStopped = !nav_agent.updatePosition;
		}
	}

	// 0xc6124
	public bool IsOnOffMeshLink()
	{
		return target != null && nav_agent != null && nav_agent.enabled && nav_agent.isOnNavMesh && nav_agent.isOnOffMeshLink;
	}

	// 0xc6184
	public void Catching(bool status)
	{
		if (nav_agent != null && nav_agent.enabled)
		{
			if (status)
			{
				if (EnsureAgentOnNavMesh())
				{
					nav_agent.nextPosition = base.transform.position;
					nav_agent.isStopped = false;
				}
			}
			else if (nav_agent.isOnNavMesh)
			{
				nav_agent.isStopped = true;
				nav_agent.velocity = Vector3.zero;
				nav_agent.nextPosition = base.transform.position;
			}
		}
		nav_agent.updatePosition = status;
		nav_agent.updateRotation = status;
	}

	// 0xc61e4
	public bool GetCatchingState()
	{
		return nav_agent.updatePosition;
	}

	// 0xc6224
	public void SetTarget(Transform trans)
	{
		target = trans;
		if (trans != null && EnsureAgentOnNavMesh())
		{
			if (!nav_agent.updatePosition)
			{
				nav_agent.isStopped = true;
				nav_agent.nextPosition = base.transform.position;
			}
			nav_agent.SetDestination(target.position);
		}
	}

	// 0xc62a4
	public void SetTargetPosition(Vector3 pos)
	{
		if (EnsureAgentOnNavMesh())
		{
			if (!nav_agent.updatePosition)
			{
				nav_agent.isStopped = true;
				nav_agent.nextPosition = base.transform.position;
			}
			nav_agent.SetDestination(pos);
		}
	}

	// 0xc62fc
	public void SetSpeed(float speed)
	{
		nav_agent.speed = speed;
	}

	// 0xc6354
	public void StopNavMeshAgent()
	{
		nav_agent.enabled = false;
	}

	// 0xc6398
	public void PlayNavMeshAgent()
	{
		nav_agent.enabled = true;
	}
}
