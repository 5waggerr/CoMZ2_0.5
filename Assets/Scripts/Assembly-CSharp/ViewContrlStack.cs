using System.Collections;

public class ViewContrlStack
{
	private int m_top = -1;

	public ArrayList m_data;

	public int Count
	{
		// 0x15000c
		get
		{
			return m_data.Count;
		}
	}

	// 0x14ff9c
	public ViewContrlStack()
	{
		m_top = -1;
		m_data = new ArrayList();
	}

	// 0x150050
	public void Push(object item)
	{
		m_data.Add(item);
		m_top++;
	}

	// 0x1500a4
	public object Pop()
	{
		object result = m_data[m_top];
		m_data.RemoveAt(m_top);
		m_top--;
		return result;
	}

	// 0x150114
	public void Clear()
	{
		m_data.Clear();
		m_top = -1;
	}

	// 0x150164
	public object Peek()
	{
		return m_data[m_top];
	}
}
