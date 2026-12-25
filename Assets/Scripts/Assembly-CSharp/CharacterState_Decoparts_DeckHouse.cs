using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_DeckHouse : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private DeckHouse.RoutineParam routineParam;

	private DeckHouse.ActionType actionType;

	public CharacterState_Decoparts_DeckHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_DeckHouse)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((DeckHouse)decoparts).Finish(routineParam.entryIndex);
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
			((DeckHouse)decoparts).Finish();
		}
		RestoreShadow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (DeckHouse.RoutineParam)param_;
		DeckHouse sakuraPond = (DeckHouse)decoparts;
		defaultPosition = GetPosition();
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
			actionType = DeckHouse.ActionType.IN_HOUSE;
			break;
		case 2:
			actionType = DeckHouse.ActionType.IN_HOUSE_TO_DECK;
			break;
		case 1:
			actionType = DeckHouse.ActionType.DECK;
			break;
		default:
			actionType = DeckHouse.ActionType.END;
			break;
		}
		while (true)
		{
			if (actionType == DeckHouse.ActionType.IN_HOUSE)
			{
				RunAsyncAndBlockedResume(_ActionInHouse(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == DeckHouse.ActionType.IN_HOUSE_TO_DECK)
			{
				RunAsyncAndBlockedResume(_ActionInHouseToDeck(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == DeckHouse.ActionType.DECK)
			{
				RunAsyncAndBlockedResume(_ActionToDeck(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == DeckHouse.ActionType.END)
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
		GotoRunningLinerNoNormalize(actionPosition[1]);
		yield return null;
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2]);
		yield return null;
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3]);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		SetLookDirection(actionPosition[4]);
		float t_wait = 0f;
		while (0.5f > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		DeckHouse deckHouse = (DeckHouse)decoparts;
		deckHouse.OpenDoor();
		GotoRunningLinerNoNormalize(actionPosition[4]);
		yield return null;
		deckHouse.CloseDoor();
		GotoRunningLinerNoNormalize(actionPosition[5]);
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
		GotoRunningLinerNoNormalize(actionPosition[4]);
		yield return null;
		deckHouse.OpenDoor();
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3]);
		yield return null;
		deckHouse.CloseDoor();
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2]);
		yield return null;
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1]);
		yield return null;
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0]);
		yield return null;
		deckHouse.CloseDoor();
		SetLookDirection(exitPosition);
		GotoRunningLinerNoNormalize(exitPosition);
		yield return null;
		actionType = DeckHouse.ActionType.END;
	}

	protected IEnumerator _ActionInHouseToDeck(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		SetPosition(actionPosition[0]);
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1]);
		yield return null;
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2]);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		SetLookDirection(actionPosition[3]);
		float t_wait = 0f;
		while (0.5f > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		DeckHouse deckHouse = (DeckHouse)decoparts;
		deckHouse.OpenDoor();
		GotoRunningLinerNoNormalize(actionPosition[3]);
		yield return null;
		deckHouse.CloseDoor();
		SetLookDirection(actionPosition[4]);
		GotoRunningLinerNoNormalize(actionPosition[4]);
		yield return null;
		SetLookDirection(actionPosition[5]);
		float time_wait = Random.Range(1.5f, 2f);
		t_wait = 0f;
		while (time_wait > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		deckHouse.OpenDeckDoor();
		GotoRunningLinerNoNormalize(actionPosition[5]);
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
		GotoRunningLinerNoNormalize(actionPosition[4]);
		yield return null;
		deckHouse.CloseDeckDoor();
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3]);
		yield return null;
		SetLookDirection(actionPosition[2]);
		t_wait = 0f;
		while (0.5f > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		deckHouse.OpenDoor();
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2]);
		yield return null;
		deckHouse.CloseDoor();
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1]);
		yield return null;
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0]);
		yield return null;
		deckHouse.CloseDoor();
		SetLookDirection(exitPosition);
		GotoRunningLinerNoNormalize(exitPosition);
		yield return null;
		actionType = DeckHouse.ActionType.END;
	}

	protected IEnumerator _ActionToDeck(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		SetPosition(actionPosition[0]);
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1]);
		yield return null;
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2]);
		yield return null;
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[3]);
		yield return null;
		SetLookDirection(actionPosition[3]);
		GotoRunningLinerNoNormalize(actionPosition[4]);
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
		GotoRunningLinerNoNormalize(actionPosition[3]);
		yield return null;
		SetLookDirection(actionPosition[2]);
		GotoRunningLinerNoNormalize(actionPosition[2]);
		yield return null;
		SetLookDirection(actionPosition[1]);
		GotoRunningLinerNoNormalize(actionPosition[1]);
		yield return null;
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0]);
		yield return null;
		SetLookDirection(exitPosition);
		GotoRunningLinerNoNormalize(exitPosition);
		yield return null;
		actionType = DeckHouse.ActionType.END;
	}
}
