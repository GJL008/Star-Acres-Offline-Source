using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_ToyPiano : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	public CharacterState_Decoparts_ToyPiano(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_ToyPiano)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(defaultPosition);
		RestoreShadow();
		base.OnFinished();
		if (decoparts != null)
		{
			((ToyPiano)decoparts).Finish();
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		playing = false;
		if (decoparts != null)
		{
			((ToyPiano)decoparts).Finish();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		ToyPiano.RoutineParam routineParam = (ToyPiano.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		ToyPiano piano = (ToyPiano)decoparts;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 middlePosition = basePosition + routineParam.middlePoint;
		Vector3 toPosition = basePosition + routineParam.playPoint;
		playing = true;
		ObjectManager objectManager = routineParam.objectManager;
		GotoRunningLinerNoNormalize(middlePosition);
		yield return null;
		HideShadow();
		UpdateCharacterDivision(true);
		Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 2);
		character.Direction = sitDirection;
		SetPosition(toPosition);
		animeManager.Play(CharaAnime.Sit);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Piano);
		EL_Singleton<SoundManager>.GetInstance().Play(piano.GetSE());
		float maxTime = ((!(EL_Singleton<SoundManager>.GetInstance().GetSELength(piano.GetSE()) > 0f)) ? 29.3f : EL_Singleton<SoundManager>.GetInstance().GetSELength(piano.GetSE()));
		EL_Singleton<SoundManager>.GetInstance().FadeToLowVolumeBGM(1f);
		float se_t = 0f;
		while (se_t < maxTime && !RequestingAbort())
		{
			se_t += Time.deltaTime;
			yield return null;
		}
		if (RequestingAbort())
		{
			EL_Singleton<SoundManager>.GetInstance().StopSE(piano.GetSE());
		}
		EL_Singleton<SoundManager>.GetInstance().FadeToDefaultVolumeBGM(1f);
		SetLookDirectionLR(fromPosition);
		SetPosition(middlePosition);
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
