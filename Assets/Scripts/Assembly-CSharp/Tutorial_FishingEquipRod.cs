using UnityEngine;

public class Tutorial_FishingEquipRod : TutorialBase2<Tutorial_FishingEquipRod>
{
	public enum StateList
	{
		WAIT_TUTORIAL_OF_LETS_FISHING = 0,
		WAIT_BUY_SECOND_ROD = 1,
		SPEECH22 = 2,
		SHOW_DIALOG = 3,
		WAIT_TAP_ROD_BUTTON = 4,
		WAIT_TAP_ROD = 5,
		WAIT_TAP_EQUIP_ROD = 6
	}

	private static bool HasTappedRodButton;

	private static bool HasTappedRod;

	private static bool HasTappedEquipRod;

	public void WAIT_TUTORIAL_OF_LETS_FISHING()
	{
	}

	public void WAIT_BUY_SECOND_ROD()
	{
	}

	public void SPEECH22()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 22);
	}

	public void SHOW_DIALOG()
	{
		OpenDialog("FISHINGRODTUTORIALTITLE1", "FISHINGRODTUTORIALCOMMENT1", line.Controller.m_animeEquipRodPrefab, "Tutorial_EquipRod");
		HasTappedRodButton = false;
	}

	public void WAIT_TAP_ROD_BUTTON()
	{
		SaveProgress();
		Transform transform = GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint/RodBox");
		Vector3 vector = transform.position + new Vector3(0f, 2f, 0f);
		GameCamera.Move(vector);
		Vector3 pos = new Vector3(0f, 3f, -1f);
		line.ActiveGameArrow(pos, transform);
		HasTappedRod = false;
	}

	public void WAIT_TAP_ROD()
	{
		SaveProgress();
		Transform parent = GameObject.Find("UI").transform.Find("FishingRodPopUp/Menu/FrontPage/Button_1");
		Vector3 pos = new Vector3(0f, -130f, -1f);
		line.ActiveUIArrow(pos, Quaternion.Euler(new Vector3(0f, 0f, 180f)), parent);
		HasTappedEquipRod = false;
	}

	public void WAIT_TAP_EQUIP_ROD()
	{
		SaveProgress();
		Transform parent = GameObject.Find("UI").transform.Find("FishingRodPopUp/Info/EquipButton");
		Vector3 pos = new Vector3(0f, 210f, -1f);
		line.ActiveUIArrow(pos, Quaternion.Euler(new Vector3(0f, 0f, 0f)), parent);
	}

	protected override void Update()
	{
		base.Update();
		switch (base.Progress)
		{
		case 0:
			if (TutorialController.IsTutorialEnd("LetsFishing"))
			{
				NextTutorial();
			}
			break;
		case 1:
			if (FishingController.sInstance.m_RodList.Count >= 2)
			{
				NextTutorial();
			}
			break;
		case 4:
			if (HasTappedRodButton)
			{
				NextTutorial();
			}
			break;
		case 5:
			if (HasTappedRod)
			{
				NextTutorial();
			}
			break;
		case 6:
			if (HasTappedEquipRod)
			{
				NextTutorial();
			}
			break;
		case 2:
		case 3:
			break;
		}
	}

	public static void OnTapRodButton()
	{
		HasTappedRodButton = true;
	}

	public static void OnTapRod()
	{
		HasTappedRod = true;
	}

	public static void OnTapEquipRod()
	{
		HasTappedEquipRod = true;
	}
}
