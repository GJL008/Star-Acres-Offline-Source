using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_SakuraAndPond : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private SakuraAndPond.RoutineParam routineParam;

	private SakuraAndPond.ActionType actionType;

	public CharacterState_Decoparts_SakuraAndPond(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SakuraAndPond)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((SakuraAndPond)decoparts).Finish(routineParam.entryIndex);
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
			((SakuraAndPond)decoparts).Finish(routineParam.entryIndex);
		}
		RestoreShadow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (SakuraAndPond.RoutineParam)param_;
		SakuraAndPond sakuraPond = (SakuraAndPond)decoparts;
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
		case 1:
			actionType = SakuraAndPond.ActionType.WALK_BRIDGE;
			break;
		case 2:
			actionType = SakuraAndPond.ActionType.JUMP_STONE;
			break;
		}
		while (true)
		{
			if (actionType == SakuraAndPond.ActionType.WALK_BRIDGE)
			{
				RunAsyncAndBlockedResume(_ActionWalkBridge(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == SakuraAndPond.ActionType.JUMP_STONE)
			{
				RunAsyncAndBlockedResume(_ActionJumpStone(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == SakuraAndPond.ActionType.END)
			{
				break;
			}
			yield return null;
		}
	}

	protected IEnumerator _ActionWalkBridge(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		foreach (Vector3 actionPoint in actionPosition)
		{
			SetLookDirection(actionPoint);
			GotoWalkLinerNoNormalize(actionPoint);
			yield return null;
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
		actionType = SakuraAndPond.ActionType.END;
	}

	protected IEnumerator _ActionJumpStone(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0]);
		yield return null;
		SetDirection(true);
		character.SetFront();
		for (int i = 0; i < actionPosition.Count - 1; i++)
		{
			Vector3 jumpStartPosition = actionPosition[i];
			Vector3 jumpEndPosition = actionPosition[i + 1];
			PlayJumpMotionAsync(jumpEndPosition);
			yield return null;
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
		actionType = SakuraAndPond.ActionType.END;
	}
}
