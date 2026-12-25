using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_StarFesTelescope : CharacterState_DecopartsBase
{
	private StarFesTelescope.RoutineParam param;

	public CharacterState_Decoparts_StarFesTelescope(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_StarFesTelescope)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((StarFesTelescope)decoparts).Finish(param.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		param = (StarFesTelescope.RoutineParam)_param;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPoint = basePosition + param.entryPoint;
		Vector3 sitEndPoint = basePosition + param.sitPoint;
		character.SetFront();
		SetDirection();
		GotoWalkLinerNoNormalize(sitEndPoint);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Crouch);
		WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
		yield return null;
		GotoWalkLiner(entryPoint);
		yield return null;
	}
}
