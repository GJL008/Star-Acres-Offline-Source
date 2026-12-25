using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_LoveObjet : CharacterState_DecopartsBase
{
	private LoveObjet.RoutineParam routineParam;

	public CharacterState_Decoparts_LoveObjet(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_LoveObjet)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((LoveObjet)decoparts).Finish(routineParam.useMask);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			((LoveObjet)decoparts).Finish(routineParam.useMask);
		}
		RestoreShadow();
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (LoveObjet.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 jumpPosition = basePosition + routineParam.jumpPoint;
		Vector3 toPosition = basePosition + routineParam.sitPoint;
		Vector3 offset = routineParam.offsetPoint;
		if (objManager.TurnFlag)
		{
			jumpPosition += offset;
			toPosition += offset;
		}
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.sitStartTiming);
		animeManager.SetActiveShadow(false);
		SetLookDirection(jumpPosition);
		PlayJumpMotionAsync(jumpPosition);
		yield return null;
		if (objManager.TurnFlag)
		{
			character.Direction = Character.DIRECTION.Left;
		}
		else
		{
			character.Direction = Character.DIRECTION.Right;
		}
		animeManager.Play(CharaAnime.Sitdown);
		float t = 0f;
		float time = routineParam.sitTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(jumpPosition, toPosition, t / time));
			yield return null;
		}
		SetPosition(toPosition);
		animeManager.PlayLoop(CharaAnime.Sit);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minActionTime, routineParam.maxActionTime));
		yield return null;
		animeManager.Play(CharaAnime.Situp);
		float t2 = 0f;
		float time2 = routineParam.sitTime;
		while (t2 < time2)
		{
			t2 += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, jumpPosition, t2 / time2));
			yield return null;
		}
		SetPosition(jumpPosition);
		SetLookDirection(fromPosition);
		PlayJumpMotionAsync(fromPosition);
		yield return null;
		animeManager.SetActiveShadow(true);
	}
}
