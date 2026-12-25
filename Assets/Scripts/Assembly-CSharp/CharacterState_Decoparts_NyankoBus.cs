using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_NyankoBus : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private NyankoBus.RoutineParam routineParam;

	public CharacterState_Decoparts_NyankoBus(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_NyankoBus)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((NyankoBus)decoparts).Finish(routineParam.useFlag);
			animeManager.SetActiveShadow(true);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
			((NyankoBus)decoparts).ResetDoor();
			((NyankoBus)decoparts).ResetParam();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		animeManager.SetActiveShadow(true);
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		NyankoBus nyankoBus = (NyankoBus)decoparts;
		routineParam = nyankoBus.Assign(character);
		if (routineParam == null)
		{
			yield break;
		}
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + routineParam.entryPoint;
		Vector3 middlePosition = basePosition + routineParam.middlePoint;
		Vector3 jumpPosition = basePosition + routineParam.jumpPoint;
		Vector3 actionPosition = basePosition + routineParam.actionPoint;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		nyankoBus.RequestLockAnimation(true);
		while (nyankoBus.IsAnimating())
		{
			yield return null;
		}
		nyankoBus.OpenDoor();
		SetLookDirection(middlePosition);
		GotoWalkLinerNoNormalize(middlePosition);
		yield return null;
		nyankoBus.PlayRandomSE();
		SetLookDirection(jumpPosition);
		animeManager.SetActiveShadow(false);
		PlayJumpMotionAsync(jumpPosition, 7.2f, 0.01f);
		yield return null;
		animeManager.SetActiveShadow(true);
		nyankoBus.CloseDoor();
		nyankoBus.RequestLockAnimation(false);
		playing = true;
		if (routineParam.standing)
		{
			GotoWalkLinerNoNormalize(actionPosition);
			yield return null;
			Character.DIRECTION standDirection = (Character.DIRECTION)(((jumpPosition.x < actionPosition.x) ? 1 : 0) | 0);
			character.Direction = standDirection;
			animeManager.Play(CharaAnime.Wait);
		}
		else
		{
			Vector3 sitMiddlePosition = Vector3.Lerp(jumpPosition, actionPosition, routineParam.actionStartTiming);
			KeepGotoNoNormalize(sitMiddlePosition);
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(jumpPosition.x < actionPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			animeManager.Play(CharaAnime.Sitdown);
			float t = 0f;
			float time = routineParam.actionTime;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(jumpPosition, actionPosition, t / time));
				yield return null;
			}
			character.Direction = sitDirection;
			int num = Random.Range(0, 2);
			if (num == 1)
			{
				animeManager.PlayLoop(CharaAnime.Sit);
			}
			else
			{
				animeManager.PlayLoop(CharaAnime.SitSide_ShakeHand);
			}
		}
		RunAsyncAndBlockedResume(_FirstStayAnimation(routineParam.stayAnimTime));
		yield return null;
		int stayCount = Random.Range(routineParam.minStayCount, routineParam.maxStayCount);
		while (stayCount > 0 && !RequestingAbort())
		{
			RunAsyncAndBlockedResume(_StayAnimation(routineParam.stayAnimTime));
			yield return null;
			stayCount--;
		}
		nyankoBus.RequestLockAnimation(true);
		while (nyankoBus.IsAnimating() || !nyankoBus.CanExitRoom())
		{
			yield return null;
		}
		if (routineParam.standing)
		{
			GotoWalkLinerNoNormalize(jumpPosition);
			yield return null;
		}
		else
		{
			Vector3 sitUpPosition = character.transform.localPosition;
			sitUpPosition += Vector3.back * 0.01f;
			SetPosition(sitUpPosition);
			GotoWalkLinerNoNormalize(jumpPosition);
			yield return null;
		}
		playing = false;
		nyankoBus.OpenDoor();
		animeManager.SetActiveShadow(false);
		SetLookDirection(middlePosition);
		PlayJumpMotionAsync(middlePosition, 7.2f, 0.1f);
		yield return null;
		animeManager.SetActiveShadow(true);
		nyankoBus.CloseDoor();
		nyankoBus.RequestLockAnimation(false);
		switch (Random.Range(0, 4))
		{
		case 0:
			PlayAnimeAsync(CharaAnime.GladMute, 3);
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
		GotoWalkLinerNoNormalize(entryPosition);
		yield return null;
		nyankoBus.ExitDeco(routineParam.entryNo);
	}

	protected IEnumerator _FirstStayAnimation(float animTime)
	{
		NyankoBus decoHouse = (NyankoBus)decoparts;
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
		NyankoBus decoHouse = (NyankoBus)decoparts;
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
