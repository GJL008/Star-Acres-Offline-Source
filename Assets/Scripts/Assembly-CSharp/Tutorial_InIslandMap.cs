using UnityEngine;

public class Tutorial_InIslandMap : TutorialBase2<Tutorial_InIslandMap>
{
	public enum StateList
	{
		WAIT_SHOW_DIALOG = 0,
		SPEECH3 = 1,
		WAIT_TAP_RECOMMEND = 2,
		DESTORY_OBJECT = 3
	}

	private static bool HasTappedArrow;

	private static TutorialArrow RecommendArrow;

	private static TutorialArrow ConnectArrow;

	public void WAIT_SHOW_DIALOG()
	{
	}

	public void SPEECH3()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.SAILOR_CAT_NO_IMG, 3, 2f, false);
	}

	public void WAIT_TAP_RECOMMEND()
	{
		SaveProgress();
		GameObject recommendButton = line.Controller.GetRecommendButton();
		RecommendArrow = line.InstantiateUIArrow(recommendButton.transform);
		RecommendArrow.Active(new Vector3(0f, -130f, -5f), Quaternion.Euler(0f, 0f, 180f), recommendButton.transform);
		GameObject connectButton = line.Controller.GetConnectButton();
		ConnectArrow = line.InstantiateUIArrow(connectButton.transform);
		ConnectArrow.Active(new Vector3(0f, 130f, -5f), Quaternion.Euler(0f, 0f, 0f), connectButton.transform);
	}

	public void DESTORY_OBJECT()
	{
		if (RecommendArrow != null)
		{
			Object.Destroy(RecommendArrow.arrow);
		}
		if (ConnectArrow != null)
		{
			Object.Destroy(ConnectArrow.arrow);
		}
		QuitTutorial();
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 0 && IsShowingMMoveFriendIslandDialog() && !MoveFriendIslandDialog.IsOpeningDialog && MoveFriendIslandDialog.IsRequestSuccessed())
		{
			NextTutorial();
		}
		if (base.Progress == 2 && HasTappedArrow)
		{
			NextTutorial();
		}
	}

	private bool IsShowingMMoveFriendIslandDialog()
	{
		return Singleton<DialogManager>.I.ForefrontPanel != null && Singleton<DialogManager>.I.ForefrontPanel.name == "DialogMoveFriendIsland";
	}

	public static void OnTapConnectFriend()
	{
		HasTappedArrow = true;
	}

	public static void OnTapRecommend()
	{
		HasTappedArrow = true;
	}
}
