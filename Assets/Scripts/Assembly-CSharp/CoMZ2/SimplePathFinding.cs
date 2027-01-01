using System.Collections.Generic;
using UnityEngine;

namespace CoMZ2
{
	public class SimplePathFinding
	{
		protected WayPointScript currentWayPoint;

		// 0xfdb08
		protected Stack<WayPointScript> openStack = new Stack<WayPointScript>();

		protected Stack<WayPointScript> closeStack = new Stack<WayPointScript>();

		protected Stack<Transform> path;

		protected GameObject[] points;

		// 0xfdb74
		public void InitPath(GameObject[] scene_points)
		{
			points = scene_points;
		}

		// 0xfdbb0
		public Stack<Transform> FindPath(Vector3 enemyPos, Vector3 playerPos)
		{
			float num = 99999f;
			float num2 = 99999f;
			WayPointScript wayPointScript = null;
			WayPointScript wayPointScript2 = null;
			foreach (GameObject gameObject in points)
			{
				WayPointScript component = gameObject.GetComponent<WayPointScript>();
				component.parent = null;
				float magnitude = (component.transform.position - enemyPos).magnitude;
				if (magnitude < num)
				{
					Ray ray = new Ray(enemyPos, component.transform.position - enemyPos);
					RaycastHit hitInfo;
					if (!Physics.Raycast(ray, out hitInfo, magnitude, (1 << PhysicsLayer.WALL) | (1 << PhysicsLayer.TRANSPARENT_WALL) | (1 << PhysicsLayer.FLOOR) | (1 << PhysicsLayer.WALL_METAL) | (1 << PhysicsLayer.WALL_WOOD)))
					{
						num = magnitude;
						wayPointScript = component;
					}
				}
			}
			foreach (GameObject gameObject2 in points)
			{
				WayPointScript component2 = gameObject2.GetComponent<WayPointScript>();
				component2.parent = null;
				float magnitude2 = (component2.transform.position - playerPos).magnitude;
				if (magnitude2 < num2)
				{
					wayPointScript2 = component2;
					num2 = magnitude2;
				}
			}
			if (wayPointScript != null && wayPointScript2 != null)
			{
				path = SearchPath(wayPointScript, wayPointScript2);
			}
			if (wayPointScript2 == null)
			{
				Debug.Log("to null");
			}
			return path;
		}

		// 0xfe0d4
		public Transform GetNextWayPoint(Vector3 enemyPos, Vector3 playerPos)
		{
			if (path == null || path.Count <= 0)
			{
				path = FindPath(enemyPos, playerPos);
				if (path == null || path.Count <= 0)
				{
					return null;
				}
				return path.Peek();
			}
			return path.Peek();
		}

		// 0xfe1c4
		public void PopNode()
		{
			if (path != null && path.Count > 0)
			{
				path.Pop();
			}
		}

		// 0xfe224
		public bool HavePath()
		{
			if (path == null || path.Count <= 0)
			{
				return false;
			}
			return true;
		}

		// 0xfe288
		public void ClearPath()
		{
			if (path != null)
			{
				path.Clear();
			}
		}

		// 0xfe2d8
		public Stack<Transform> SearchPath(WayPointScript from, WayPointScript to)
		{
			Stack<Transform> stack = new Stack<Transform>();
			if (from == to)
			{
				stack.Push(to.transform);
			}
			else
			{
				openStack.Push(from);
				while (openStack.Count > 0)
				{
					if (openStack.Count > 100)
					{
						Debug.Log("Memeroy Explode! To many nodes in open stack..");
						Debug.Break();
						break;
					}
					WayPointScript wayPointScript = openStack.Pop();
					closeStack.Push(wayPointScript);
					foreach (WayPointScript wayPointScript2 in wayPointScript.nodes)
					{
						if (wayPointScript2 == to)
						{
							wayPointScript2.parent = wayPointScript;
							break;
						}
						if (!openStack.Contains(wayPointScript2) && !closeStack.Contains(wayPointScript2))
						{
							wayPointScript2.parent = wayPointScript;
							openStack.Push(wayPointScript2);
						}
					}
				}
				openStack.Clear();
				closeStack.Clear();
				WayPointScript wayPointScript3 = to;
				stack.Push(to.transform);
				while (wayPointScript3.parent != null)
				{
					wayPointScript3 = wayPointScript3.parent;
					if (stack.Count > 30)
					{
						Debug.Log("Memeroy Explode! Parent Forever..");
						Debug.Break();
						return stack;
					}
					stack.Push(wayPointScript3.transform);
				}
			}
			return stack;
		}
	}
}
