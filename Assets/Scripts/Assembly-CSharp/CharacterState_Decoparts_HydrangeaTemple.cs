using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_HydrangeaTemple : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private HydrangeaTemple.RoutineParam routineParam;

	private HydrangeaTemple.ActionType actionType;

	private float runSpeed;

	public CharacterState_Decoparts_HydrangeaTemple(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_HydrangeaTemple)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((HydrangeaTemple)decoparts).Finish(routineParam.entryIndex);
		}
		RestoreShadow();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		SetPosition(decoparts.transform.localPosition + routineParam.entryPoint);
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
			((HydrangeaTemple)decoparts).Finish();
		}
		RestoreShadow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (HydrangeaTemple.RoutineParam)param_;
		HydrangeaTemple sakuraPond = (HydrangeaTemple)decoparts;
		defaultPosition = GetPosition();
		runSpeed = routineParam.runSpeed;
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		List<Vector3> actionPosition = routineParam.actionPoint;
		int actionNum = actionPosition.Count;
		for (int i = 0; i < actionNum; i++)
		{
			actionPosition[i] = decoparts.transform.localPosition + actionPosition[i];
		}
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		switch (routineParam.entryIndex)
		{
		case 0:
		case 2:
			actionType = HydrangeaTemple.ActionType.IN_HOUSE;
			break;
		case 1:
			actionType = HydrangeaTemple.ActionType.IN_HOUSE_TO_DECK;
			break;
		default:
			actionType = HydrangeaTemple.ActionType.END;
			break;
		}
		while (true)
		{
			if (actionType == HydrangeaTemple.ActionType.IN_HOUSE)
			{
				RunAsyncAndBlockedResume(_ActionInHouse(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == HydrangeaTemple.ActionType.IN_HOUSE_TO_DECK)
			{
				RunAsyncAndBlockedResume(_ActionInHouseToDeck(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == HydrangeaTemple.ActionType.DECK)
			{
				RunAsyncAndBlockedResume(_ActionToDeck(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == HydrangeaTemple.ActionType.END)
			{
				break;
			}
			yield return null;
		}
	}

	protected IEnumerator _ActionInHouse(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		SetPosition(actionPosition[0]);
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3], false, runSpeed);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		SetLookDirection(actionPosition[4]);
		float t_wait = 0f;
		while (0.5f > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		HydrangeaTemple deckHouse = (HydrangeaTemple)decoparts;
		deckHouse.OpenDoor();
		GotoRunningLinerNoNormalize(actionPosition[4], false, runSpeed);
		yield return null;
		deckHouse.CloseDoor();
		GotoRunningLinerNoNormalize(actionPosition[5], false, runSpeed);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sit);
		SetLookDirection(actionPosition[4]);
		float time_wait = Random.Range(20f, 40f);
		t_wait = 0f;
		while (time_wait > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		SetLookDirection(actionPosition[4]);
		GotoRunningLinerNoNormalize(actionPosition[4], false, runSpeed);
		yield return null;
		deckHouse.OpenDoor();
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3], false, runSpeed);
		yield return null;
		deckHouse.CloseDoor();
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0], false, runSpeed);
		yield return null;
		SetLookDirection(exitPosition);
		GotoRunningLinerNoNormalize(exitPosition);
		yield return null;
		actionType = HydrangeaTemple.ActionType.END;
	}

	protected IEnumerator _ActionInHouseToDeck(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		SetPosition(actionPosition[0]);
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3], false, runSpeed);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		SetLookDirection(actionPosition[4]);
		float t_wait = 0f;
		while (0.5f > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		HydrangeaTemple deckHouse = (HydrangeaTemple)decoparts;
		deckHouse.OpenDoor();
		GotoRunningLinerNoNormalize(actionPosition[4], false, runSpeed);
		yield return null;
		deckHouse.CloseDoor();
		SetLookDirection(actionPosition[4]);
		float time_wait = Random.Range(1.5f, 2f);
		t_wait = 0f;
		while (time_wait > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		deckHouse.OpenDeckDoor();
		GotoRunningLinerNoNormalize(actionPosition[5], false, runSpeed);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		time_wait = Random.Range(20f, 30f);
		t_wait = 0f;
		while (time_wait > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		SetLookDirection(actionPosition[4]);
		GotoRunningLinerNoNormalize(actionPosition[4], false, runSpeed);
		yield return null;
		deckHouse.CloseDeckDoor();
		SetLookDirection(actionPosition[3]);
		t_wait = 0f;
		while (0.5f > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		deckHouse.OpenDoor();
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3], false, runSpeed);
		yield return null;
		deckHouse.CloseDoor();
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0], false, runSpeed);
		yield return null;
		deckHouse.CloseDoor();
		SetLookDirection(exitPosition);
		GotoRunningLinerNoNormalize(exitPosition);
		yield return null;
		actionType = HydrangeaTemple.ActionType.END;
	}

	protected IEnumerator _ActionToDeck(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		SetPosition(actionPosition[0]);
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[4], false, runSpeed);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		float time_wait = Random.Range(20f, 30f);
		float t_wait = 0f;
		while (time_wait > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1], false, runSpeed);
		yield return null;
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0], false, runSpeed);
		yield return null;
		SetLookDirection(exitPosition);
		GotoRunningLinerNoNormalize(exitPosition);
		yield return null;
		actionType = HydrangeaTemple.ActionType.END;
	}
}
