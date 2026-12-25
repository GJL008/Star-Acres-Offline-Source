#if UNITY_IOS
using System;
using System.Runtime.InteropServices;

public class IOSMisc
{
	[DllImport("__Internal")]
	public static extern IntPtr GetDK();

	[DllImport("__Internal")]
	public static extern IntPtr GetDI();
}

#endif
