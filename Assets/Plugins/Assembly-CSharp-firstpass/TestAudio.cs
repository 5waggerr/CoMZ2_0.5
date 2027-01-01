using UnityEngine;

public class TestAudio : MonoBehaviour
{
	public GameObject[] testObjs;

	private GameObject[] m_testObjs;

	// 0x11df4
	private void Start()
	{
		m_testObjs = new GameObject[testObjs.Length];
		for (int i = 0; i < testObjs.Length; i++)
		{
			m_testObjs[i] = Object.Instantiate(testObjs[i]) as GameObject;
			m_testObjs[i].transform.parent = base.transform;
			m_testObjs[i].transform.localPosition = Vector3.zero;
		}
	}

	// 0x11f90
	private void Update()
	{
		if (Input.GetMouseButtonUp(0))
		{
			for (int i = 0; i < m_testObjs.Length; i++)
			{
				ITAudioEvent component = m_testObjs[i].GetComponent<ITAudioEvent>();
				if (component != null)
				{
					component.Trigger();
				}
			}
		}
	}
}
