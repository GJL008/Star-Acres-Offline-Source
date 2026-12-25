#if UNITY_IOS
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.SocialPlatforms.GameCenter;

public class GameCenterHelper
{
	public IAchievement[] achievements;

	private static GameCenterHelper instance;

	private float m_DeltaTime;

	private Queue<GameCenterHelperRequestBullet> m_Queue = new Queue<GameCenterHelperRequestBullet>();

	public static GameCenterHelper Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new GameCenterHelper();
				instance.Init();
			}
			return instance;
		}
	}

	private void Init()
	{
	}

	public void Authenticate()
	{
		Social.localUser.Authenticate(ProcessAuthentication);
	}

	public bool IsUserAuthenticated()
	{
		if (Social.localUser.authenticated)
		{
			return true;
		}
		return false;
	}

	public void ShowAchievementUI()
	{
		if (IsUserAuthenticated())
		{
			Social.ShowAchievementsUI();
		}
		else
		{
			Authenticate();
		}
	}

	public void ShowLeaderboardUI()
	{
		if (IsUserAuthenticated())
		{
			Social.ShowLeaderboardUI();
		}
		else
		{
			Authenticate();
		}
	}

	public bool IsAchievementComplete(string achievementID)
	{
		if (achievements != null)
		{
			IAchievement[] array = achievements;
			foreach (IAchievement achievement in array)
			{
				if (achievement.id == achievementID && achievement.completed)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ReportAchievementProgress(string achievementID, float progressCompleted, Action<string, float> onSuccess)
	{
		Debug.Log("Enqueue " + achievementID + " " + progressCompleted + " " + (onSuccess == null) + " fCount:" + Time.frameCount);
		GameCenterHelperRequestBullet item = new GameCenterHelperRequestBullet(achievementID, progressCompleted, onSuccess);
		m_Queue.Enqueue(item);
	}

	public void RequestDequeue()
	{
		m_DeltaTime += Time.deltaTime;
		if (m_Queue != null && m_Queue.Count != 0 && m_DeltaTime > 0.5f)
		{
			m_DeltaTime = 0f;
			GameCenterHelperRequestBullet gameCenterHelperRequestBullet = m_Queue.Dequeue();
			if (gameCenterHelperRequestBullet != null)
			{
				Debug.Log("Request Dequeue. ID:" + gameCenterHelperRequestBullet.achievementID + " Percent:" + gameCenterHelperRequestBullet.progressCompleted + " fCount:" + Time.frameCount + " DeltaTime:" + m_DeltaTime);
				gameCenterHelperRequestBullet.StartRequest();
			}
		}
	}

	public void ResetAchievements()
	{
		GameCenterPlatform.ResetAllAchievements(ResetAchievementsHandler);
	}

	public void LoadAchievements()
	{
		Social.LoadAchievements(ProcessLoadedAchievements);
	}

	private void ProcessAuthentication(bool success)
	{
		if (success)
		{
			LoadAchievements();
			GameCenterPlatform.ShowDefaultAchievementCompletionBanner(true);
			Singleton<GameService>.I.SaveAutoLogin(true);
		}
		else
		{
			Debug.Log("Failes to authenticate.");
			Singleton<GameService>.I.SaveAutoLogin(false);
		}
	}

	private void ProcessLoadedAchievements(IAchievement[] achievements)
	{
		if (achievements.Length <= 0)
		{
			Debug.Log("Achievement not found.");
			return;
		}
		if (!Property.release)
		{
			Debug.Log("Got " + achievements.Length + " achievements.");
		}
		this.achievements = achievements;
	}

	private IAchievement GetAchievement(string achivementID)
	{
		if (achievements != null)
		{
			IAchievement[] array = achievements;
			foreach (IAchievement achievement in array)
			{
				if (achievement.id == achivementID)
				{
					return achievement;
				}
			}
		}
		return null;
	}

	private void ResetAchievementsHandler(bool status)
	{
		if (status)
		{
			if (achievements != null)
			{
				achievements = null;
			}
			LoadAchievements();
			Debug.Log("Achievements successfully resetted.");
		}
		else
		{
			Debug.Log("Achievements reset failure.");
		}
	}
}

#endif
