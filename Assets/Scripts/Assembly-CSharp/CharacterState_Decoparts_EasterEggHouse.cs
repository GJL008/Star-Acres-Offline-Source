using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_EasterEggHouse : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private EasterEggHouse.RoutineParam routineParam;

	public CharacterState_Decoparts_EasterEggHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_EasterEggHouse)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((EasterEggHouse)decoparts).Finish(routineParam.useFlag);
			animeManager.SetActiveShadow(true);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		SetPosition(defaultPosition);
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		((EasterEggHouse)decoparts).ResetDoor();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		animeManager.SetActiveShadow(true);
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (EasterEggHouse.RoutineParam)param_;
		EasterEggHouse decoHouse = (EasterEggHouse)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 thresholdPosition = decoparts.transform.localPosition + routineParam.thresholdPoint;
		Vector3 stayPosition = decoparts.transform.localPosition + routineParam.stayPoint;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		decoHouse.RequestLockAnimation(true);
		while (decoHouse.IsAnimating())
		{
			yield return null;
		}
		decoHouse.OpenDoor();
		animeManager.SetActiveShadow(false);
		Vector3[] stairs = decoHouse.getStairsPos();
		if (Random.Range(0, 100) < 50 && stairs.Length > 1)
		{
			for (int i = 0; i < stairs.Length; i++)
			{
				PlayJumpMotionAsync(stairs[i], 14.4f, 0.3f);
				yield return null;
			}
			PlayJumpMotionAsync(decoHouse.getJumpPosition(), routineParam.jumpSpeed, routineParam.jumpHeight);
			yield return null;
			GotoRunningLinerNoNormalize(stayPosition);
			yield return null;
		}
		else if (Random.Range(0, 100) < 80 && stairs.Length > 1)
		{
			PlayJumpMotionAsync(stairs[stairs.Length - 1], 10.8f, 0.4f);
			yield return null;
			PlayJumpMotionAsync(decoHouse.getJumpPosition(), routineParam.jumpSpeed, routineParam.jumpHeight);
			yield return null;
			GotoRunningLinerNoNormalize(stayPosition);
			yield return null;
		}
		else
		{
			PlayJumpMotionAsync(decoHouse.getLandingPosition(), 10.8f, 0.1f);
			yield return null;
			PlayJumpMotionAsync(decoHouse.getJumpPosition(), routineParam.jumpSpeed, routineParam.jumpHeight);
			yield return null;
		}
		decoHouse.CloseDoor();
		decoHouse.RequestLockAnimation(false);
		if (character.transform.localPosition != stayPosition)
		{
			SetPosition(stayPosition);
		}
		playing = true;
		animeManager.Play(CharaAnime.Sit);
		Vector3 sitDownPosition = character.transform.localPosition;
		sitDownPosition += Vector3.forward * 0.1f;
		SetPosition(sitDownPosition);
		UpdateCharacterDivision(false);
		RunAsyncAndBlockedResume(_FirstStayAnimation(routineParam.stayAnimTime));
		yield return null;
		int stayCount = Random.Range(routineParam.minStayCount, routineParam.maxStayCount);
		while (stayCount > 0 && !RequestingAbort())
		{
			RunAsyncAndBlockedResume(_StayAnimation(routineParam.stayAnimTime));
			yield return null;
			stayCount--;
		}
		decoHouse.RequestLockAnimation(true);
		while (decoHouse.IsAnimating() || !decoHouse.CanExitRoom())
		{
			yield return null;
		}
		Vector3 sitUpPosition = character.transform.localPosition;
		sitUpPosition += Vector3.back * 0.1f;
		SetPosition(sitUpPosition);
		playing = false;
		decoHouse.OpenDoor();
		GotoWalkLinerNoNormalize(decoHouse.getJumpPosition());
		yield return null;
		SetPosition(decoHouse.getJumpPosition() + new Vector3(0f, 0f, -0.01f));
		SetLookDirection(entryPosition);
		animeManager.SetActiveShadow(false);
		PlayJumpMotionAsync(entryPosition, 7.2f, 0.01f);
		yield return null;
		animeManager.SetActiveShadow(true);
		decoHouse.CloseDoor();
		decoHouse.RequestLockAnimation(false);
		switch (Random.Range(0, 4))
		{
		case 0:
			PlayAnimeAsync(CharaAnime.Glad);
			yield return null;
			break;
		case 1:
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
			break;
		case 2:
			PlayAnimeAsync(CharaAnime.Tumble);
			yield return null;
			PlayAnimeAsync(CharaAnime.Surprise);
			yield return null;
			break;
		}
	}

	protected IEnumerator _FirstStayAnimation(float animTime)
	{
		EasterEggHouse decoHouse = (EasterEggHouse)decoparts;
		float now = 0f;
		decoHouse.PlayTapAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		yield return new WaitForSeconds(1f);
	}

	protected IEnumerator _StayAnimation(float animTime)
	{
		EasterEggHouse decoHouse = (EasterEggHouse)decoparts;
		float now = 0f;
		decoHouse.PlayAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		yield return new WaitForSeconds(Random.Range(0.1f, 0.5f));
	}

	private void UpdateCharacterDivision(bool IsEnteringRoom)
	{
		if (IsEnteringRoom)
		{
			character.SetBack();
			if (objManager.TurnFlag)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
		}
		else
		{
			character.SetFront();
			if (objManager.TurnFlag)
			{
				character.SetRight();
			}
			else
			{
				character.SetLeft();
			}
		}
	}
}
