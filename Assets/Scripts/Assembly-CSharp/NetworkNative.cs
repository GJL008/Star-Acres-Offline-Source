using UnityEngine;

public class NetworkNative
{
	public class GoogleAccount
	{
		public string key;

		public string name;
	}

	public const string UNIQUEDEVICE_NUM = "e87e03526ab";

	public static GoogleAccount[] getGoogleAccounts()
	{
		if (!Property.release)
		{
			GoogleAccount googleAccount = new GoogleAccount();
			return new GoogleAccount[1] { googleAccount };
		}
		return null;
	}

	public static string getUniqueDeviceId()
	{
		if (!Property.release)
		{
			return "TestDevice";
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".NetworkHelper");
		return androidJavaClass.CallStatic<string>("getUniqueId", new object[1] { "e87e03526ab" });
	}

	public static void setHost()
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".NetworkHelper");
			androidJavaClass.CallStatic("setHost", HTTP.CreateHost(false));
		}
	}

	public static void setSidToken(string token)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".NetworkHelper");
			androidJavaClass.CallStatic("setSidToken", token);
		}
	}

	public static bool createRegistrationId()
	{
		Debug.Log("Request Push Notification Token.");
		if (!Property.release)
		{
			return false;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("jp.colopl.gcm.RegistrarHelper");
		int num = androidJavaClass.CallStatic<int>("CreateRegistrationId", new object[0]);
		return (num != 1) ? true : false;
	}

	public static int getNativeVersionCode()
	{
		if (!Property.release)
		{
			return 1;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".NetworkHelper");
		return androidJavaClass.CallStatic<int>("getVersionCode", new object[0]);
	}

	public static string getNativeVersionName()
	{
		if (!Property.release)
		{
			return string.Empty;
		}
		return string.Empty;
	}

	public static string getUserAgent()
	{
		if (!Property.release)
		{
			return string.Empty;
		}
		return string.Empty;
	}
}
