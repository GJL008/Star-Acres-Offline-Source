public class Tutorial_AddCoinCat : TutorialBase2<Tutorial_AddCoinCat>
{
	public enum StateList
	{
		ADD_CAT = 0
	}

	private static bool forceCoin;

	public void ADD_CAT()
	{
		forceCoin = true;
		ShopLineManager sInstance = ShopLineManager.sInstance;
		sInstance.SetVisitor();
		QuitTutorial();
	}

	public static bool ForcePresentCoin()
	{
		if (FriendIslandController.In())
		{
			return false;
		}
		bool result = forceCoin;
		forceCoin = false;
		return result;
	}
}
