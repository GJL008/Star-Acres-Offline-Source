using UnityEngine;

public class Tutorial_OrderForm : TutorialBase2<Tutorial_OrderForm>
{
	private enum StateList
	{
		WAIT_SHOPOPEN = 0,
		ADDCAT0 = 1,
		WAIT0 = 2,
		ADDCAT1 = 3,
		WAIT1 = 4,
		MSG0 = 5,
		BUTTON = 6,
		MSG1 = 7,
		DIALOG0 = 8,
		WAIT_CLOSE_DIALOG = 9
	}

	public void WAIT_SHOPOPEN()
	{
	}

	public void ADDCAT0()
	{
		_AddCat();
	}

	public void WAIT0()
	{
		SaveProgress();
		NextTutorial(2f);
	}

	public void ADDCAT1()
	{
		_AddCat();
	}

	public void WAIT1()
	{
		SaveProgress();
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.CAT, 14);
	}

	public void BUTTON()
	{
		Transform parent = line.Controller.m_OrderLineButton.transform;
		ActiveUIArrow(new Vector3(0f, 100f, 0f), parent);
		WaitFinishOpenDialog("DialogOrderLine");
	}

	public void MSG1()
	{
		Speech(Tutorial.SpeechCatType.CAT, 15, 0.1f, false);
	}

	public void DIALOG0()
	{
		OpenDialog("PARTINGTUTORIALTITLE1", "PARTINGTUTORIALCOMMENT1", line.Controller.m_orderFormPrefab, string.Empty, false);
	}

	public void WAIT_CLOSE_DIALOG()
	{
	}

	private void _AddCat()
	{
		SaveProgress();
		ShopLineManager.sInstance.SetVisitor();
		NextTutorial();
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 9 && !Singleton<DialogManager>.I.IsShowingDialog())
		{
			NextTutorial();
		}
		if (base.Progress == 4 && _IsAdjustedShop())
		{
			NextTutorial();
		}
		if (base.Progress == 0 && IsShopOpend() && !TutorialSaveManager.GetCatByebye())
		{
			NextTutorial(2f);
		}
	}

	private bool _IsAdjustedShop()
	{
		Vector2 vector = ShopLineManager.sInstance.m_Mat.transform.position;
		foreach (GameObject visitCat in ShopLineManager.sInstance.m_VisitCats)
		{
			Vector2 vector2 = visitCat.transform.position;
			if ((vector2 - vector).sqrMagnitude < 1f)
			{
				return true;
			}
		}
		return false;
	}

	public override bool IsAbort()
	{
		if (base.Progress == 0 && TutorialSaveManager.GetCatByebye())
		{
			return true;
		}
		return false;
	}
}
