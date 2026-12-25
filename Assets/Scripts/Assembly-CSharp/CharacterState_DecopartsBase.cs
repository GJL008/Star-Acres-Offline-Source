using System.Collections;
using UnityEngine;

public class CharacterState_DecopartsBase : CharacterStateBase
{
	protected ObjectManager objManager;

	protected DecopartsManager decoparts;

	protected bool playing;

	public CharacterState_DecopartsBase(Character chara, CharacterAnimeManager anime, CharacterState state)
		: base(chara, anime, state, CharacterStateType.Play)
	{
		RoutineTraits = Character.ROUTINE_TRAITS.DelayMovedState;
		RegisterInterrupt(_DecopartsIsMoving, OnDecopartsMoving);
	}

	private bool _DecopartsIsMoving()
	{
		if (objManager == null)
		{
			return false;
		}
		return !objManager.IsFixed();
	}

	public override void OnFinished()
	{
		int num = 0;
		if (decoparts != null)
		{
			num = GetExtraUseInterval();
		}
		character.LastUseDecopartsTime = GameController.GetAfterTime(num);
	}

	public virtual int GetExtraUseInterval()
	{
		return decoparts.extraUseInterval;
	}

	protected void SetDirection(bool reverse = false)
	{
		if (!(objManager == null))
		{
			if (objManager.TurnFlag ^ reverse)
			{
				character.SetRight();
			}
			else
			{
				character.SetLeft();
			}
		}
	}

	protected virtual IEnumerator OnDecopartsMoving()
	{
		SetPosition(CharacterStateBase.NormalizePosition(GetPosition()));
		if (playing)
		{
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
		}
		character.LastUseDecopartsTime = GameController.GetNowTime();
		QuitCurrentState();
		yield return null;
	}

	protected virtual IEnumerator DecopartsRoutine(object param, bool resumed)
	{
		yield break;
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		DecopartsManager.Param param = param_ as DecopartsManager.Param;
		decoparts = param.manager;
		objManager = decoparts.gameObject.GetComponent<ObjectManager>();
		RunAsyncAndBlockedResume(DecopartsRoutine(param.param, resumed), TapReactionContext.CreateImmediate(TapReaction));
		yield return null;
		QuitCurrentState();
		yield return null;
	}

	protected virtual void TapReaction()
	{
	}

	protected Vector3 TransformPoint(Vector3 p)
	{
		return decoparts.TransformPoint(p);
	}

	protected Vector3[] TransformPoint(Vector3[] p)
	{
		return decoparts.TransformPoint(p);
	}

	public Vector3 InverseTransformPoint(Vector3 p)
	{
		return decoparts.InverseTransformPoint(p);
	}

	protected void WaitForSecondWithRequestingAbort(float s)
	{
		RunAsyncAndBlockedResume(_WaitForSecondWithRequestingAbort(s));
	}

	private IEnumerator _WaitForSecondWithRequestingAbort(float s)
	{
		while (s > 0f)
		{
			s -= Time.deltaTime;
			if (RequestingAbort())
			{
				break;
			}
			yield return null;
		}
	}
}
