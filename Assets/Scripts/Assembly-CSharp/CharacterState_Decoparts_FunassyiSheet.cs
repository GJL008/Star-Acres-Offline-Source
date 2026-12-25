using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FunassyiSheet : CharacterState_DecopartsBase
{
	private int sleepIndex = -1;

	public CharacterState_Decoparts_FunassyiSheet(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FunassyiSheet)
	{
	}

	public override void OnFinished()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		base.OnFinished();
		((FunassyiSheet)decoparts).Finish(sleepIndex);
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		FunassyiSheet.RoutineParam routineParam = (FunassyiSheet.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		sleepIndex = routineParam.index;
		FunassyiSheet sheet = decoparts.GetComponent<FunassyiSheet>();
		Vector3 revision = new Vector3(0f, 0f, -0.5f);
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 middlePosition = basePosition + routineParam.middlePoint;
		Vector3 toPosition = basePosition + routineParam.sleepPoint + revision;
		Vector3 sitPosition = basePosition + routineParam.sitPoint + revision;
		SetPosition(CharacterStateBase.NormalizePosition(GetPosition()) + revision);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		KeepGotoNoNormalize(toPosition);
		yield return null;
		SetDirection(Random.value < 0.5f);
		playing = true;
		if (Random.value < routineParam.sleepRate)
		{
			sheet.PlaySE();
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			PlaySleepingAnimeWithRequestingAbort(Random.Range(routineParam.minSleepTime, routineParam.maxSleepTime));
			yield return null;
			PlayAnimeAsync(CharaAnime.SleepEnd);
			yield return null;
		}
		else
		{
			sheet.PlaySE();
			SetPosition(toPosition);
			switch (Random.Range(0, 10))
			{
			case 0:
			case 1:
			case 2:
				animeManager.SetActiveShadow(false);
				PlayAnimeAndMoveAsync(CharaAnime.Sit2, sitPosition, -1f);
				yield return null;
				break;
			case 7:
				PlayAnimeAsync(CharaAnime.FunassyiJumpNyanko);
				yield return null;
				break;
			case 8:
				PlayAnimeAsync(CharaAnime.FunassyiPoseNyanko);
				yield return null;
				break;
			case 9:
				PlayAnimeAsync(CharaAnime.FunassyiHeadBangingNyanko);
				yield return null;
				break;
			default:
				animeManager.SetActiveShadow(false);
				PlayAnimeAndMoveAsync(CharaAnime.SitShake, sitPosition, -1f);
				yield return null;
				break;
			}
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSleepTime, routineParam.maxSleepTime));
			yield return null;
			SetLookDirectionLR(fromPosition);
		}
		playing = false;
		animeManager.SetActiveShadow(true);
		GotoWalkLinerNoNormalize(middlePosition);
		yield return null;
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
