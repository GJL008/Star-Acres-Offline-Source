using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FunassyiHouse : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private object m_Param;

	private exSprite m_Shadow;

	public CharacterState_Decoparts_FunassyiHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FunassyiHouse)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((FunassyiHouse)decoparts).Finish();
		}
		if (m_Shadow != null)
		{
			m_Shadow.color = new Color(1f, 1f, 1f, 1f);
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
		((FunassyiHouse)decoparts).ResetDoor();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Param = param_;
		m_Shadow = character.transform.Find("Shadow").GetComponent<exSprite>();
		FunassyiHouse.RoutineParam routineParam = (FunassyiHouse.RoutineParam)param_;
		FunassyiHouse funassyiHouse = (FunassyiHouse)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 actionPosition = decoparts.transform.localPosition + routineParam.actionPoint;
		Vector3 thresholdPosition = decoparts.transform.localPosition + routineParam.thresholdPoint;
		Vector3 stayPosition = decoparts.transform.localPosition + routineParam.stayPoint;
		KeepGotoNoNormalize(actionPosition);
		yield return null;
		if (Random.value < routineParam.actionRate)
		{
			character.Direction = ((!(entryPosition.x < actionPosition.x)) ? Character.DIRECTION.BackRight : Character.DIRECTION.Back);
			animeManager.Play(CharaAnime.Wait);
			yield return new WaitForSeconds(1.5f);
			UpdateCharacterDivision(false);
			switch (Random.Range(0, 10))
			{
			case 0:
			case 1:
			case 2:
				PlayAnimeAsync(CharaAnime.Surprise);
				yield return null;
				break;
			case 7:
				PlayAnimeAsync(CharaAnime.FunassyiJumpNyanko);
				yield return null;
				break;
			case 8:
				PlayAnimeAsync(CharaAnime.FunassyiPoseNyanko);
				yield return null;
				break;
			case 9:
				PlayAnimeAsync(CharaAnime.FunassyiHeadBangingNyanko);
				yield return null;
				break;
			default:
				PlayAnimeAsync(CharaAnime.Glad);
				yield return null;
				break;
			}
			UpdateCharacterDivision(true);
			animeManager.Play(CharaAnime.Wait);
			yield return new WaitForSeconds(0.5f);
			funassyiHouse.RequestLockAnimation(true);
			while (funassyiHouse.IsAnimating())
			{
				yield return null;
			}
		}
		else
		{
			UpdateCharacterDivision(true);
			animeManager.Play(CharaAnime.Wait);
			yield return new WaitForSeconds(0.5f);
			funassyiHouse.RequestLockAnimation(true);
			while (funassyiHouse.IsAnimating())
			{
				yield return null;
			}
		}
		funassyiHouse.OpenDoor();
		animeManager.Play(CharaAnime.Run);
		float now = 0f;
		float limit = routineParam.thresholdPointReachTime;
		while (now < limit)
		{
			now += Time.deltaTime;
			Vector3 position = Vector3.Lerp(actionPosition, thresholdPosition, now / limit);
			SetPosition(position);
			yield return null;
		}
		yield return null;
		funassyiHouse.PlaySE();
		animeManager.Play(CharaAnime.Run);
		float now2 = 0f;
		float limit2 = routineParam.stayPointReachTime;
		while (now2 < limit2)
		{
			now2 += Time.deltaTime;
			Vector3 position2 = Vector3.Lerp(thresholdPosition, stayPosition, now2 / limit2);
			position2.z = decoparts.transform.localPosition.z + 0.09f;
			SetPosition(position2);
			yield return null;
		}
		yield return null;
		funassyiHouse.CloseDoor();
		funassyiHouse.RequestLockAnimation(false);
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
		funassyiHouse.RequestLockAnimation(true);
		while (funassyiHouse.IsAnimating() || !funassyiHouse.CanExitRoom())
		{
			yield return null;
		}
		Vector3 sitUpPosition = character.transform.localPosition;
		sitUpPosition += Vector3.back * 0.1f;
		SetPosition(sitUpPosition);
		playing = false;
		funassyiHouse.OpenDoor();
		animeManager.Play(CharaAnime.Run);
		float now3 = 0f;
		float limit3 = routineParam.stayPointReachTime;
		while (now3 < limit3)
		{
			now3 += Time.deltaTime;
			Vector3 position3 = Vector3.Lerp(stayPosition, thresholdPosition, now3 / limit3);
			position3.z = decoparts.transform.localPosition.z + 0.09f;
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
		funassyiHouse.CloseDoor();
		funassyiHouse.RequestLockAnimation(false);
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
		FunassyiHouse FunassyiHouse = (FunassyiHouse)decoparts;
		float now = 0f;
		FunassyiHouse.PlayTapAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		yield return new WaitForSeconds(1f);
	}

	protected IEnumerator _StayAnimation(float animTime)
	{
		FunassyiHouse FunassyiHouse = (FunassyiHouse)decoparts;
		float now = 0f;
		FunassyiHouse.PlayAnimation();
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
