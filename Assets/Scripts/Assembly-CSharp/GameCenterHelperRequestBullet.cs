#if UNITY_IOS
using System;
using UnityEngine;

public class GameCenterHelperRequestBullet
{
	public string achievementID;

	public float progressCompleted;

	private Action<string, float> onSuccess;

	public GameCenterHelperRequestBullet(string _achievementID, float _progressCompleted, Action<string, float> _onSuccess)
	{
		achievementID = _achievementID;
		progressCompleted = _progressCompleted;
		onSuccess = _onSuccess;
	}

	public void StartRequest()
	{
		Debug.Log("Bullet::StartRequest ID:" + achievementID + " %:" + progressCompleted + " callback:" + (onSuccess == null));
		if (!Social.localUser.authenticated)
		{
			return;
		}
		if (!GameCenterHelper.Instance.IsAchievementComplete(achievementID))
		{
			Social.ReportProgress(achievementID, progressCompleted, (bool result) =>
			{
				Debug.Log("Social.ReportProgress " + result + " " + achievementID + " " + progressCompleted + " fCount:" + Time.frameCount);
				if (result)
				{
					GameCenterHelper.Instance.LoadAchievements();
				}
				else
				{
					Debug.Log("Failed to report progress.");
				}
				if (onSuccess != null)
				{
					onSuccess(achievementID, progressCompleted);
				}
			});
		}
		else
		{
			Debug.Log("Social.ReportProgress. Already completed. fCount:" + Time.frameCount);
			if (onSuccess != null)
			{
				onSuccess(achievementID, progressCompleted);
			}
		}
	}
}

#endif
