using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_WeddingPiano : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	public CharacterState_Decoparts_WeddingPiano(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_WeddingPiano)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(defaultPosition);
		RestoreShadow();
		base.OnFinished();
		if (decoparts != null)
		{
			((WeddingPiano)decoparts).Finish();
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		playing = false;
		if (decoparts != null)
		{
			((WeddingPiano)decoparts).Finish();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		WeddingPiano.RoutineParam routineParam = (WeddingPiano.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		WeddingPiano piano = (WeddingPiano)decoparts;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.playPoint;
		playing = true;
		ObjectManager objectManager = routineParam.objectManager;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.sitStartTimings);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		UpdateCharacterDivision(true);
		Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 0);
		character.Direction = sitDirection;
		animeManager.Play(CharaAnime.Sitdown);
		animeManager.SetActiveShadow(false);
		float t = 0f;
		float time = routineParam.sitTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
			yield return null;
		}
		animeManager.Play(CharaAnime.Sit);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Piano);
		SetPosition(toPosition);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.WEDDINGPIANO);
		EL_Singleton<SoundManager>.GetInstance().FadeToLowVolumeBGM(1f);
		float se_t = 0f;
		while (se_t < 43f && !RequestingAbort())
		{
			se_t += Time.deltaTime;
			yield return null;
		}
		if (RequestingAbort())
		{
			EL_Singleton<SoundManager>.GetInstance().StopSE(SoundManager.SE.WEDDINGPIANO);
		}
		EL_Singleton<SoundManager>.GetInstance().FadeToDefaultVolumeBGM(1f);
		SetLookDirectionLR(fromPosition);
		animeManager.Play(CharaAnime.Situp);
		float t_up = 0f;
		float time_up = routineParam.sitTime;
		while (t_up < time_up)
		{
			t_up += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, middlePosition, t_up / time_up));
			yield return null;
		}
		SetPosition(middlePosition);
		animeManager.SetActiveShadow(true);
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
		playing = false;
	}

	private void UpdateCharacterDivision(bool IsEnteringRoom)
	{
		if (IsEnteringRoom)
		{
			character.SetBack();
			if (objManager.TurnFlag)
			{
				character.SetRight();
			}
			else
			{
				character.SetLeft();
			}
		}
		else
		{
			character.SetFront();
			if (objManager.TurnFlag)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
		}
	}
}
