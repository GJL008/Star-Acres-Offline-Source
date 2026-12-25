public class Tutorial_Funa : TutorialBase2<Tutorial_Funa>
{
	public enum StateList
	{
		WAIT_ENABLE_EVENT1 = 0,
		FUNASSYISPEECH1 = 1,
		WAIT_ENABLE_EVENT2 = 2,
		SPEECH37 = 3,
		WAIT_ENABLE_EVENT3 = 4,
		FUNASSYISPEECH2 = 5
	}

	public void WAIT_ENABLE_EVENT1()
	{
		SaveProgress();
	}

	public void FUNASSYISPEECH1()
	{
		Speech(Tutorial.SpeechCatType.FUNASSYI, 1);
	}

	public void WAIT_ENABLE_EVENT2()
	{
		SaveProgress();
	}

	public void SPEECH37()
	{
		Speech(Tutorial.SpeechCatType.CAT, 37);
	}

	public void WAIT_ENABLE_EVENT3()
	{
		SaveProgress();
	}

	public void FUNASSYISPEECH2()
	{
		Speech(Tutorial.SpeechCatType.FUNASSYI, 2);
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 0)
		{
			if (EventController.IsFunassyiOrderEventEnable())
			{
				if (0 < ShopLineManager.sInstance.m_FunaWaitTimeList.Count)
				{
					ShopLineManager.sInstance.m_FunaWaitTimeList[0] = new Pair<long, long>(3L, 3L);
				}
				NextTutorial();
			}
		}
		else if (base.Progress == 2)
		{
			if (EventController.IsFunassyiOrderEventEnable())
			{
				NextTutorial();
			}
		}
		else if (base.Progress == 4 && EventController.IsFunassyiOrderEventEnable())
		{
			NextTutorial();
		}
	}
}
