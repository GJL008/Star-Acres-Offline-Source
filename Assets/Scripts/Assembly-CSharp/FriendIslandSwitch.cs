using System.Collections;
using UnityEngine;

public class FriendIslandSwitch : MonoBehaviour
{
	[SerializeField]
	private Material[] useMaterials;

	[SerializeField]
	private LoadingMeter loadingMeter;

	[SerializeField]
	private ShootingStarManager shootingStar;

	private AsyncOperation loadOperation;

	private bool inAdbancedBackup;

	[SerializeField]
	private float fadeoutTime = 1f;

	private void Awake()
	{
		TextureManager.Retains(useMaterials);
		loadingMeter.SetMeter(0f);
		BootController.QuitBootScene = false;
	}

	private void Start()
	{
		DialogBase.ResetStaticValues();
		loadOperation = Application.LoadLevelAdditiveAsync("game");
		loadOperation.allowSceneActivation = false;
		FriendIslandController.OnStartLoadIsland();
		inAdbancedBackup = GameController.InAdvancedBackup;
		StartCoroutine(_Load());
		StartCoroutine(_SetSaveData(FriendIslandController.MoveIslandUserId));
		BackGroundAnimation.sInstance.SetBg(false);
	}

	private IEnumerator _SetSaveData(string userId)
	{
		string friendIslandSaveData = null;
		bool success = false;
		if (!string.IsNullOrEmpty(userId))
		{
			bool finished = false;
			if (!FriendIslandController.FaildLoad)
			{
				Singleton<HTTPRequest2>.I.RequestAPI("/friendisland/getfriendisland", HTTP.MakePostParams2("id", userId), (FriendIslandGetIslandModel result) =>
				{
					if (result.GetErrorCode() == ErrorCode.NON_ERROR)
					{
						friendIslandSaveData = result.saveData;
						FriendIslandController.IsCatFood = result.isCatfood;
						FriendIslandController.IsButterfly = result.isButterfly;
						FriendIslandController.IsFunassyi = result.isFunassyi;
						UIController.sInstance.SetAlreadyLike(result.alreadyLike);
						UIController.sInstance.SetAlreadyFriend(result.alreadyFriend);
						Debug.Log("catfood:" + result.isCatfood);
						Debug.Log("funassyi:" + result.isFunassyi);
					}
					else
					{
						UIController.OpenNetworkErrorDialog(result.error);
						FriendIslandController.CancelMoveIsland();
					}
					finished = true;
				}, () =>
				{
					UIController.OpenNetworkErrorDialog(null, () =>
					{
						finished = true;
					});
					FriendIslandController.CancelMoveIsland();
				});
			}
			else
			{
				finished = true;
			}
			while (!finished)
			{
				yield return null;
			}
			yield return null;
			if (!string.IsNullOrEmpty(friendIslandSaveData))
			{
				int version;
				success = FriendIslandController.SetFriendIslandSaveData(friendIslandSaveData, out version);
				if (success && version > Property.SAVE_DATA_VERSION)
				{
					success = false;
					bool onFinished = false;
					UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("FRIEND_ISLAND_DATAFAILED3"), () =>
					{
						onFinished = true;
					});
					while (!onFinished)
					{
						yield return null;
					}
				}
			}
			else
			{
				bool onFinished2 = false;
				UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("FRIEND_ISLAND_DATAFAILED1"), () =>
				{
					onFinished2 = true;
				});
				while (!onFinished2)
				{
					yield return null;
				}
			}
			if (Singleton<DialogManager>.I != null && Singleton<DialogManager>.I.IsShowingDialog())
			{
				StartCoroutine(WaitForCloseDialog());
			}
			if (!success)
			{
				bool onFinished3 = false;
				UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("FRIEND_ISLAND_DATAFAILED2"), () =>
				{
					onFinished3 = true;
				});
				while (!onFinished3)
				{
					yield return null;
				}
				FriendIslandController.CancelMoveIsland();
			}
		}
		_ResetValues();
		loadOperation.allowSceneActivation = true;
	}

	private IEnumerator WaitForCloseDialog()
	{
		if (Singleton<DialogManager>.I.IsShowingDialog())
		{
			while (Singleton<DialogManager>.I.IsShowingDialog())
			{
				yield return null;
			}
			yield return null;
		}
	}

	private static void _ResetValues()
	{
		Debug.LogError("Reset Values@@@");
		DecopartsManager.ResetStaticValues();
		DialogBase.ResetStaticValues();
		Character.ResetStaticValues();
		TutorialBase.ResetStaticValues();
		SpeechManager.ResetStaticValues();
		TutorialLine.ResetStaticValues();
		TouchController.ResetStaticValues();
		DebugMenu.ResetStaticValues();
		TreeManager.ResetStaticValues();
		TextMeshHelper.ResetStaticValues();
		ShopDialog.ResetStaticValues();
		FieldManager.ResetStaticValues();
		ObjectManager.ResetStaticValues();
		GameController.ResetStaticValues();
		UIController.ResetStaticValues();
		FlowerBedManager.ResetStaticValues();
		if (BackGroundAnimation.sInstance != null)
		{
			BackGroundAnimation.sInstance.SetBg(false);
		}
	}

	private IEnumerator _Load()
	{
		do
		{
			float per = Mathf.Clamp(loadOperation.progress + 0.1f, 0f, 0.999f);
			loadingMeter.SetMeter(per);
			yield return null;
		}
		while (!loadOperation.isDone);
		yield return null;
		loadingMeter.Hide();
		if (inAdbancedBackup)
		{
			while (GameController.InAdvancedBackup)
			{
				yield return null;
			}
		}
		shootingStar.emit = false;
		shootingStar.AllStarTap();
		yield return StartCoroutine(FadeOutBg());
		BootController.QuitBootScene = true;
		if (!FriendIslandController.In())
		{
			LocalNotificationPlugin.CancelAll();
		}
		Object.Destroy(base.gameObject);
	}

	private IEnumerator FadeOutBg()
	{
		AlphaSetter setter = new AlphaSetter();
		setter.Initialize(base.gameObject);
		for (float t = 0f; t < fadeoutTime; t += Time.deltaTime)
		{
			float a = Mathf.Clamp01(1f - t / fadeoutTime);
			setter.SetAlpha(a);
			yield return null;
		}
		setter.SetAlpha(0f);
		yield return null;
	}

	private void OnDestroy()
	{
		TextureManager.Releases(useMaterials);
	}
}
