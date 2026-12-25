using System;
using System.Collections.Generic;
using Nyanko;

public class NativeReceiver : Singleton<NativeReceiver>
{
	[Serializable]
	public class AchievementResult
	{
		public string achievementId;

		public int statusCode;

		public int percent;
	}

	public Action<bool> OnScreenShotShareSNS;

	protected override void Initialize()
	{
	}

	public void setGCMRegistrationId(string RegistrationId)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (Singleton<CookieManager>.I.MainToken != null)
		{
			string text = null;
			text = NetworkNative.getNativeVersionCode().ToString();
			dictionary["mainToken"] = Singleton<CookieManager>.I.MainToken;
			dictionary["clientVer"] = text;
			dictionary["deviceToken"] = RegistrationId;
			Singleton<HTTPRequest2>.I.RequestAPI("/pushnotification/device/post", dictionary, (NotificationDeviceModel notification) =>
			{
				Debug.Log(string.Empty);
				Debug.Log("PUSH DEVICE Token was registered:" + RegistrationId);
			});
		}
	}

	public void onAchievementUpdated(string resultJson)
	{
		Debug.Log("onAchievementUpdate. " + resultJson);
		AchievementResult achievementResult = Nyanko.JSONSerializer.Deserialize<AchievementResult>(resultJson);
		if (AchievementController.sInstance != null)
		{
			Debug.Log("Deserialized...");
			AchievementController.sInstance.OnReportAchievement(achievementResult.achievementId, achievementResult.statusCode, achievementResult.percent);
		}
	}

	public void onSignInFailed(string resultJson)
	{
		Singleton<GameService>.I.OnSignInFailed();
	}

	public void onSignInSucceeded(string resultJson)
	{
		Singleton<GameService>.I.OnSignInSucceeded();
	}

	public void OnScreenShotShare(bool success)
	{
		Debug.Log("SNS share isSuccess:" + success);
		if (OnScreenShotShareSNS != null)
		{
			OnScreenShotShareSNS(success);
			OnScreenShotShareSNS = null;
		}
	}

	public void ScreenShotShareSucceed(string success)
	{
		OnScreenShotShare("true" == success);
	}
}
