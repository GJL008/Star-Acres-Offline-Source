using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_FrenchShop : CharacterState_DecopartsBase
{
	private FrenchShop m_Decoparts;

	private FrenchShop.RoutineParam m_Param;

	private Vector3 m_EntryPos = Vector3.zero;

	private readonly float Z_BACK_WINDOW = -0.04f;

	private Vector3 m_localPos;

	public CharacterState_Decoparts_FrenchShop(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FrenchShop)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish(m_Param.useMask);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		SetPosition(m_EntryPos);
		if (m_Decoparts != null)
		{
			m_Decoparts.transform.localScale = Vector3.one;
			m_Decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		m_Decoparts.ResetDoor();
		m_Decoparts.CloseWindow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (FrenchShop)decoparts;
		m_Param = (FrenchShop.RoutineParam)param_;
		m_EntryPos = m_Param.entryPoint;
		switch (m_Param.actionType)
		{
		case FrenchShop.ActionType.ENTERING_RIGHT:
			RunAsyncAndBlockedResume(_EnteringRightMode());
			yield return null;
			break;
		case FrenchShop.ActionType.ENTERING_LEFT:
			RunAsyncAndBlockedResume(_EnteringLeftMode());
			yield return null;
			break;
		case FrenchShop.ActionType.RIDE_RIGHT:
			RunAsyncAndBlockedResume(_RigingMode());
			yield return null;
			break;
		case FrenchShop.ActionType.RIDE_LEFT:
			RunAsyncAndBlockedResume(_RigingMode());
			yield return null;
			break;
		}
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

	private void SetCurrentStateToOrder(CharaAnime pAnime)
	{
		float z = m_localPos.z;
		if (pAnime == CharaAnime.Wait)
		{
			character.transform.localPosition = m_localPos;
		}
		else
		{
			z = ((pAnime != CharaAnime.FastTurn) ? (m_localPos.z + Z_BACK_WINDOW) : (m_localPos.z - Z_BACK_WINDOW));
		}
		character.transform.localPosition = new Vector3(m_localPos.x, m_localPos.y, z);
	}

	private IEnumerator _EnteringRightMode()
	{
		FrenchShop.EnteringAndToRight param = m_Param.enteringRightParams;
		List<Vector3> toDoorPositions = param.toDoorPoints;
		List<Vector3> thresholdPositions = param.thresholdPoints;
		List<Vector3> toStayPositions = param.toStayPoints;
		GotoRunningLinerNoNormalize(toDoorPositions.ToArray());
		yield return null;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating())
		{
			yield return null;
		}
		m_Decoparts.OpenDoor();
		GotoRunningLinerNoNormalize(thresholdPositions.ToArray());
		yield return null;
		GotoRunningLinerNoNormalize(toStayPositions.ToArray());
		yield return null;
		m_Decoparts.CloseDoor();
		m_Decoparts.RequestLockAnimation(false);
		playing = true;
		m_Decoparts.SetLight(true);
		m_Decoparts.SetSmog(true);
		float nowTime = 0f;
		float waitTime = Random.Range((float)param.minActionCount * 10f, (float)param.maxActionCount * 10f);
		float divisionTime = 0f;
		float divisionInterval = 1f;
		PlayLoop(CharaAnime.Wait);
		while (nowTime < waitTime && !RequestingAbort())
		{
			nowTime += Time.deltaTime;
			divisionTime += Time.deltaTime;
			if (divisionInterval < divisionTime)
			{
				Character.DIRECTION beforeDirection = character.Direction;
				divisionTime = 0f;
				character.SetLeftOrRight(Random.Range(0, 2) == 0);
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
			}
			yield return null;
		}
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating() || !m_Decoparts.CanExitRoom())
		{
			yield return null;
		}
		playing = false;
		m_Decoparts.SetLight(false);
		m_Decoparts.SetSmog(false);
		m_Decoparts.OpenDoor();
		thresholdPositions.Reverse();
		GotoRunningLinerNoNormalize(thresholdPositions.ToArray());
		yield return null;
		toDoorPositions.Reverse();
		GotoRunningLinerNoNormalize(toDoorPositions.ToArray());
		yield return null;
		GotoRunningLinerNoNormalize(m_EntryPos);
		yield return null;
		SetNormalizePosition();
		m_Decoparts.CloseDoor();
		m_Decoparts.RequestLockAnimation(false);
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

	private IEnumerator _EnteringLeftMode()
	{
		FrenchShop.EnteringAndToLeft param = m_Param.enteringLeftParams;
		List<Vector3> toDoorPositions = param.toDoorPoints;
		List<Vector3> thresholdPositions = param.thresholdPoints;
		List<Vector3> toStayPositions = param.toStayPoints;
		GotoRunningLinerNoNormalize(toDoorPositions.ToArray());
		yield return null;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating())
		{
			yield return null;
		}
		m_Decoparts.OpenDoor();
		GotoRunningLinerNoNormalize(thresholdPositions.ToArray());
		yield return null;
		GotoRunningLinerNoNormalize(toStayPositions.ToArray());
		yield return null;
		m_Decoparts.CloseDoor();
		m_Decoparts.RequestLockAnimation(false);
		playing = true;
		m_Decoparts.SetLight(true);
		m_Decoparts.SetSmog(true);
		float nowTime = 0f;
		float waitTime = Random.Range((float)param.minActionCount * 10f, (float)param.maxActionCount * 10f);
		float actionTime = 0f;
		float actionInterval = 0f;
		m_localPos = character.transform.localPosition;
		PlayLoop(CharaAnime.Wait);
		while (nowTime < waitTime && !RequestingAbort())
		{
			if (actionTime == 0f)
			{
				switch (Random.Range(0, 3))
				{
				case 0:
					actionInterval = animeManager.GetAnimeLength(CharaAnime.FastTurn) * 6f;
					PlayLoop(CharaAnime.FastTurn);
					SetCurrentStateToOrder(CharaAnime.FastTurn);
					break;
				case 1:
					actionInterval = animeManager.GetAnimeLength(CharaAnime.GladMute) * 4f;
					PlayLoop(CharaAnime.GladMute);
					SetCurrentStateToOrder(CharaAnime.GladMute);
					break;
				case 2:
					actionInterval = 2f;
					PlayLoop(CharaAnime.Wait);
					SetCurrentStateToOrder(CharaAnime.Wait);
					break;
				}
			}
			nowTime += Time.deltaTime;
			actionTime += Time.deltaTime;
			if (actionInterval < actionTime)
			{
				actionTime = 0f;
			}
			yield return null;
		}
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating() || !m_Decoparts.CanExitRoom())
		{
			yield return null;
		}
		playing = false;
		m_Decoparts.SetLight(false);
		m_Decoparts.SetSmog(false);
		m_Decoparts.OpenDoor();
		thresholdPositions.Reverse();
		GotoRunningLinerNoNormalize(thresholdPositions.ToArray());
		yield return null;
		toDoorPositions.Reverse();
		GotoRunningLinerNoNormalize(toDoorPositions.ToArray());
		yield return null;
		GotoRunningLinerNoNormalize(m_EntryPos);
		yield return null;
		SetNormalizePosition();
		m_Decoparts.CloseDoor();
		m_Decoparts.RequestLockAnimation(false);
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

	private IEnumerator _RigingMode()
	{
		FrenchShop.Riding param = m_Param.ridingParams;
		Vector3 entryPosition = m_Param.entryPoint;
		List<Vector3> landingPositions = param.landingPoints;
		List<Vector3> runPositions = param.runPoints;
		HideShadow();
		for (int index = 0; index < landingPositions.Count; index++)
		{
			Vector3 landingPosition = landingPositions[index];
			Vector3 basePosition = GetPosition();
			Bezier2 bezier = new Bezier2(basePosition, (basePosition + landingPosition) * 0.5f + Character.JumpVector * 2f, landingPosition);
			character.Direction = (Character.DIRECTION)(((basePosition.x < landingPosition.x) ? 1 : 0) | ((basePosition.y < landingPosition.y) ? 2 : 0));
			PlayAnimeAsync(CharaAnime.Jump1);
			yield return null;
			character.Direction = (Character.DIRECTION)(((basePosition.x < landingPosition.x) ? 1 : 0) | ((basePosition.y < landingPosition.y) ? 2 : 0));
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
			yield return new WaitForSeconds(0.2f);
		}
		int count = Random.Range(param.minActionCount, param.maxActionCount);
		for (int i = 0; i < count; i++)
		{
			GotoRunningLinerNoNormalize(runPositions.ToArray());
			yield return null;
		}
		SetLookDirection(landingPositions[landingPositions.Count - 1]);
		GotoWalkLinerNoNormalize(landingPositions[landingPositions.Count - 1]);
		yield return null;
		Vector3 landingPosition2 = landingPositions[landingPositions.Count - 1];
		Bezier2 bezier2 = new Bezier2(landingPosition2, (landingPosition2 + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < landingPosition2.x)) ? 1 : 0) | ((!(entryPosition.y < landingPosition2.y)) ? 2 : 0));
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < landingPosition2.x)) ? 1 : 0) | ((!(entryPosition.y < landingPosition2.y)) ? 2 : 0));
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
		int dizzyCount = Random.Range(0, 3);
		for (int j = 0; j < dizzyCount; j++)
		{
			animeManager.Play(CharaAnime.Tumble1);
			WaitForSecond(Random.Range(1f, 2f));
			yield return null;
			PlayAnimeAsync(CharaAnime.Tumble2);
			yield return null;
		}
		yield return null;
	}
}
