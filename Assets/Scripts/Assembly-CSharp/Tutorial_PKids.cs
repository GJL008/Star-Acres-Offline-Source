public class Tutorial_PKids : TutorialBase2<Tutorial_PKids>
{
	public enum StateList
	{
		WAIT_ENABLE_EVENT1 = 0,
		GACHAPINSPEECH1 = 1,
		WAIT_ENABLE_EVENT2 = 2,
		MUKKUSPEECH1 = 3,
		WAIT_ENABLE_EVENT3 = 4,
		SPEECH54 = 5,
		WAIT_ENABLE_EVENT4 = 6,
		MUKKUSPEECH2 = 7,
		WAIT_ENABLE_EVENT5 = 8,
		GACHAPINSPEECH2 = 9,
		WAIT_ENABLE_EVENT6 = 10,
		OPEN_SHOP0 = 11,
		OPEN_SHOP1 = 12,
		WAIT_ENABLE_EVENT7 = 13,
		WAIT_REPOSIT_PKIDSFLAG = 14
	}

	public void WAIT_ENABLE_EVENT1()
	{
		SaveProgress();
	}

	public void GACHAPINSPEECH1()
	{
		Speech(Tutorial.SpeechCatType.GACHAPIN, 1);
	}

	public void WAIT_ENABLE_EVENT2()
	{
		SaveProgress();
	}

	public void MUKKUSPEECH1()
	{
		Speech(Tutorial.SpeechCatType.MUKKU, 1);
	}

	public void WAIT_ENABLE_EVENT3()
	{
		SaveProgress();
	}

	public void SPEECH54()
	{
		Speech(Tutorial.SpeechCatType.CAT, 54);
	}

	public void WAIT_ENABLE_EVENT4()
	{
		SaveProgress();
	}

	public void MUKKUSPEECH2()
	{
		Speech(Tutorial.SpeechCatType.MUKKU, 2);
	}

	public void WAIT_ENABLE_EVENT5()
	{
		SaveProgress();
	}

	public void GACHAPINSPEECH2()
	{
		Speech(Tutorial.SpeechCatType.GACHAPIN, 2);
	}

	public void WAIT_ENABLE_EVENT6()
	{
		SaveProgress();
	}

	public void OPEN_SHOP0()
	{
		SetArrowOnShopButtonAndWait(ShopType.DECORATION);
	}

	public void OPEN_SHOP1()
	{
		SetArrowOnShopItemAndWait("PKIDSFLAG", false, true, true);
	}

	public void WAIT_ENABLE_EVENT7()
	{
		SaveProgress();
	}

	public void WAIT_REPOSIT_PKIDSFLAG()
	{
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 0)
		{
			if (EventController.IsPKidsOrderEventEnable())
			{
				NextTutorial();
			}
		}
		else if (base.Progress == 2)
		{
			if (EventController.IsPKidsOrderEventEnable())
			{
				NextTutorial();
			}
		}
		else if (base.Progress == 4)
		{
			if (EventController.IsPKidsOrderEventEnable())
			{
				NextTutorial();
			}
		}
		else if (base.Progress == 6)
		{
			if (EventController.IsPKidsOrderEventEnable())
			{
				NextTutorial();
			}
		}
		else if (base.Progress == 8)
		{
			if (EventController.IsPKidsOrderEventEnable())
			{
				if (!PlayerController.InBox(ItemList.PKIDSFLAG))
				{
					PlayerController.AddBoxItemList(ItemList.PKIDSFLAG);
				}
				NextTutorial();
			}
		}
		else if (base.Progress == 10)
		{
			if (EventController.IsPKidsOrderEventEnable())
			{
				NextTutorial();
			}
		}
		else if (base.Progress == 13)
		{
			if (EventController.IsPKidsOrderEventEnable())
			{
				NextTutorial();
			}
		}
		else if (base.Progress == 14 && EventController.IsPKidsOrderEventEnable() && 0 < ShopLineManager.sInstance.m_GachapinsWaitTimeList.Count && 0 < ShopLineManager.sInstance.m_MukkusWaitTimeList.Count)
		{
			ShopLineManager.sInstance.m_GachapinsWaitTimeList[0] = new Pair<long, long>(3L, 300L);
			ShopLineManager.sInstance.m_MukkusWaitTimeList[0] = new Pair<long, long>(3L, 300L);
			NextTutorial();
		}
	}

	public override void OnTutorialSkipFromServer()
	{
		base.OnTutorialSkipFromServer();
		if (!PlayerController.InBox(ItemList.PKIDSFLAG))
		{
			PlayerController.AddBoxItemList(ItemList.PKIDSFLAG);
		}
	}
}
