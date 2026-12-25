using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_DecoHouse : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private object m_Param;

	private exSprite m_Shadow;

	public CharacterState_Decoparts_DecoHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_DecoHouse)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			if (m_Param is DecoHouseWithChimney.RoutineParam)
			{
				DecoHouseWithChimney.RoutineParam routineParam = (DecoHouseWithChimney.RoutineParam)m_Param;
				((DecoHouseWithChimney)decoparts).Finish(routineParam.sitIndex);
			}
			else
			{
				((DecoHouse)decoparts).Finish();
			}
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
		if (decoparts is DecoHouseWithChimney)
		{
			((DecoHouseWithChimney)decoparts).ResetDoor();
			if (m_Param != null && m_Param is DecoHouseWithChimney.RoutineParam)
			{
				Vector3 basePosition = decoparts.transform.localPosition;
				SetPosition(basePosition + ((DecoHouseWithChimney.RoutineParam)m_Param).entryPoint);
			}
		}
		else
		{
			((DecoHouse)decoparts).ResetDoor();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Param = param_;
		m_Shadow = character.transform.Find("Shadow").GetComponent<exSprite>();
		if (param_ is DecoHouseWithChimney.RoutineParam && ((DecoHouseWithChimney.RoutineParam)param_).isStayMode)
		{
			m_Shadow.color = new Color(1f, 1f, 1f, 0f);
			RunAsyncAndBlockedResume(_WithChimneyStayAnimation((DecoHouseWithChimney.RoutineParam)param_));
			yield return null;
			yield break;
		}
		DecoHouse.RoutineParam routineParam = (DecoHouse.RoutineParam)param_;
		DecoHouse decoHouse = (DecoHouse)decoparts;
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
			position2.z = decoparts.transform.localPosition.z + 0.09f;
			SetPosition(position2);
			yield return null;
		}
		yield return null;
		decoHouse.CloseDoor();
		decoHouse.RequestLockAnimation(false);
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
		DecoHouse decoHouse = (DecoHouse)decoparts;
		float now = 0f;
		decoHouse.PlayTapAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		WaitForSecondWithRequestingAbort(1f);
		yield return null;
	}

	protected IEnumerator _StayAnimation(float animTime)
	{
		DecoHouse decoHouse = (DecoHouse)decoparts;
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

	private IEnumerator _WithChimneyStayAnimation(DecoHouseWithChimney.RoutineParam m_Param)
	{
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + m_Param.entryPoint;
		Vector3 sitLandPosition = basePosition + m_Param.sitLandPoint;
		Vector3 sitRotatePosition = basePosition + m_Param.sitRotatePoint;
		Vector3 sitPosition = basePosition + m_Param.sitPoint;
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + sitLandPosition) * 0.5f + Character.JumpVector * 2f, sitLandPosition);
		character.Direction = (Character.DIRECTION)(((entryPosition.x < sitLandPosition.x) ? 1 : 0) | 2);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((entryPosition.x < sitLandPosition.x) ? 1 : 0) | 2);
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t = 0f;
		while (t < limit)
		{
			SetPosition(bezier.GetPointAtTime(t / limit));
			t += Time.deltaTime;
			yield return null;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		WaitForSecond(0.2f);
		yield return null;
		character.SetFront();
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		WaitForSecond(0.2f);
		yield return null;
		character.Direction = (Character.DIRECTION)(((sitLandPosition.x < sitPosition.x) ? 1 : 0) | 0);
		SetPosition(sitRotatePosition);
		WaitForSecond(0.4f);
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown, sitPosition, animeManager.GetAnimeLength(CharaAnime.Sitdown));
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sit);
		WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSitTime, m_Param.maxSitTime));
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Situp, sitLandPosition, animeManager.GetAnimeLength(CharaAnime.Situp));
		yield return null;
		Bezier2 bezier2 = new Bezier2(sitLandPosition, (sitLandPosition + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < sitLandPosition.x)) ? 1 : 0) | 0);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < sitLandPosition.x)) ? 1 : 0) | 0);
		character.SetFront();
		animeManager.Play(CharaAnime.Jump2);
		float limit2 = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t2 = 0f;
		while (t2 < limit2)
		{
			SetPosition(bezier2.GetPointAtTime(t2 / limit2));
			t2 += Time.deltaTime;
			yield return null;
		}
		SetPosition(entryPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}
}
