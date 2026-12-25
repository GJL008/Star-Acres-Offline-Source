using System.Collections.Generic;
using UnityEngine;

public class Tutorial_SearchSeed : TutorialBase2<Tutorial_SearchSeed>
{
	public enum StateList
	{
		DELAY = 0,
		SPEECH30 = 1,
		BUTTERFLY_DIALOG = 2,
		APPER_BUTTERFLY = 3,
		WAIT_TAP_BUTTERFLY = 4,
		SPEECH31 = 5
	}

	private int m_SetUppedFlowerBedCount;

	private List<FlowerBedManager> m_Flowerbeds = new List<FlowerBedManager>();

	private ButterflyAnimationManager m_Butterfly;

	public void DELAY()
	{
		SaveProgress();
		NextTutorial(2f);
	}

	public void SPEECH30()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 30);
	}

	public void BUTTERFLY_DIALOG()
	{
		OpenDialog("FLOWERSEEDTUTORIALTITLE1", "FLOWERSEEDTUTORIALCOMMENT1", line.Controller.m_animeHowToButterflyPrefab, "Tutorial_HowToButterfly");
	}

	public void APPER_BUTTERFLY()
	{
		SaveProgress();
	}

	public void WAIT_TAP_BUTTERFLY()
	{
		Vector3 pos = new Vector3(0f, 2f, -1f);
		Transform parent = m_Butterfly.transform.Find("Sprite");
		line.ActiveGameArrow(pos, parent);
	}

	public void SPEECH31()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 31);
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 3)
		{
			if (m_Butterfly != null)
			{
				NextTutorial(0.1f);
			}
			if (m_Flowerbeds.Count != GameController.sInstance.m_FlowerBedBox.transform.childCount)
			{
				UpdateCachedFlowerbed();
			}
			if (m_Flowerbeds.Count != 0 && m_Butterfly == null)
			{
				m_Butterfly = AnimalController.sInstance.AppearButterflyForTutorial(m_Flowerbeds[0]);
			}
		}
		else if (base.Progress == 4 && (m_Butterfly.State == ButterflyAnimationManager.AnimeState.TOUCH || m_Butterfly.State == ButterflyAnimationManager.AnimeState.END))
		{
			line.DeactiveGameArrow();
			NextTutorial(3f);
		}
	}

	private void UpdateCachedFlowerbed()
	{
		m_Flowerbeds = new List<FlowerBedManager>();
		foreach (Transform item in GameController.sInstance.m_FlowerBedBox.transform)
		{
			FlowerBedManager component = item.GetComponent<FlowerBedManager>();
			if (component != null)
			{
				m_Flowerbeds.Add(component);
			}
		}
	}
}
