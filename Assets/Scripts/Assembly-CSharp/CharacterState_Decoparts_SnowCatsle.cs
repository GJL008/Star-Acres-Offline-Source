using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SnowCatsle : CharacterState_DecopartsBase
{
	private SnowCatsle snowCatsle;

	private SnowCatsle.RoutineParam param;

	public CharacterState_Decoparts_SnowCatsle(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SnowCatsle)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((SnowCatsle)decoparts).Finish(param.useMask);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		snowCatsle.Finish(param.useMask);
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		param = (SnowCatsle.RoutineParam)_param;
		snowCatsle = (SnowCatsle)decoparts;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + param.entryPoint;
		Vector3 actionPosition = basePosition + param.actionPoint;
		character.SetFront();
		SetDirection();
		GotoWalkLinerNoNormalize(actionPosition);
		yield return null;
		int random = param.sleepPro;
		if (param.fixedFlag)
		{
			int term_count = Random.Range(param.minTermCount, param.maxTermCount);
			for (int term_playCount = 0; term_playCount < term_count; term_playCount++)
			{
				if (RequestingAbort())
				{
					break;
				}
				SetLookDirection(decoparts.GetCenter());
				PlayAnimeAsync(CharaAnime.Pickup);
				yield return null;
				int action_count = Random.Range(param.minActionCount, param.maxActionCount);
				for (int action_playCount = 0; action_playCount < action_count; action_playCount++)
				{
					if (RequestingAbort())
					{
						break;
					}
					SetLookDirection(decoparts.GetCenter());
					PlayAnimeAsync(CharaAnime.Put);
					yield return null;
				}
			}
		}
		else if (Random.Range(0, 100) > random)
		{
			animeManager.PlayLoop(CharaAnime.Crouch);
			WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
			yield return null;
		}
		else
		{
			Vector3 pos = GetPosition();
			SetLookDirectionLR(decoparts.transform.localPosition, true);
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			animeManager.PlayLoop(CharaAnime.SleepingOpenEye);
			WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
			yield return null;
		}
		GotoWalkLiner(entryPosition);
		yield return null;
	}
}
