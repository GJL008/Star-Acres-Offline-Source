using System.Collections;
using UnityEngine;

public class CharacterState_GotoDecoparts : CharacterStateBase
{
	public new class Param
	{
		public ObjectManager Obj;

		public Vector3? Offset;

		public Param(ObjectManager obj, Vector3? offset = null)
		{
			Obj = obj;
			Offset = offset;
		}
	}

	private object busyInterruptHandle;

	private Vector3 entryPoint = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);

	private int entryPointIndex = -1;

	private DecopartsManager decoparts;

	public CharacterState_GotoDecoparts(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.GotoDecoparts, CharacterStateType.Free)
	{
		RoutineTraits = Character.ROUTINE_TRAITS.DelayMovedState;
		RegisterInterrupt(base.RequestingAbort, _AbortRoutine);
		busyInterruptHandle = RegisterInterruptImmediateAction(_IsBusyAndVisiable, _FaildUse);
	}

	private bool _IsBusy()
	{
		if (decoparts == null || entryPointIndex == -1)
		{
			return false;
		}
		return decoparts.IsAllBusy() || decoparts.IsBusyByEntryPoint(entryPointIndex);
	}

	private bool _GetNearEntryPoint(out Vector3 entryPoint)
	{
		entryPoint = Vector3.zero;
		if (decoparts == null || decoparts.IsAllBusy())
		{
			return false;
		}
		if (!decoparts.IsReady())
		{
			return false;
		}
		Vector3[] entryPoints = decoparts.GetEntryPoints();
		Vector3 vector = GetPosition() - decoparts.transform.localPosition;
		float num = float.MaxValue;
		Vector3 vector2 = Vector3.zero;
		int num2 = -1;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			if (decoparts.IsBusyByEntryPoint(i))
			{
				continue;
			}
			Vector3 vector3 = entryPoints[i];
			float sqrMagnitude = (vector - vector3).sqrMagnitude;
			if (!(sqrMagnitude > num))
			{
				vector2 = vector3;
				num = sqrMagnitude;
				num2 = i;
				if (decoparts.UsedQueueSystem())
				{
					break;
				}
			}
		}
		if (num == float.MaxValue)
		{
			return false;
		}
		entryPoint = vector2;
		entryPointIndex = num2;
		return true;
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		Param param = (Param)param_;
		if (param.Obj == null)
		{
			QuitCurrentState();
			yield return null;
		}
		decoparts = param.Obj.GetComponent<DecopartsManager>();
		if (decoparts == null)
		{
			QuitCurrentState();
			yield return null;
		}
		decoparts.AquireGotoDecoparts();
		if (!decoparts.CanUsing())
		{
			QuitCurrentState();
			yield return null;
		}
		if (!decoparts.IsWearingEnable() && character.m_AccessoryManager.CanUnset())
		{
			QuitCurrentState();
			yield return null;
		}
		if (decoparts.UsedQueueSystem())
		{
			RegisterInterruptImmediateAction(_IsBusy, base.ResetMove);
		}
		RegisterMoveTarget(param.Obj);
		do
		{
			entryPointIndex = -1;
			if (param.Offset.HasValue)
			{
				entryPoint = param.Offset.Value;
				param.Offset = null;
			}
			else if (!_GetNearEntryPoint(out entryPoint))
			{
				UnregisterMoveTarget();
				RunAsyncAndBlockedResume(_NoUseRoutine());
				yield return null;
			}
			GotoRunning(param.Obj, entryPoint);
			yield return null;
			if (IsObjectDestroyed())
			{
				PlayAnimeAsync(CharaAnime.Angry);
				QuitCurrentState();
				yield return null;
			}
		}
		while ((entryPointIndex != -1 && decoparts.IsBusyByEntryPoint(entryPointIndex)) || !IsAdjusted(decoparts.transform.localPosition + entryPoint));
		character.Escaping = false;
		UnregisterMoveTarget();
		ResetUseDecoparsTime();
		if (!RequestingAbort())
		{
			TryUseDecoparts();
		}
		QuitCurrentState();
	}

	public IEnumerator _AbortRoutine()
	{
		if (IsNextStateWorking())
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
		}
		QuitCurrentState();
	}

	public bool _IsBusyAndVisiable()
	{
		return base.MoveOnLastLinear && _IsBusy();
	}

	private void _FaildUse()
	{
		ResetMove();
		entryPointIndex = -1;
	}

	public IEnumerator _NoUseRoutine()
	{
		if (decoparts == null || Random.Range(0, 100) < base.Param.AngryInNouseDecoparts)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
		}
		if (Random.Range(0, 100) < base.Param.SleepInNouseDecoparts && DoesPossiableSleep())
		{
			ChangeState(CharacterState.Sleep);
		}
		else
		{
			QuitCurrentState();
		}
	}

	public override void OnFinished()
	{
		if (decoparts != null)
		{
			decoparts.ReleaseGotoDecoparts();
		}
		base.OnFinished();
	}
}
