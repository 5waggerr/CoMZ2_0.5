using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
	// 0xfca24
	public List<GameObject> objects = new List<GameObject>();

	protected List<float> createdTime = new List<float>();

	protected float life = 1f;

	// 0xfcad0
	private void Update()
	{
		AutoDestruct();
	}

	// 0xfcb04
	public void Init(string poolName, GameObject prefab, int initNum, float life)
	{
		this.life = life;
		gameObject.name = poolName;
		for (int i = 0; i < initNum; i++)
		{
			GameObject gameObject2 = Object.Instantiate(prefab) as GameObject;
			objects.Add(gameObject2);
			createdTime.Add(0f);
			gameObject2.transform.parent = transform;
			if (gameObject2.GetComponent<PoolItem>() != null)
			{
				gameObject2.GetComponent<PoolItem>().OnItemCreate();
			}
			gameObject2.SetActive(false);
		}
	}

	// 0xfccb0
	public GameObject CreateObject()
	{
		for (int i = 0; i < objects.Count; i++)
		{
			if (!objects[i].activeInHierarchy)
			{
				if (objects[i].GetComponent<PoolItem>() != null)
				{
					objects[i].GetComponent<PoolItem>().OnItemActive();
				}
				objects[i].SetActive(true);
				createdTime[i] = Time.time;
				return objects[i];
			}
		}
		GameObject gameObject = Object.Instantiate(objects[0]) as GameObject;
		objects.Add(gameObject);
		createdTime.Add(Time.time);
		gameObject.transform.parent = transform;
		if (gameObject.GetComponent<PoolItem>() != null)
		{
			gameObject.GetComponent<PoolItem>().OnItemActive();
		}
		gameObject.SetActive(true);
		return gameObject;
	}

	// 0xfcf54
	public GameObject CreateObject(Vector3 position, Quaternion rotation)
	{
		for (int i = 0; i < objects.Count; i++)
		{
			if (!objects[i].activeInHierarchy)
			{
				objects[i].transform.position = position;
				objects[i].transform.rotation = rotation;
				objects[i].SetActive(true);
				if (objects[i].GetComponent<PoolItem>() != null)
				{
					objects[i].GetComponent<PoolItem>().OnItemActive();
				}
				createdTime[i] = Time.time;
				return objects[i];
			}
		}
		GameObject gameObject = Object.Instantiate(objects[0]) as GameObject;
		objects.Add(gameObject);
		createdTime.Add(Time.time);
		gameObject.SetActive(true);
		gameObject.transform.parent = transform;
		gameObject.transform.position = position;
		gameObject.transform.rotation = rotation;
		if (gameObject.GetComponent<PoolItem>() != null)
		{
			gameObject.GetComponent<PoolItem>().OnItemActive();
		}
		return gameObject;
	}

	// 0xfd2fc
	public GameObject CreateObject(Vector3 position, Vector3 lookAtRotation)
	{
		for (int i = 0; i < objects.Count; i++)
		{
			if (!objects[i].activeInHierarchy)
			{
				if (objects[i].GetComponent<PoolItem>() != null)
				{
					objects[i].GetComponent<PoolItem>().OnItemActive();
				}
				objects[i].SetActive(true);
				objects[i].transform.position = position;
				objects[i].transform.rotation = Quaternion.LookRotation(lookAtRotation);
				createdTime[i] = Time.time;
				return objects[i];
			}
		}
		GameObject gameObject = Object.Instantiate(objects[0]) as GameObject;
		objects.Add(gameObject);
		createdTime.Add(Time.time);
		gameObject.transform.parent = transform;
		gameObject.transform.position = position;
		gameObject.transform.rotation = Quaternion.LookRotation(lookAtRotation);
		if (gameObject.GetComponent<PoolItem>() != null)
		{
			gameObject.GetComponent<PoolItem>().OnItemActive();
		}
		gameObject.SetActive(true);
		return gameObject;
	}

	// 0xfd6d4
	public void AutoDestruct()
	{
		for (int i = 0; i < objects.Count; i++)
		{
			if (objects[i].activeInHierarchy && life > 0f && Time.time - createdTime[i] > life)
			{
				if (objects[i].GetComponent<PoolItem>() != null)
				{
					objects[i].GetComponent<PoolItem>().OnItemDeactive();
				}
				objects[i].SetActive(false);
			}
		}
	}

	// 0xfd868
	public void AutoDestructAll()
	{
		for (int i = 0; i < objects.Count; i++)
		{
			if (objects[i].activeInHierarchy)
			{
				if (objects[i].GetComponent<PoolItem>() != null)
				{
					objects[i].GetComponent<PoolItem>().OnItemDeactive();
				}
				objects[i].SetActive(false);
			}
		}
	}

	// 0xfd980
	public GameObject DeleteObject(GameObject obj)
	{
		if (obj.GetComponent<PoolItem>() != null)
		{
			obj.GetComponent<PoolItem>().OnItemDeactive();
		}
		obj.SetActive(false);
		return obj;
	}
}
