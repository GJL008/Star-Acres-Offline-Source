using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SnowBrickHouse : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private SnowBrickHouse.RoutineParam routineParam;

	private SnowBrickHouse decoHouse;

	public CharacterState_Decoparts_SnowBrickHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_DecoHouse)
	{
	}

	public override void OnFinished()
	{
		RestoreShadow();
		base.OnFinished();
		if (decoparts != null)
		{
			((SnowBrickHouse)decoparts).Finish();
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		SetPosition(defaultPosition);
		RestoreShadow();
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		((SnowBrickHouse)decoparts).ResetDoor();
		((SnowBrickHouse)decoparts).SemaphoreForSlide(false);
		((SnowBrickHouse)decoparts).SetLight(false, true);
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (SnowBrickHouse.RoutineParam)param_;
		decoHouse = (SnowBrickHouse)decoparts;
		if (routineParam.state == SnowBrickHouse.AnimeState.EnteringHouse)
		{
			RunAsyncAndBlockedResume(NyankoEnteringHouse(resumed));
		}
		else if (routineParam.state == SnowBrickHouse.AnimeState.Sliding)
		{
			RunAsyncAndBlockedResume(NyankoSlidingAtRoof(resumed));
		}
		yield return null;
	}

	private IEnumerator NyankoSlidingAtRoof(bool resumed)
	{
		Vector3 basePosition = decoHouse.transform.localPosition;
		Vector3 entryPosition = basePosition + routineParam.entryPoint;
		Vector3 thresholdPosition = basePosition + routineParam.thresholdPoint;
		Vector3 stayPosition = basePosition + routineParam.stayPoint;
		playing = true;
		RunAsyncAndBlockedResume(GoBehindTheHouse());
		yield return null;
		Vector3 jumpPos = decoHouse.GetRoofPoint();
		character.Direction = ((character.transform.localPosition.x < jumpPos.x) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		animeManager.SetActiveShadow(false);
		PlayJumpMotionAsync(jumpPos);
		yield return null;
		animeManager.SetActiveShadow(true);
		RunAsyncAndBlockedResume(LetsSliding());
		yield return null;
		Vector3 exitPosition = decoHouse.GetExitPoint();
		SetLookDirection(exitPosition);
		PlayJumpMotionAsync(exitPosition);
		yield return null;
		playing = false;
	}

	private IEnumerator GoBehindTheHouse()
	{
		Vector3[] route = decoHouse.GetRouteForBehindTheHouse();
		for (int i = 0; i < route.Length; i++)
		{
			GotoRunningLinerNoNormalize(route[i]);
			yield return null;
		}
	}

	private IEnumerator LetsSliding()
	{
		Vector3[] route = decoHouse.GetSLideRoute();
		float[] slideTime = decoHouse.GetSlideTime();
		KeepGotoNoNormalize(decoHouse.GetWaitPoint());
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		bool flag = false;
		while (!flag)
		{
			UpdateCharacterDivision(flag);
			flag = decoHouse.SemaphoreForSlide(true);
			yield return null;
		}
		SetPosition(route[0]);
		for (int i = 1; i < route.Length; i++)
		{
			float t = 0f;
			animeManager.PlayLoop(CharaAnime.Sit);
			SetLookDirection(route[i]);
			while (t < slideTime[i - 1])
			{
				Vector3 pos = Vector3.Lerp(route[i - 1], route[i], t / slideTime[i - 1]);
				SetPosition(pos);
				t += Time.deltaTime;
				yield return null;
			}
		}
		flag = decoHouse.SemaphoreForSlide(false);
	}

	private IEnumerator NyankoEnteringHouse(bool resumed)
	{
		defaultPosition = GetPosition();
		Vector3 basePosition = decoHouse.transform.localPosition;
		Vector3 entryPosition = basePosition + routineParam.entryPoint;
		Vector3 thresholdPosition = basePosition + routineParam.thresholdPoint;
		Vector3 stayPosition = basePosition + routineParam.stayPoint;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		decoHouse.RequestLockAnimation(true);
		while (decoHouse.IsAnimating())
		{
			yield return null;
		}
		decoHouse.OpenDoor();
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
		animeManager.Play(CharaAnime.Run);
		float now2 = 0f;
		float limit2 = routineParam.stayPointReachTime;
		while (now2 < limit2)
		{
			now2 += Time.deltaTime;
			Vector3 position2 = Vector3.Lerp(thresholdPosition, stayPosition, now2 / limit2);
			SetPosition(position2);
			yield return null;
		}
		yield return null;
		decoHouse.CloseDoor();
		decoHouse.RequestLockAnimation(false);
		playing = true;
		decoHouse.SetLight(true);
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
		decoHouse.SetLight(false);
		decoHouse.OpenDoor();
		animeManager.Play(CharaAnime.Run);
		float now3 = 0f;
		float limit3 = routineParam.stayPointReachTime;
		while (now3 < limit3)
		{
			now3 += Time.deltaTime;
			Vector3 position3 = Vector3.Lerp(stayPosition, thresholdPosition, now3 / limit3);
			SetPosition(position3);
			yield return null;
		}
		yield return null;
		SetNormalizePosition();
		animeManager.Play(CharaAnime.Run);
		float now4 = 0f;
		float limit4 = routineParam.thresholdPointReachTime;
		while (now4 < limit4)
		{
			now4 += Time.deltaTime;
			Vector3 position4 = Vector3.Lerp(thresholdPosition, entryPosition, now4 / limit4);
			SetPosition(position4);
			yield return null;
		}
		yield return null;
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
		SnowBrickHouse decoHouse = (SnowBrickHouse)decoparts;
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
		SnowBrickHouse decoHouse = (SnowBrickHouse)decoparts;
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
