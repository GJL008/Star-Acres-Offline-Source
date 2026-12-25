using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_SchoolGate : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private SchoolGate.RoutineParam routineParam;

	private SchoolGate.ActionType actionType;

	public CharacterState_Decoparts_SchoolGate(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SchoolGate)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((SchoolGate)decoparts).Finish(routineParam.entryIndex);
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
			((SchoolGate)decoparts).Finish();
		}
		RestoreShadow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (SchoolGate.RoutineParam)param_;
		SchoolGate sakuraPond = (SchoolGate)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		List<Vector3> actionPosition = routineParam.actionPoint;
		int actionNum = actionPosition.Count;
		for (int i = 0; i < actionNum; i++)
		{
			actionPosition[i] = decoparts.transform.localPosition + actionPosition[i];
		}
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		int entryIndex = routineParam.entryIndex;
		if (entryIndex == 0 || entryIndex == 1)
		{
			actionType = SchoolGate.ActionType.WALK;
		}
		else
		{
			actionType = SchoolGate.ActionType.END;
		}
		while (true)
		{
			if (actionType == SchoolGate.ActionType.WALK)
			{
				RunAsyncAndBlockedResume(_ActionWalk(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == SchoolGate.ActionType.END)
			{
				break;
			}
			yield return null;
		}
	}

	protected IEnumerator _ActionWalk(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		((SchoolGate)decoparts).GateOpen();
		if (actionPosition != null)
		{
			SetLookDirection(actionPosition[0]);
			GotoWalkLinerNoNormalize(actionPosition[0]);
			yield return null;
		}
		SetLookDirection(exitPosition);
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
		actionType = SchoolGate.ActionType.END;
	}
}
