using UnityEngine;

public class TestAudio : MonoBehaviour
{
	public GameObject[] testObjs;

	private GameObject[] m_testObjs;

	// 0x16cdcc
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

	// 0x16cf68
	private void Update()
	{
		if (!Input.GetMouseButtonUp(0))
		{
			return;
		}
		for (int i = 0; i < m_testObjs.Length; i++)
		{
			ITAudioEvent iTAudioEvent = (ITAudioEvent)m_testObjs[i].GetComponent(typeof(ITAudioEvent));
			if (iTAudioEvent != null)
			{
				iTAudioEvent.Trigger();
			}
		}
	}
}
