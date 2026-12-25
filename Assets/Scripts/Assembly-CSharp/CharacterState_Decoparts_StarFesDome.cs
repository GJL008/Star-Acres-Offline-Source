using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_StarFesDome : CharacterState_DecopartsBase
{
	private StarFesDome.RoutineParam param;

	public CharacterState_Decoparts_StarFesDome(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_StarFesDome)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((StarFesDome)decoparts).Finish(param.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		param = (StarFesDome.RoutineParam)_param;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPoint = basePosition + param.entryPoint;
		Vector3 sitEndPoint = basePosition + param.sitPoint;
		character.SetFront();
		SetDirection();
		if (param.type == 0)
		{
			GotoWalkLinerNoNormalize(sitEndPoint);
			yield return null;
			character.SetBack();
			SetDirection();
			animeManager.PlayLoop(CharaAnime.Crouch);
			WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
			yield return null;
		}
		else
		{
			foreach (Vector3 p in param.wayPoint)
			{
				GotoWalkLinerNoNormalize(p + basePosition);
				yield return null;
			}
			GotoWalkLinerNoNormalize(sitEndPoint);
			yield return null;
			Vector3 pos = GetPosition();
			SetLookDirectionLR(decoparts.transform.localPosition, true);
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			animeManager.PlayLoop(CharaAnime.SleepingOpenEye);
			WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
			yield return null;
			for (int i = param.wayPoint.Count - 1; i >= 0; i--)
			{
				GotoWalkLinerNoNormalize(param.wayPoint[i] + basePosition);
				yield return null;
			}
		}
		GotoWalkLiner(entryPoint);
		yield return null;
	}
}
