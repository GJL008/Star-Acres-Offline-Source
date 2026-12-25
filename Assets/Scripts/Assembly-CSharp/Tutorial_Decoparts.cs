using UnityEngine;

public class Tutorial_Decoparts : TutorialBase2<Tutorial_Decoparts>
{
	private enum StateList
	{
		WAIT = 0,
		SHOW_ARROW = 1
	}

	private DecopartsManager decoparts;

	public override void OnPurchaseObject(ObjectManager obj)
	{
		base.OnPurchaseObject(obj);
		decoparts = obj.GetComponent<DecopartsManager>();
		if (!(decoparts == null) && decoparts.CanUsing() && base.Progress == 0)
		{
			MoveTutorial(1);
		}
	}

	public void WAIT()
	{
	}

	public void SHOW_ARROW()
	{
		ActiveGameArrow(decoparts.transform, Vector3.zero);
	}

	public void GO_CAT_DECOPARTS()
	{
		_GoCatToDecoparts();
		NextTutorial();
	}

	public void DELAY()
	{
		SaveProgress();
		NextTutorial(3f);
	}

	public void DELAY2()
	{
		SaveProgress();
		NextTutorial();
	}

	public void GOTO_REVIEW()
	{
		Debug.Log("!!! Review !!!");
		Native.goReview();
		NextTutorial();
	}

	private void _GoCatToDecoparts()
	{
		Transform transform = GameController.sInstance.m_Game.transform.Find(Tutorial_AddDecoParts.targetDecoparts.ToString());
		if (!(transform == null))
		{
			CatController.GotoFreeCatToDecoparts(transform.GetComponent<ObjectManager>(), true);
		}
	}
}
