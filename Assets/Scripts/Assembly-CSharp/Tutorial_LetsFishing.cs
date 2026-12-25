using UnityEngine;

public class Tutorial_LetsFishing : TutorialBase2<Tutorial_LetsFishing>
{
	public enum StateList
	{
		SPEECH17 = 0,
		WAIT_TAP_BROKEN_FISH_POINT = 1,
		WAIT_REPAIR_BROKEN_FISH_POINT = 2,
		SPEECH18 = 3,
		HOW_TO_DIALOG = 4,
		WAIT_TAP_FISH_POINT = 5,
		WAIT_TAP_BAIT = 6,
		WAIT_SUMMON_CAT = 7,
		FOCUS_CAT = 8,
		FIGHT_FISH_DIALOG = 9,
		WAIT_TAP_SEA = 10
	}

	private static bool HasTappedBrokenFishPoint;

	private static bool HasTappedFishPoint;

	private static bool HasTappedBait;

	private static bool HasSummonedCat;

	private static bool HasArrivedCat;

	private static bool HasTappedSea;

	public void SPEECH17()
	{
		Speech(Tutorial.SpeechCatType.AKINDO, 17);
	}

	public void WAIT_TAP_BROKEN_FISH_POINT()
	{
		SaveProgress();
		Transform transform = GameObject.Find("Game").transform.Find("FishingPointLocater/BrokenFishingPoint");
		GameCamera.Move(transform.position);
		Vector3 pos = new Vector3(0f, 3f, -1f);
		line.ActiveGameArrow(pos, transform);
	}

	public void WAIT_REPAIR_BROKEN_FISH_POINT()
	{
		SaveProgress();
	}

	public void SPEECH18()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 18);
	}

	public void HOW_TO_DIALOG()
	{
		OpenDialog("FISHINGTUTORIALTITLE1", "FISHINGTUTORIALCOMMENT1", line.Controller.m_animeHowToFishingPrefab, "Tutorial_HowToFishing");
	}

	public void WAIT_TAP_FISH_POINT()
	{
		SaveProgress();
		Transform transform = GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint");
		Vector3 vector = transform.position + new Vector3(-7.5f, 3f, 0f);
		GameCamera.Move(vector);
		Vector3 pos = new Vector3(-7f, 3.5f, -1f);
		line.ActiveGameArrow(pos, transform);
	}

	public void WAIT_TAP_BAIT()
	{
		Vector3 pos = new Vector3(0f, 110f, -5f);
		line.ActiveUIArrow(pos, GameObject.Find("UI").transform.Find("FishingPopUp/SizeLocater/FISHBAIT1"));
	}

	public void WAIT_SUMMON_CAT()
	{
	}

	public void FOCUS_CAT()
	{
		Character cat = FishingController.sInstance.m_FishingPoint.cat;
		if (cat != null)
		{
			GameCamera.StartTracking(cat.transform, Vector2.zero);
			TouchController.m_TouchableFlag = false;
		}
		else
		{
			NextTutorial();
		}
	}

	public void FIGHT_FISH_DIALOG()
	{
		OpenDialog("FISHINGBATTLETUTORIALTITLE1", string.Empty, line.Controller.m_animeFightFishPrefab, "Tutorial_FightFish", false);
	}

	public void WAIT_TAP_SEA()
	{
		Transform parent = GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint/SeaCollider");
		Vector3 pos = new Vector3(0f, 2f, -1f);
		line.ActiveGameArrow(pos, parent);
	}

	protected override void Update()
	{
		base.Update();
		switch (base.Progress)
		{
		case 1:
			if (HasTappedBrokenFishPoint || FishingController.sInstance.HasExtended())
			{
				NextTutorial();
			}
			break;
		case 2:
			if (FishingController.sInstance.HasExtended())
			{
				NextTutorial();
				if (!FishingController.sInstance.m_RodList.ContainsKey(FishingController.sInstance.m_TutorialParam.PresentRod.ToString()))
				{
					FishingController.BuyRod(FishingController.sInstance.m_TutorialParam.PresentRod.ToString());
				}
				FishingController.sInstance.m_RodList[FishingController.sInstance.m_TutorialParam.PresentRod.ToString()].hasTapped = true;
				FishingController.EquipRod(FishingController.sInstance.m_TutorialParam.PresentRod);
				PlayerController.AddItemCount(FishingController.sInstance.m_TutorialParam.PresentBait, FishingController.sInstance.m_TutorialParam.PresentBaitNum);
			}
			break;
		case 5:
			if (HasTappedFishPoint)
			{
				NextTutorial();
			}
			break;
		case 6:
			if (HasTappedBait)
			{
				NextTutorial();
			}
			break;
		case 7:
			if (HasSummonedCat)
			{
				NextTutorial();
			}
			break;
		case 8:
			if (HasArrivedCat)
			{
				TouchController.m_TouchableFlag = true;
				GameCamera.StopTracking();
				NextTutorial();
			}
			break;
		case 10:
			if (HasTappedSea)
			{
				NextTutorial();
			}
			break;
		case 3:
		case 4:
		case 9:
			break;
		}
	}

	public static void OnTapBrokenFishPoint()
	{
		HasTappedBrokenFishPoint = true;
	}

	public static void OnTapFishPoint()
	{
		HasTappedFishPoint = true;
	}

	public static void OnTapBait()
	{
		HasTappedBait = true;
	}

	public static void OnSummonedCat()
	{
		HasSummonedCat = true;
	}

	public static void OnArrivedCat()
	{
		HasArrivedCat = true;
	}

	public static void OnTapSea()
	{
		HasTappedSea = true;
	}
}
