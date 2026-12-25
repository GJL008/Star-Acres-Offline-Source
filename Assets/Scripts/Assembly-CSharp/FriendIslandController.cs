using System;
using Nyanko;
using UnityEngine;

public class FriendIslandController : MonoBehaviour
{
	private static FriendIslandController sInstance;

	private static bool inFriendIsland;

	public static bool IsCatFood;

	public static bool IsButterfly;

	public static bool IsFunassyi;

	private static bool moveIsland;

	private static bool moveFriendIsland;

	public static string MoveIslandUserId;

	public static bool FaildLoad;

	public static bool HasRegisterFinished;

	[SerializeField]
	private GameObject[] fireworksPrefab;

	private float countTime;

	private static SaveDataModel friendIslandSaveData;

	private static string friendIslandName = string.Empty;

	private static string friendIslandAddress = string.Empty;

	private static SaveDataModel mySaveData;

	private static bool modifiedMySaveData;

	public static FriendListDetailModel FriendIslandDetail { get; private set; }

	private void Awake()
	{
		sInstance = this;
	}

	public static bool In()
	{
		return inFriendIsland;
	}

	private void Update()
	{
		if (moveIsland)
		{
			moveIsland = false;
			_StartGotoFriendIsland();
		}
		_CountdownFireworks();
	}

	public static void OnStartLoadIsland()
	{
		inFriendIsland = moveFriendIsland;
	}

	private void _StartGotoFriendIsland()
	{
		if (!inFriendIsland)
		{
			mySaveData = GameController.SaveAll();
		}
		moveFriendIsland = true;
		_LoadIsland();
	}

	public static void CancelMoveIsland()
	{
		mySaveData = null;
		inFriendIsland = false;
		GameController.BackToHome = true;
	}

	private void _BackToHome()
	{
		mySaveData = null;
		FriendIslandDetail = null;
		MoveIslandUserId = null;
		moveFriendIsland = false;
		GameController.BackToHome = true;
		_LoadIsland();
	}

	public static void BackToHome(bool faildLoad = false)
	{
		if (sInstance != null)
		{
			FaildLoad = faildLoad;
			sInstance._BackToHome();
		}
	}

	private void _LoadIsland()
	{
		friendIslandSaveData = null;
		SaveDataManager.LoadFinishFlag = false;
		Application.LoadLevel("SwitchFriendIsland");
	}

	public static void MoveIsland(string userId, FriendListDetailModel detail)
	{
		if (!In())
		{
			GameController.AllLocalNotificationSend();
		}
		FriendIslandDetail = detail;
		MoveIslandUserId = userId;
		FaildLoad = false;
		if (detail != null)
		{
			SetFriendIslandName(detail.name);
			SetFriendIslandAddress(detail.address);
		}
		moveIsland = true;
	}

	public static void SetFriendIslandDetail(FriendListDetailModel detail)
	{
		FriendIslandDetail = detail;
	}

	public static int GetFriendUserId()
	{
		int result;
		if (int.TryParse(MoveIslandUserId, out result))
		{
			return result;
		}
		return -1;
	}

	public static GameObject[] GetFireworkPrefabs()
	{
		if (sInstance == null)
		{
			return new GameObject[0];
		}
		return sInstance.fireworksPrefab;
	}

	public static FireworksInfoModel GetMyIslandFireworks()
	{
		PlayerController playerController = PlayerController.sInstance;
		if (playerController == null)
		{
			return null;
		}
		FriendListInfoModel myIslandInfo = playerController.m_MyIslandInfo;
		if (myIslandInfo == null)
		{
			return null;
		}
		FireworksInfoModel fireworks = myIslandInfo.fireworks;
		if (fireworks == null)
		{
			return null;
		}
		return fireworks;
	}

	private void _CountdownFireworks()
	{
		FireworksInfoModel myIslandFireworks = GetMyIslandFireworks();
		if (myIslandFireworks == null || !myIslandFireworks.on)
		{
			return;
		}
		countTime += Time.deltaTime;
		if (countTime > 1f)
		{
			countTime--;
			myIslandFireworks.limit--;
			if (myIslandFireworks.limit <= 0)
			{
				myIslandFireworks.on = false;
			}
		}
	}

	public static bool SetFriendIslandSaveData(string json, out int version)
	{
		friendIslandSaveData = null;
		version = -1;
		try
		{
			friendIslandSaveData = Nyanko.JSONSerializer.Deserialize<SaveDataModel>(json);
		}
		catch (Exception)
		{
			return false;
		}
		version = friendIslandSaveData.version;
		return true;
	}

	public static SaveDataModel GetFriendIslandData()
	{
		return friendIslandSaveData;
	}

	public static string GetFriendIslandName()
	{
		return friendIslandName;
	}

	public static void SetFriendIslandName(string name)
	{
		friendIslandName = name;
	}

	public static string GetFriendIslandAddress()
	{
		return sInstance.FormatAddress(friendIslandAddress);
	}

	public static void SetFriendIslandAddress(string address)
	{
		friendIslandAddress = address;
	}

	private string FormatAddress(string address)
	{
		string result = string.Empty;
		if (address != null && address.Length == 13)
		{
			result = GameString.GetString("ADDRESS") + ":" + address.Substring(0, 4) + "-" + address.Substring(4, 3) + "-" + address.Substring(7, 3) + "-" + address.Substring(10, 3);
		}
		return result;
	}

	public static SaveDataModel SaveMyIsland()
	{
		SaveDataManager.Save(mySaveData);
		return mySaveData;
	}

	public static bool AddMoneyToMyIsland(int addMoney)
	{
		return PlayerController.AddMoneyInternal(addMoney, ref mySaveData.user.money, ref mySaveData.user.all_use_money);
	}

	public static int GetMoneyFromMyIsland()
	{
		return mySaveData.user.money;
	}

	public static int GetLevelFromMyIsland()
	{
		return mySaveData.user.lv;
	}

	public static FriendIslandModel GetFriendIslandSaveData()
	{
		FriendIslandModel friendIslandModel = new FriendIslandModel();
		friendIslandModel.hasRegisterFinished = HasRegisterFinished;
		MoveFriendIslandDialog.SaveFavorite(friendIslandModel);
		return friendIslandModel;
	}

	public static void SetFriendIslandSaveData(FriendIslandModel data)
	{
		HasRegisterFinished = data.hasRegisterFinished;
		MoveFriendIslandDialog.LoadFavorite(data);
	}

	public static void OpenMoveFriendDialogInBootScene(FriendListModel friendList)
	{
		MoveFriendIslandDialog.SetFriendListInBootScene(friendList);
		GameController.BackToHome = true;
	}
}
