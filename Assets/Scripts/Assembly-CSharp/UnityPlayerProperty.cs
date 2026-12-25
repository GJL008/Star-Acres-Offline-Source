public static class UnityPlayerProperty
{
	public const string VERSION_UNKNOWN = "0.0.0";

	public const string VERSION_4_5 = "4.5.0";

	public const string VERSION_5_0 = "5.0.0";

	public const string TARGET_UNKNOWN = "";

	public const string TARGET_ANDROID = "android";

	public const string TARGET_IOS = "ios";

	public static string GetUnityVersion()
	{
		return "5.0.0";
	}

	public static string GetBuildTarget()
	{
		return "android";
	}

	public static bool IsUnityBeyond5()
	{
		return GetUnityVersion() == "5.0.0";
	}

	public static bool IsBuildTargetAndroid()
	{
		return GetBuildTarget() == "android";
	}
}
