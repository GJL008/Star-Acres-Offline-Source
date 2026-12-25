using System.Collections.Generic;
using UnityEngine;

public class Tutorial_LetsFlower : TutorialBase2<Tutorial_LetsFlower>
{
	public enum StateList
	{
		SPEECH27 = 0,
		SHOP0 = 1,
		SHOP1 = 2,
		WAIT_PURCHASE = 3,
		PRESENT_SEED = 4,
		SPEECH28 = 5,
		WAIT_TAP_FLOWERBED = 6,
		WAIT_PLANT = 7,
		IMAGE = 8
	}

	private int m_SetUppedFlowerBedCount;

	private Transform m_TargetFlowerBed;

	private bool m_HasArrowedTargetFlowerBed;

	private List<FlowerBedManager> m_Flowerbeds = new List<FlowerBedManager>();

	public static bool HasTappedFlowerBed { get; set; }

	public void SPEECH27()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 27);
	}

	public void SHOP0()
	{
		SetArrowOnShopButtonAndWait(ShopType.BUILDING);
	}

	public void SHOP1()
	{
		SetArrowOnShopItemAndWait("FLOWERBED");
	}

	public void WAIT_PURCHASE()
	{
		WaitPurchaseObjectIfEndForceDisposition("FLOWERBED");
	}

	public void PRESENT_SEED()
	{
		PlayerController.AddItemCount(ItemList.FLORISTSEEDSPRINGNORMAL, 10);
		NextTutorial();
	}

	public void SPEECH28()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 28);
	}

	public void WAIT_TAP_FLOWERBED()
	{
		SaveProgress();
	}

	public void WAIT_PLANT()
	{
		SaveProgress();
	}

	public void IMAGE()
	{
		OpenDialog("FLOWERSEEDTUTORIALTITLE2", "FLOWERSEEDTUTORIALCOMMENT2", line.Controller.m_FlowerBedPrefab, string.Empty);
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 1 || base.Progress == 2 || base.Progress == 3)
		{
			if (1 < GameController.sInstance.m_FlowerBedBox.transform.childCount)
			{
				NextTutorial();
			}
		}
		else if (base.Progress == 6)
		{
			if (m_TargetFlowerBed == null)
			{
				m_TargetFlowerBed = GameController.sInstance.m_FlowerBedBox.transform.GetChild(0);
			}
			if (m_TargetFlowerBed != null && !m_HasArrowedTargetFlowerBed)
			{
				m_HasArrowedTargetFlowerBed = true;
				line.ActiveGameArrow(new Vector3(0f, 3f, -3f), m_TargetFlowerBed);
			}
			if (m_TargetFlowerBed != null && m_HasArrowedTargetFlowerBed && HasTappedFlowerBed)
			{
				NextTutorial();
			}
		}
		else
		{
			if (base.Progress != 7)
			{
				return;
			}
			if (m_Flowerbeds.Count != GameController.sInstance.m_FlowerBedBox.transform.childCount)
			{
				UpdateCachedFlowerbed();
			}
			foreach (FlowerBedManager flowerbed in m_Flowerbeds)
			{
				if (flowerbed.m_GrowState == FlowerBedManager.GrowState.GROWING || flowerbed.m_GrowState == FlowerBedManager.GrowState.FINISH)
				{
					NextTutorial();
					break;
				}
			}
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
