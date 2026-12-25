using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Merry : CharacterState_DecopartsBase
{
	private Merry merry;

	private Merry.RoutineParam param;

	public CharacterState_Decoparts_Merry(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Merry)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			merry.Finish(param.useMask);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			merry.Finish(param.useMask);
		}
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		merry = (Merry)decoparts;
		param = (Merry.RoutineParam)_param;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPoint = basePosition + param.entryPoint;
		Vector3 sitEndPoint = basePosition + param.sitPoint;
		character.SetFront();
		SetDirection();
		GotoWalkLinerNoNormalize(sitEndPoint);
		yield return null;
		merry.RequestPlayBGM();
		yield return null;
		merry.PlayMerryAnimation(param.animName);
		yield return null;
		int random = param.sleepPro;
		character.Direction = ((entryPoint.x < sitEndPoint.x) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		if (Random.Range(0, 100) > random)
		{
			animeManager.Play(CharaAnime.GladMute, 3);
			WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
			yield return null;
		}
		else
		{
			Vector3 pos = GetPosition();
			SetLookDirectionLR(decoparts.transform.localPosition, true);
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sleeping);
			WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
			yield return null;
		}
		GotoWalkLiner(entryPoint);
		yield return null;
	}
}
