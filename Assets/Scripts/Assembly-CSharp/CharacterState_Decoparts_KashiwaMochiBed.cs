using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_KashiwaMochiBed : CharacterState_DecopartsBase
{
	private KashiwaMochiBed mochi;

	private KashiwaMochiBed.RoutineParam param;

	public CharacterState_Decoparts_KashiwaMochiBed(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_KashiwaMochiBed)
	{
	}

	public override void OnFinished()
	{
		if (mochi != null)
		{
			mochi.Finish();
		}
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		mochi.CloseBed();
		mochi.Finish();
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		param = (KashiwaMochiBed.RoutineParam)param_;
		mochi = (KashiwaMochiBed)decoparts;
		GotoRunningLinerNoNormalize(param.layStartPoint);
		yield return null;
		mochi.OpenBed();
		SetLookDirection(param.layPoint);
		PlayAnimeAndMoveAsync(CharaAnime.Sleeping, param.layPoint, mochi.sittingTime);
		yield return null;
		PlayLoop(CharaAnime.Sleeping);
		float layTime = Random.Range(mochi.minLayTime, mochi.maxLayTime);
		WaitForSecondWithRequestingAbort(layTime);
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Sleeping, param.layEndPoint, mochi.sittingTime);
		yield return null;
		mochi.CloseBed();
		GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
		mochi.Finish();
	}
}
