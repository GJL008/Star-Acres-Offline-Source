using UnityEngine;

public class Tutorial_Ruby : TutorialBase2<Tutorial_Ruby>
{
	public enum StateList
	{
		WAIT_BEE_TUTORIAL = 0,
		DELAY = 1,
		MSG0 = 2,
		MOVE_CAMERA = 3,
		WAIT = 4
	}

	private enum ArrowType
	{
		Unknown = 0,
		UI = 1,
		Game = 2
	}

	private Transform bee;

	private ArrowType beforeArrowType;

	private Transform arrowParent;

	private bool pushOkButton;

	public void WAIT_BEE_TUTORIAL()
	{
	}

	public void DELAY()
	{
		NextTutorial(18f);
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.CAT, 19);
	}

	public void MOVE_CAMERA()
	{
		Transform apiary = TutorialUtility.GetApiary();
		if (apiary == null)
		{
			QuitTutorial();
			return;
		}
		MoveCamera(apiary.position + Vector3.up * 3f);
		NextTutorial();
	}

	public void WAIT()
	{
		SaveProgress();
		bee = TutorialUtility.GetBee()[0];
	}

	private void _ShowArrowToApiary()
	{
		if (!(bee == null))
		{
			ActiveArrow(ArrowType.Game, null, bee.transform.position + new Vector3(0f, 3f, -1f), Quaternion.identity);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 0 && TutorialController.IsTutorialEnd("Bee"))
		{
			MoveTutorial(1);
		}
		else
		{
			if (base.Progress != 4)
			{
				return;
			}
			GrowMeter growMeter = UIController.sInstance.m_GrowMeter;
			if (growMeter == null)
			{
				_ShowArrowToApiary();
				return;
			}
			Transform transform = growMeter.transform.parent.Find("DialogUseRuby");
			if (transform != null && transform.gameObject.activeSelf && transform.localScale.x > 0.1f)
			{
				UseRubyDialog component = transform.GetComponent<UseRubyDialog>();
				if (component != null && component.Animal != null && (ItemList)component.Animal.m_GrowItem == ItemList.HONEY)
				{
					ActiveArrow(ArrowType.UI, component.transform.Find("SkipTimeButtonList/ButtonOK"), new Vector3(0f, -100f, -5f), Quaternion.Euler(0f, 0f, 180f));
					return;
				}
			}
			if (!growMeter.gameObject.activeSelf || growMeter.Animal == null || (ItemList)growMeter.Animal.m_GrowItem != ItemList.HONEY)
			{
				_ShowArrowToApiary();
			}
			else
			{
				ActiveArrow(ArrowType.UI, growMeter.transform.Find("ShortageButton"), new Vector3(0f, 95f, -3f), Quaternion.identity);
			}
		}
	}

	private void ActiveArrow(ArrowType type, Transform parent, Vector3 offset, Quaternion rotate)
	{
		if (type != beforeArrowType || !(arrowParent == parent))
		{
			beforeArrowType = type;
			arrowParent = parent;
			if (type == ArrowType.Game)
			{
				ResetAdvertise();
				DeactiveUIArrow();
				ActiveGameArrow(offset);
			}
			else
			{
				DeactiveGameArrow();
				ActiveUIArrow(offset, rotate, parent);
			}
		}
	}

	public override void OnPushOkRubyDialog()
	{
		pushOkButton = true;
	}

	public override bool IsAbort()
	{
		return pushOkButton || PlayerController.GetItemCount(ItemList.HONEY) > 0;
	}

	public override void OnGrowth(AnimalManager animal)
	{
		if ((ItemList)animal.m_GrowItem == ItemList.HONEY && base.Progress == 4)
		{
			QuitTutorial();
		}
	}
}
