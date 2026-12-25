using System;
using UnityEngine;

public class GameService : Singleton<GameService>
{
	private static GameServiceModel savedata = new GameServiceModel();

	protected override void Initialize()
	{
	}

	private void Update()
	{
	}

	public void SetSaveData(GameServiceModel model)
	{
		savedata = model;
	}

	public GameServiceModel GetSaveData()
	{
		return savedata;
	}

	public void SaveAutoLogin(bool isEnable)
	{
		PlayerPrefs.SetInt("GS_AUTOLOGIN", isEnable ? 1 : 0);
	}

	public bool IsAutoLoginEnable()
	{
		return PlayerPrefs.GetInt("GS_AUTOLOGIN", 0) == 1;
	}

	public bool IsUserAuthenticated()
	{
		return false;
	}

	public void AutoLogInGameService()
	{
	}

	public void ShowAchievements()
	{
	}

	public void ReportAchievement(string achieveID, float percent, Action<string, float> onSuccess = null)
	{
	}

	private void LogIn()
	{
	}

	public void ResetAchievements()
	{
	}

	public void OnSignInSucceeded()
	{
		SaveAutoLogin(true);
	}

	public void OnSignInFailed()
	{
		SaveAutoLogin(false);
	}
}
