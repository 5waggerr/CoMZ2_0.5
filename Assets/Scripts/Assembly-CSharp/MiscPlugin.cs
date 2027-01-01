using System;
using System.Runtime.InteropServices;
using System.Text;

public class MiscPlugin
{
#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern int MessgeBox1(string title, string message, string button);

	[DllImport("__Internal")]
	protected static extern int MessgeBox2(string title, string message, string button1, string button2);
#endif

    // 0xe64fc
    public static int ShowMessageBox1(string title, string message, string button)
    {
#if UNITY_IOS && !UNITY_EDITOR
		return MessgeBox1(title, message, button);
#else
        return 0;
#endif
    }

    // 0xe6540
    public static int ShowMessageBox2(string title, string message, string button1, string button2)
    {
#if UNITY_IOS && !UNITY_EDITOR
		return MessgeBox2(title, message, button1, button2);
#else
        return 0;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern void OSGetMAC([Out][MarshalAs(UnmanagedType.LPStr)] StringBuilder output);
#endif

    // 0xe658c
    public static string GetMacAddr()
    {
#if UNITY_IOS && !UNITY_EDITOR
		StringBuilder stringBuilder = new StringBuilder(256);
		OSGetMAC(stringBuilder);
		return stringBuilder.ToString();
#else
        return "00:00:00:00:00:00";
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern void ShowIndicator(int style, bool iPad, float r, float g, float b, float a);
#endif

    // 0xe65f0
    public static void ShowIndicatorSystem(int style, bool iPad, float r, float g, float b, float a)
    {
#if UNITY_IOS && !UNITY_EDITOR
		ShowIndicator(style, iPad, r, g, b, a);
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern void HideIndicator();

	[DllImport("__Internal")]
	protected static extern int GetIOSYearVal();
#endif

    // 0xe668c
    public static void HideIndicatorSystem()
    {
#if UNITY_IOS && !UNITY_EDITOR
		HideIndicator();
#endif
    }

    // 0xe66b4
    public static int GetIOSYear()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return GetIOSYearVal();
#else
        return DateTime.Now.Year;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern int GetIOSMonthVal();
#endif

    // 0xe66dc
    public static int GetIOSMonth()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return GetIOSMonthVal();
#else
        return DateTime.Now.Month;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern int GetIOSDayVal();
#endif

    // 0xe6704
    public static int GetIOSDay()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return GetIOSDayVal();
#else
        return DateTime.Now.Day;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern int GetIOSHourVal();
#endif

    // 0xe672c
    public static int GetIOSHour()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return GetIOSHourVal();
#else
        return DateTime.Now.Hour;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern int GetIOSMinVal();
#endif

    // 0xe6754
    public static int GetIOSMin()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return GetIOSMinVal();
#else
        return DateTime.Now.Minute;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern int GetIOSSecVal();
#endif

    // 0xe677c
    public static int GetIOSSec()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return GetIOSSecVal();
#else
        return DateTime.Now.Second;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern bool OSIsIAPCrack();
#endif

    // 0xe67a4
    public static bool IsIAPCrack()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return OSIsIAPCrack();
#else
        return false;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern bool OSIsJailbreak();
#endif

    // 0xe67cc
    public static bool IsJailbreak()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return OSIsJailbreak();
#else
        return false;
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	protected static extern int GetAcctiveTimes();
#endif

    // 0xe67f4
    public static int GetAppAcctiveTimes()
    {
#if UNITY_IOS && !UNITY_EDITOR
		return GetAcctiveTimes();
#else
        return 0;
#endif
    }

    // 0xe681c
    public static long GetSystemSecond()
    {
        DateTime utcNow = DateTime.UtcNow;
        return (long)new TimeSpan(utcNow.Ticks - new DateTime(1970, 1, 1, 0, 0, 0).Ticks).TotalSeconds;
    }
}