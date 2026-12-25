using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_SakuraBig : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private SakuraBig.RoutineParam routineParam;

	private SakuraBig.ActionType actionType;

	public CharacterState_Decoparts_SakuraBig(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SakuraBig)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((SakuraBig)decoparts).Finish(routineParam.entryIndex);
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
			((SakuraBig)decoparts).Finish(routineParam.entryIndex);
		}
		RestoreShadow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (SakuraBig.RoutineParam)param_;
		SakuraBig sakuraPond = (SakuraBig)decoparts;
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
			actionType = SakuraBig.ActionType.SIT_UNDER_TREE;
			break;
		case 2:
		case 3:
			actionType = SakuraBig.ActionType.SIT_TOP_TREE;
			break;
		case 4:
			actionType = SakuraBig.ActionType.JUMP_TOP_TREE;
			break;
		default:
			actionType = SakuraBig.ActionType.RUNNING;
			break;
		}
		while (true)
		{
			if (actionType == SakuraBig.ActionType.SIT_UNDER_TREE)
			{
				RunAsyncAndBlockedResume(_ActionSitUnderTree(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == SakuraBig.ActionType.SIT_TOP_TREE)
			{
				RunAsyncAndBlockedResume(_ActionSitTopTree(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == SakuraBig.ActionType.JUMP_TOP_TREE)
			{
				RunAsyncAndBlockedResume(_ActionJumpTopTree(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == SakuraBig.ActionType.RUNNING)
			{
				RunAsyncAndBlockedResume(_ActionRunning(entryPosition, actionPosition, exitPosition));
			}
			else if (actionType == SakuraBig.ActionType.END)
			{
				break;
			}
			yield return null;
		}
	}

	protected IEnumerator _ActionSitUnderTree(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0]);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sit);
		SetLookDirection(exitPosition);
		SetPosition(actionPosition[1]);
		float time_sit = Random.Range(20f, 60f);
		float t_sit = 0f;
		while (time_sit > t_sit)
		{
			t_sit += Time.deltaTime;
			yield return null;
		}
		SetPosition(actionPosition[0]);
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
		actionType = SakuraBig.ActionType.END;
	}

	protected IEnumerator _ActionSitTopTree(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0]);
		yield return null;
		SetLookDirection(actionPosition[1]);
		PlayJumpMotionAsync(actionPosition[1]);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sit);
		SetLookDirection(exitPosition);
		SetPosition(actionPosition[2]);
		float time_sit = Random.Range(20f, 60f);
		float t_sit = 0f;
		while (time_sit > t_sit)
		{
			t_sit += Time.deltaTime;
			yield return null;
		}
		SetPosition(actionPosition[1]);
		PlayJumpMotionAsync(exitPosition);
		yield return null;
		actionType = SakuraBig.ActionType.END;
	}

	protected IEnumerator _ActionJumpTopTree(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		SetLookDirection(actionPosition[0]);
		GotoRunningLinerNoNormalize(actionPosition[0]);
		yield return null;
		for (int i = 0; i < actionPosition.Count - 1; i++)
		{
			Vector3 jumpStartPosition = actionPosition[i];
			Vector3 jumpEndPosition = actionPosition[i + 1];
			SetLookDirection(jumpEndPosition);
			PlayJumpMotionAsync(jumpEndPosition);
			yield return null;
		}
		SetDirection(true);
		character.SetFront();
		int jumpCount = Random.Range(5, 10);
		SetDirection(true);
		character.SetFront();
		for (int j = 0; j < jumpCount; j++)
		{
			PlayJumpMotionAsync(actionPosition[2]);
			yield return null;
		}
		SetLookDirection(actionPosition[0]);
		PlayJumpMotionAsync(actionPosition[0]);
		yield return null;
		SetLookDirection(exitPosition);
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
		actionType = SakuraBig.ActionType.END;
	}

	protected IEnumerator _ActionRunning(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition)
	{
		int runCount = Random.Range(5, 10);
		for (int i = 0; i < runCount; i++)
		{
			foreach (Vector3 position in actionPosition)
			{
				SetLookDirection(position);
				GotoRunningLinerNoNormalize(position);
				yield return null;
			}
		}
		SetLookDirection(exitPosition);
		GotoRunningLinerNoNormalize(exitPosition);
		yield return null;
		actionType = SakuraBig.ActionType.END;
	}
}
