using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_GoalPost : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	public CharacterState_Decoparts_GoalPost(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_GoalPost)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(defaultPosition);
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (decoparts != null)
		{
			((GoalPost)decoparts).Finish();
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		GoalPost.RoutineParam routineParam = (GoalPost.RoutineParam)param_;
		GoalPost goalPost = (GoalPost)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 thresholdPosition = decoparts.transform.localPosition + routineParam.thresholdPoint;
		Vector3 stayPosition = decoparts.transform.localPosition + routineParam.stayPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		playing = true;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Run);
		float now = 0f;
		float limit = routineParam.thresholdPointReachTime;
		while (now < limit)
		{
			now += Time.deltaTime;
			Vector3 position = Vector3.Lerp(entryPosition, thresholdPosition, now / limit);
			SetPosition(position);
			yield return null;
		}
		yield return null;
		GotoTumbleLiner(stayPosition, false);
		yield return null;
		SetLookDirectionLR(decoparts.transform.localPosition);
		PlayAnimeAsync(CharaAnime.FarmCare);
		yield return null;
		playing = false;
		if (decoparts != null)
		{
			((GoalPost)decoparts).Finish();
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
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
