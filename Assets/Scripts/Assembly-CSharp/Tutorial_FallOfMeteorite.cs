using UnityEngine;

public class Tutorial_FallOfMeteorite : TutorialBase2<Tutorial_FallOfMeteorite>
{
	private enum StateList
	{
		DELAY = 0,
		MSG = 1,
		START_MOVE_CAMERA = 2,
		WAIT_MOVE_CAMERA = 3,
		FALL_OF_METEORITE = 4,
		FINISH_ANIMATION = 5
	}

	private GameObject m_animeMeteorite;

	public void DELAY()
	{
		NextTutorial();
	}

	public void MSG()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.CAT, 27);
	}

	public void START_MOVE_CAMERA()
	{
		Vector3 positionByMapID = MapController.GetPositionByMapID(1248);
		TouchController.m_TouchableFlag = false;
		GameCamera.MoveHighSpeed(positionByMapID, GameCamera.DEFAULT_SIZE);
		NextTutorial(0.1f);
	}

	public void WAIT_MOVE_CAMERA()
	{
	}

	public void FALL_OF_METEORITE()
	{
		m_animeMeteorite = Object.Instantiate(line.Controller.m_animeMeteorite);
		m_animeMeteorite.transform.name = m_animeMeteorite.transform.name.Replace("(Clone)", string.Empty);
		m_animeMeteorite.transform.parent = GameObject.Find("Game").transform;
		m_animeMeteorite.transform.localPosition = GameCamera.Get().ViewportToWorldPoint(new Vector3(1f, 1f));
		GameCamera.StartTrackingHighSpeed(m_animeMeteorite.transform, Vector2.zero);
		TutorialMeteorite component = m_animeMeteorite.GetComponent<TutorialMeteorite>();
		component.StartAnimation();
		NextTutorial(component.GetAnimationTime());
	}

	public void FINISH_ANIMATION()
	{
		SaveProgress();
		GameCamera.StopTracking();
		TouchController.m_TouchableFlag = true;
		if (m_animeMeteorite != null)
		{
			Object.Destroy(m_animeMeteorite);
		}
		foreach (Transform item in MapController.sInstance.m_BrokenStaircase.transform)
		{
			exSprite component = item.GetComponent<exSprite>();
			if (component != null)
			{
				component.color = new Color(1f, 1f, 1f, 1f);
			}
		}
		NextTutorial();
	}

	private new void Update()
	{
		base.Update();
		if (base.Progress == 3 && !GameCamera.IsMoved())
		{
			NextTutorial();
		}
	}
}
