using System.Collections.Generic;
using UnityEngine;

internal class PlayParticleEffect : MonoBehaviour
{
	// 0x103404
	public float m_time = 10f;

	private float m_play_time;

	private List<GameObject> m_emits = new List<GameObject>();

	// 0x103480
	private void Start()
	{
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			GameObject gameObject = Object.Instantiate(componentsInChildren[i].gameObject) as GameObject;
			ParticleSystem.EmissionModule emission = gameObject.GetComponent<ParticleSystem>().emission;
			emission.enabled = false;
			m_emits.Add(gameObject);
		}
	}

	// 0x10359c
	private void Update()
	{
		m_play_time += Time.deltaTime;
		if (m_play_time > m_time)
		{
			foreach (GameObject emit in m_emits)
			{
				GameObject gameObject = Object.Instantiate(emit) as GameObject;
				gameObject.transform.position = gameObject.transform.position + base.transform.position;
				gameObject.GetComponent<ParticleSystem>().Play();
			}
			m_play_time = 0f;
		}
	}
}
