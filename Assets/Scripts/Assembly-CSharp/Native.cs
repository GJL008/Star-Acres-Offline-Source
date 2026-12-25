using System;
using System.IO;
using UnityEngine;

public static class Native
{
	public enum ErrorCode
	{
		SUCCESS = 1,
		CANT_USE = -1,
		NOT_INSTALL = -10000
	}

	[Flags]
	public enum InjusticeKind : uint
	{
		MASK_NONE = 0u,
		MASK_ROOTED = 0x80000000u,
		MASK_JAILBROKEN = 0x40000000u,
		MASK_ON_BLUESTACKS = 0x20000000u,
		MASK_HAS_SUPERUSER = 1u,
		MASK_HAS_DEVICEFAKER = 2u,
		MASK_HAS_MEMSPECTOR = 4u,
		MASK_HAS_GAMECIH = 8u
	}

	private static string versionName = "1.0.0";

	public static void ShowIndicator()
	{
		if (Property.release)
		{
		}
	}

	public static void HideIndicator()
	{
		if (Property.release)
		{
		}
	}

	public static bool RequestPurchase(string productName, string productId, string currentUrl)
	{
		if (!Property.release)
		{
			return false;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".InAppBillingHelper");
		androidJavaClass.CallStatic("requestMarket", productName, productId, currentUrl);
		return true;
	}

	public static void ShowMessage(string title, string message, string positiveButtonCaption)
	{
		if (Property.release)
		{
		}
	}

	public static void TrackPageView(string page)
	{
		if (Property.release && Property.analytics)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AnalyticsHelper");
			androidJavaClass.CallStatic("trackPageView", page);
		}
	}

	public static bool getScreenLockMode()
	{
		if (!Property.release)
		{
			return true;
		}
		bool result = true;
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		if (androidJavaClass != null)
		{
			string text = androidJavaClass.CallStatic<string>("getScreenLockMode", new object[0]);
			result = text.Equals("true");
		}
		return result;
	}

	public static void setScreenLockMode(bool flag)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("setScreenLockMode", (!flag) ? "false" : "true");
			}
		}
	}

	public static int getSoundResume()
	{
		if (!Property.release)
		{
			return 0;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		if (androidJavaClass != null)
		{
			return androidJavaClass.CallStatic<int>("getSoundResume", new object[0]);
		}
		return 0;
	}

	public static bool IsAdsRemoved()
	{
		if (!Property.release)
		{
			return true;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		if (androidJavaClass != null)
		{
			int num = androidJavaClass.CallStatic<int>("isAdsRemoved", new object[0]);
			return num == 1;
		}
		return false;
	}

	public static void SetShopMenuButton(bool flag)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			androidJavaClass.CallStatic("setShopMode", flag);
		}
	}

	public static void applicationQuit()
	{
		if (SaveDataManager.GetLoadFinishFlag())
		{
			GameController.SaveAll();
		}
		Application.Quit();
	}

	public static void agecheck()
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			androidJavaClass.CallStatic("agecheck");
		}
	}

	public static void ProcessKillCommit()
	{
		Application.Quit();
	}

	public static bool CheckReferrerSendToAppBrowser()
	{
		if (!Property.release)
		{
			return false;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		return androidJavaClass.CallStatic<bool>("CheckReferrerSendToAppBrowser", new object[0]);
	}

	public static void BootBrowser(string url)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			androidJavaClass.CallStatic("BootBrowserIntent", url);
		}
	}

	public static void RestorePurchasedItem(bool showErrorDialog)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".InAppBillingHelper");
			androidJavaClass.CallStatic("restorePurchasedItem", showErrorDialog);
		}
	}

	public static void OpenURL(string url)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("OpenURL", url);
			}
		}
	}

	public static bool checkInstallPackage(string pacakg_name)
	{
		if (!Property.release)
		{
			return false;
		}
		int num = 0;
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		if (androidJavaClass != null)
		{
			num = androidJavaClass.CallStatic<int>("checkInstallPackage", new object[1] { pacakg_name });
		}
		return num == 1;
	}

	public static InjusticeKind checkRootedDevice()
	{
		if (!Property.release)
		{
			return InjusticeKind.MASK_NONE;
		}
		InjusticeKind result = InjusticeKind.MASK_NONE;
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".CheatAppsChecker");
		if (androidJavaClass != null)
		{
			result = (InjusticeKind)androidJavaClass.CallStatic<int>("checkRooted", new object[0]);
		}
		return result;
	}

	public static void CancelAllNotification()
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("jp.colopl.unity.LocalNotificationPlugin");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("CancelAll");
			}
			else
			{
				Debug.Log("not to be found:jp.colopl.unity.LocalNotificationPlugin");
			}
		}
	}

	public static void RegisterNotification(int id, string title, string body, int afterSeconds)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("jp.colopl.unity.LocalNotificationPlugin");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("Register", id, title, body, afterSeconds);
			}
			else
			{
				Debug.Log("not to be found:jp.colopl.unity.LocalNotificationPlugin");
			}
		}
	}

	public static void goReview()
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("goReview");
			}
		}
	}

	public static UserFromAttributeData GetInstallReferrer()
	{
		if (!Property.release)
		{
			UserFromAttributeData userFromAttributeData = new UserFromAttributeData();
			userFromAttributeData.fromAffiliate = string.Empty;
			userFromAttributeData.fromCode = string.Empty;
			userFromAttributeData.fromParam = string.Empty;
			return userFromAttributeData;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		UserFromAttributeData userFromAttributeData2 = new UserFromAttributeData();
		string text = androidJavaClass.CallStatic<string>("GetInstallReferrerAtInstall", new object[0]);
		Debug.Log("Selected Referrer:" + text);
		if (text.Contains("&"))
		{
			string[] array = text.Split('&');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (!text2.Contains("="))
				{
					continue;
				}
				Debug.LogError(text2);
				string[] array3 = text2.Split('=');
				if (array3.Length == 2)
				{
					if (array3[0] == "a")
					{
						userFromAttributeData2.fromAffiliate = array3[1];
					}
					if (array3[0] == "p")
					{
						userFromAttributeData2.fromParam = array3[1];
					}
					if (array3[0] == "c")
					{
						userFromAttributeData2.fromCode = array3[1];
					}
				}
			}
		}
		return userFromAttributeData2;
	}

	public static void CopyText(string text)
	{
		if (Property.release)
		{
			Debug.Log("COPY:" + text);
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("copyToClipboard", text);
			}
			else
			{
				Debug.Log("not to be found:AppHelper");
			}
		}
	}

	public static string PasteText()
	{
		if (!Property.release)
		{
			return string.Empty;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		string empty = string.Empty;
		if (androidJavaClass != null)
		{
			return androidJavaClass.CallStatic<string>("pasteFromClipboard", new object[0]);
		}
		Debug.Log("not to be found:AppHelper");
		return string.Empty;
	}

	public static bool PublishInstallToFacebook()
	{
		bool result = false;
		if (!Property.release)
		{
			return false;
		}
		return result;
	}

	public static void PostLine(string message, Action action = null)
	{
		string pacakg_name = "jp.naver.line.android";
		if (checkInstallPackage(pacakg_name))
		{
			string format = "line://msg/text/{0}";
			string url = string.Format(format, Uri.EscapeDataString(message));
			OpenURL(url);
		}
	}

	public static void PostWhatsApp(string message, Action action = null)
	{
		string pacakg_name = "com.whatsapp";
		if (checkInstallPackage(pacakg_name))
		{
			OpenWhatsAppURL(message);
		}
	}

	private static void OpenWhatsAppURL(string url)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("OpenWhatsAppURL", url);
			}
		}
	}

	public static void OpenMail(string Title, string ShowText, string Address)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("OpenMail", Title, ShowText, Address);
			}
			else
			{
				Debug.Log("not to be found:AppHelper");
			}
		}
	}

	public static void PostTwitter(string message, Action action = null)
	{
		action?.Invoke();
	}

	public static void openLocationSettings()
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("openLocationSettings");
			}
		}
	}

	public static void googlePlusLogin()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		if (androidJavaClass != null)
		{
			androidJavaClass.CallStatic("googlePlayGamesPluginSignin");
		}
	}

	public static void googlePlusConnect()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		if (androidJavaClass != null)
		{
			androidJavaClass.CallStatic("googlePlayGamesPluginConnect");
		}
	}

	public static void googlePlusShowAchievement()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		if (androidJavaClass != null)
		{
			androidJavaClass.CallStatic("googlePlayGamesPluginShowAchievementsList");
		}
	}

	public static void postFacebook(string link_url, string name, string description, string caption, string picture_url)
	{
		if (Property.release)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
			if (androidJavaClass != null)
			{
				androidJavaClass.CallStatic("postFacebookWall", link_url, name, description, caption, picture_url);
			}
		}
	}

	public static void SetImage(byte[] bytedata)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		if (androidJavaClass != null)
		{
			androidJavaClass.CallStatic("SetImage", bytedata);
		}
	}

	public static string getVersion()
	{
		try
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".NetworkHelper");
			if (androidJavaClass != null)
			{
				versionName = androidJavaClass.CallStatic<string>("getVersionName", new object[0]);
			}
		}
		catch (Exception)
		{
		}
		return versionName;
	}

	public static bool FileExists(string path)
	{
		return File.Exists(path);
	}

	public static ErrorCode ShareTwitter(string msg, byte[] img)
	{
		if (!Property.release)
		{
			return ErrorCode.CANT_USE;
		}
		if (!checkInstallPackage("com.twitter.android"))
		{
			return ErrorCode.NOT_INSTALL;
		}
		string text = Convert.ToBase64String(img);
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Property.BundleIdentifier + ".AppHelper");
		if (androidJavaClass != null)
		{
			androidJavaClass.CallStatic("shareTwitter", msg, text);
		}
		return ErrorCode.SUCCESS;
	}
}
