using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Tent : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	public CharacterState_Decoparts_Tent(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Tent)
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
			((Tent)decoparts).Finish();
		}
		animeManager.SetActiveShadow(true);
		((Tent)decoparts).ResetDoor();
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		Tent.RoutineParam routineParam = (Tent.RoutineParam)param_;
		Tent tent = (Tent)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 thresholdPosition = decoparts.transform.localPosition + routineParam.thresholdPoint;
		Vector3 stayPosition = decoparts.transform.localPosition + routineParam.stayPoint;
		Vector3 slidingEndPosition = decoparts.transform.localPosition + routineParam.slidingEndPoint;
		Vector3 tentExitPosition = decoparts.transform.localPosition + routineParam.tentExitPoint;
		Vector3 crouchPosition = decoparts.transform.localPosition + routineParam.crouchPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		playing = true;
		UpdateCharacterDivision(true);
		tent.OpenDoor();
		SetLookDirection(slidingEndPosition);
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
		GotoTumbleLiner(slidingEndPosition, false);
		yield return null;
		tent.CloseDoor();
		animeManager.SetActiveShadow(false);
		animeManager.PlayLoop(CharaAnime.Sit);
		SetPosition(stayPosition);
		UpdateCharacterDivision(false);
		SetLookDirection(exitPosition);
		RunAsyncAndBlockedResume(_FirstStayAnimation(routineParam.stayAnimTime));
		yield return null;
		while (tent.IsAnimating())
		{
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Crouch);
		float now_a = 0f;
		float limit_a = routineParam.crouchTime;
		while (now_a < limit_a)
		{
			now_a += Time.deltaTime;
			Vector3 position2 = Vector3.Lerp(stayPosition, tentExitPosition, now_a / limit_a);
			SetPosition(position2);
			yield return null;
		}
		SetPosition(tentExitPosition);
		tent.OpenDoor();
		SetPosition(crouchPosition);
		float now_w = 0f;
		float limit_w = routineParam.crouchWaitTime;
		while (now_w < limit_w)
		{
			now_w += Time.deltaTime;
			yield return null;
		}
		yield return null;
		playing = false;
		if (decoparts != null)
		{
			tent.Finish();
		}
		animeManager.SetActiveShadow(true);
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

	protected IEnumerator _FirstStayAnimation(float animTime)
	{
		float now = 0f;
		while (now < animTime && !RequestingAbort())
		{
			now += Time.deltaTime;
			yield return null;
		}
		yield return new WaitForSeconds(1f);
	}
}
