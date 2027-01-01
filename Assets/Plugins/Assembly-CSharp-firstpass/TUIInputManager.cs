using UnityEngine;

public class TUIInputManager
{
	// 0x2f7c8
	private static int m_lastFrameCount = -1;

	// 0x2f804
	public static TUIInput[] GetInput()
	{
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
		if (Time.frameCount != m_lastFrameCount)
		{
			TUIInputManageriOS.UpdateInput();
		}
		m_lastFrameCount = Time.frameCount;
		return TUIInputManageriOS.GetInput();
#else
		if (Time.frameCount != m_lastFrameCount)
		{
			TUIInputManagerWindows.UpdateInput();
		}
		m_lastFrameCount = Time.frameCount;
		return TUIInputManagerWindows.GetInput();
#endif
	}
}
