using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_EnterCloudHouse : CharacterState_DecopartsBase
{
	private const string DOOR_NAME = "Objects/CloseDoor/Door";

	private Vector3 defaultPosition = Vector3.zero;

	private CloudHouse.RoutineParam routineParam;

	public CharacterState_Decoparts_EnterCloudHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_EnterCloudHouse)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((CloudHouse)decoparts).Finish();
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
		((CloudHouse)decoparts).ResetDoor();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		animeManager.SetActiveShadow(true);
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (CloudHouse.RoutineParam)param_;
		CloudHouse cloudHouse = (CloudHouse)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 thresholdPosition = decoparts.transform.localPosition + routineParam.thresholdPoint;
		Vector3 stayPosition = decoparts.transform.localPosition + routineParam.stayPoint;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		cloudHouse.RequestOpenDoor(true);
		yield return null;
		WaitForSecond(0.5f);
		yield return null;
		cloudHouse.RequestLockAnimation(true);
		animeManager.SetActiveShadow(false);
		Vector3[] stairs = cloudHouse.getStairsPos();
		cloudHouse.OpenDoor();
		if (Random.Range(0, 100) < 50 && stairs.Length > 1)
		{
			for (int i = 0; i < stairs.Length; i++)
			{
				PlayJumpMotionAsync(stairs[i], 14.4f, 0.3f);
				yield return null;
			}
			PlayJumpMotionAsync(cloudHouse.getJumpPosition(), routineParam.jumpSpeed, routineParam.jumpHeight);
			yield return null;
			GotoRunningLinerNoNormalize(stayPosition);
			yield return null;
		}
		else if (Random.Range(0, 100) < 80 && stairs.Length > 1)
		{
			PlayJumpMotionAsync(stairs[stairs.Length - 1], 10.8f, 0.4f);
			yield return null;
			PlayJumpMotionAsync(cloudHouse.getJumpPosition(), routineParam.jumpSpeed, routineParam.jumpHeight);
			yield return null;
			GotoRunningLinerNoNormalize(stayPosition);
			yield return null;
		}
		else
		{
			PlayJumpMotionAsync(cloudHouse.getLandingPosition(), 10.8f, 0.1f);
			yield return null;
			PlayJumpMotionAsync(cloudHouse.getJumpPosition(), routineParam.jumpSpeed, routineParam.jumpHeight);
			yield return null;
		}
		cloudHouse.RequestOpenDoor(false);
		cloudHouse.CloseDoor();
		cloudHouse.RequestLockAnimation(false);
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
		cloudHouse.RequestLockAnimation(true);
		while (cloudHouse.IsAnimating() || !cloudHouse.CanExitRoom())
		{
			yield return null;
		}
		Vector3 sitUpPosition = character.transform.localPosition;
		sitUpPosition += Vector3.back * 0.1f;
		SetPosition(sitUpPosition);
		playing = false;
		cloudHouse.RequestOpenDoor(true);
		cloudHouse.OpenDoor();
		GotoWalkLinerNoNormalize(cloudHouse.getJumpPosition());
		yield return null;
		SetPosition(cloudHouse.getJumpPosition() + new Vector3(0f, 0f, -0.01f));
		SetLookDirection(entryPosition);
		animeManager.SetActiveShadow(false);
		PlayJumpMotionAsync(entryPosition, 7.2f, 0.01f);
		yield return null;
		animeManager.SetActiveShadow(true);
		cloudHouse.RequestOpenDoor(false);
		cloudHouse.CloseDoor();
		cloudHouse.RequestLockAnimation(false);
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
		CloudHouse decoHouse = (CloudHouse)decoparts;
		float now = 0f;
		decoHouse.PlayTapAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		WaitForSecond(1f);
		yield return null;
	}

	protected IEnumerator _StayAnimation(float animTime)
	{
		CloudHouse decoHouse = (CloudHouse)decoparts;
		float now = 0f;
		decoHouse.PlayAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		WaitForSecond(Random.Range(0.01f, 0.5f));
		yield return null;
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
