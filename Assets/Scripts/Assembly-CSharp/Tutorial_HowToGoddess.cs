using UnityEngine;

public class Tutorial_HowToGoddess : TutorialBase2<Tutorial_HowToGoddess>
{
	private enum StateList
	{
		WAIT_REPAIR_SLOPE = 0,
		MSG1 = 1,
		HOW_TO_DIALOG = 2,
		MOVECAMERA = 3,
		ARROW = 4
	}

	private static bool m_HasTappedGoddessStatues;

	public void WAIT_REPAIR_SLOPE()
	{
	}

	public void MSG1()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.CAT, 26);
	}

	public void HOW_TO_DIALOG()
	{
		OpenDialog("STARDROPTUTORIALTITLE1", "STARDROPTUTORIALCOMMENT1", line.Controller.m_animeHowToGoddessPrefab, "Tutorial_HowToGoddess");
	}

	public void MOVECAMERA()
	{
		Transform transform = GameObject.Find("Game").transform.Find("GODDESSSTATUES");
		if (transform == null)
		{
			QuitTutorial();
			return;
		}
		MoveCamera(transform.position + new Vector3(0f, 3.5f, 0f), 8f);
		NextTutorial();
	}

	public void ARROW()
	{
		SaveProgress();
		Transform transform = GameObject.Find("Game").transform.Find("GODDESSSTATUES");
		if (transform == null)
		{
			QuitTutorial();
		}
		else
		{
			ActiveGameArrow(transform.position + new Vector3(0f, 6f, -5f));
		}
	}

	private new void Update()
	{
		base.Update();
		switch (base.Progress)
		{
		case 0:
			if (MapController.sInstance.m_BrokenStaircase.HasOpenedStaircase())
			{
				NextTutorial();
			}
			break;
		case 4:
			if (m_HasTappedGoddessStatues)
			{
				NextTutorial();
			}
			break;
		}
	}

	public static void OnTapGoddessStatues()
	{
		m_HasTappedGoddessStatues = true;
	}
}
