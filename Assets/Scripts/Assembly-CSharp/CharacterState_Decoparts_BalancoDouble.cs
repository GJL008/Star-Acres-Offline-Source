using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_BalancoDouble : CharacterState_DecopartsBase
{
	public enum Mode
	{
		Accelerate = 1,
		Decelerate = 2
	}

	private BalancoDouble.RoutineParam m_Param;

	public bool m_IsSitting;

	private Transform m_ShadowTransform;

	private Vector3 m_DefaultShadowOffset;

	private BalancoDouble m_Decoparts;

	private bool taped;

	public CharacterState_Decoparts_BalancoDouble(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BalancoDouble)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		SetRotate(0f);
		if (decoparts != null)
		{
			((BalancoDouble)decoparts).Finish(m_Param.useMask, m_Param.characterIndex);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (m_Decoparts != null)
		{
			m_Decoparts.SetBoardAngle(0f);
			m_Decoparts.SetParam(0f, 0f);
		}
		SetRotate(0f);
		_RestoreShadowPosition();
		return base.OnDecopartsMoving();
	}

	private void _RestoreShadowPosition()
	{
		if (m_ShadowTransform != null)
		{
			m_ShadowTransform.localPosition = m_DefaultShadowOffset;
			m_ShadowTransform.gameObject.SetActive(true);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (BalancoDouble)decoparts;
		m_Param = (BalancoDouble.RoutineParam)param_;
		m_ShadowTransform = character.transform.Find("Shadow");
		m_DefaultShadowOffset = m_ShadowTransform.localPosition;
		if (!m_Param.isSleepingMode)
		{
			m_Decoparts.Assign(this, m_Param);
			RunAsyncAndBlockedResume(_Wait());
			yield return null;
		}
		m_Decoparts.SetRunMode(m_Param);
		if (m_Decoparts.IsStoped())
		{
			KeepGotoNoNormalize(m_Param.sitStartPoint);
			yield return null;
		}
		else
		{
			SetLookDirection(m_Decoparts.GetCenter());
			animeManager.PlayLoop(CharaAnime.Wait);
			bool finished = false;
			m_Decoparts.Deceleate(() =>
			{
				finished = true;
			});
			while (!finished)
			{
				yield return null;
			}
			GotoRunningLinerNoNormalize(m_Param.sitStartPoint);
			yield return null;
		}
		m_Decoparts.PlayRandomSE();
		Vector3 sitPosition = m_Decoparts.SetBoardAngle(0f).offset;
		if (m_Param.characterIndex == 0 && m_Param.isSleepingMode)
		{
			sitPosition += m_Decoparts.RevisionTurn(m_Decoparts.view.charaOffsetAddSleep);
		}
		else if (m_Param.characterIndex == 1)
		{
			sitPosition += m_Decoparts.RevisionTurn(m_Decoparts.view.charaOffsetAddWeight);
			sitPosition.z += m_Decoparts.view.charaOffsetZAddWeight;
		}
		playing = true;
		SetLookDirection(m_Param.entryPoint);
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown, sitPosition, m_Param.sitTime);
		yield return null;
		if (m_Param.characterIndex == 0 && m_Param.isSleepingMode)
		{
			SetLookDirectionLR(m_Param.entryPoint, true);
			PlayAnimeAsync(CharaAnime.SleepChairBegin);
			yield return null;
			PlayLoop(CharaAnime.Sleeping);
		}
		m_IsSitting = true;
		if (!m_Param.isSleepingMode && _GetPartner() == null)
		{
			SetLookDirection(m_Param.entryPoint);
			PlayAnimeAndMoveAsync(CharaAnime.Situp, m_Param.sitStartPoint, m_Param.sitTime);
			yield return null;
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
			GotoWalkLinerNoNormalize(m_Param.entryPoint);
			yield return null;
			yield break;
		}
		while (!m_Param.isSleepingMode && (_GetPartner() == null || !_GetPartner().m_IsSitting))
		{
			yield return null;
		}
		WaitForSecondWithRequestingAbort(0.1f);
		yield return null;
		float angle = -0.001f;
		float maxAngularSpeed = m_Decoparts.maxAngularSpeed * Random.Range(1f, 1.15f);
		float angularSpeed = m_Decoparts.startAngularSpeed * Random.Range(0.8f, 1.5f);
		float angularForce = m_Decoparts.angularForce * Random.Range(1f, 1.1f);
		float acceleForceMultipier = m_Decoparts.acceleForceMultipier * Random.Range(1f, 1.2f);
		float deceleForceMultipier = m_Decoparts.deceleForceMultipier;
		float exitAngle = m_Decoparts.exitAngular;
		float exitAngularSpeed = m_Decoparts.exitAngularSpeed;
		Mode mode = Mode.Accelerate;
		float swingTime = Random.Range(m_Decoparts.minSwingTime, m_Decoparts.maxSwingTime);
		bool angry = false;
		Vector3 beginShadowPosition = Vector3.zero;
		Vector3 endShadowPosition = Vector3.zero;
		int partiion = 8;
		float timeScale = m_Decoparts.timeScale / (float)partiion;
		while (true)
		{
			float dt = Time.deltaTime;
			float realDt = dt;
			dt *= timeScale;
			swingTime -= realDt;
			if (mode == Mode.Accelerate && (swingTime < 0f || swingTime < -10f))
			{
				mode = Mode.Decelerate;
			}
			if (mode == Mode.Decelerate && Mathf.Abs(angle) < exitAngle && Mathf.Abs(angularSpeed) < exitAngularSpeed)
			{
				break;
			}
			bool playVoice = false;
			for (int i = 0; i < partiion; i++)
			{
				angle += angularSpeed * dt;
				float s = ((!(angle > 0f)) ? angularForce : (0f - angularForce));
				if ((mode & Mode.Accelerate) != 0 && angularSpeed * s > 0f)
				{
					if (taped)
					{
						playVoice = true;
						s *= acceleForceMultipier * m_Decoparts.tapCoeff;
					}
					else
					{
						s *= acceleForceMultipier;
					}
				}
				else if ((mode & Mode.Decelerate) != 0 && angularSpeed * s < 0f)
				{
					s *= deceleForceMultipier;
				}
				angularSpeed += s * dt;
				angularSpeed = Mathf.Clamp(angularSpeed, 0f - maxAngularSpeed, maxAngularSpeed);
			}
			taped = false;
			if (playVoice)
			{
				animeManager.PlayGladSE();
			}
			if (!m_Param.isSleepingMode)
			{
				m_Decoparts.RequestHeartAnimation();
			}
			if (m_Param.characterIndex == 0)
			{
				_SetAngle(angle);
				if (!m_Param.isSleepingMode && _GetPartner() != null)
				{
					_GetPartner().SyncAngle(angle);
				}
			}
			yield return null;
		}
		_SetAngle(0f);
		yield return new WaitForSeconds(0.5f);
		playing = false;
		_RestoreShadowPosition();
		SetLookDirection(m_Param.entryPoint);
		PlayAnimeAndMoveAsync(CharaAnime.Situp, m_Param.sitStartPoint, m_Param.sitTime);
		yield return null;
		if (m_Param.threshouldActions.Count > 0)
		{
			int _index = Random.Range(0, m_Param.threshouldActions.Count);
			PlayAnimeAsync(m_Param.threshouldActions[_index].anime);
			yield return null;
		}
		else if (angry)
		{
			if (Random.Range(0, 100) < 80)
			{
				PlayAngryOrHeartBrokenAnimeAsync();
				yield return null;
			}
		}
		else
		{
			PlayAnimeAsync(CharaAnime.Glad, 3);
			yield return null;
		}
		if (!RequestingAbort())
		{
			GotoWalkLinerNoNormalize(m_Param.entryPoint);
		}
		else
		{
			GotoRunningLinerNoNormalize(m_Param.entryPoint);
		}
		yield return null;
	}

	private void _SetAngle(float angle)
	{
		BalancoViewDouble.CharaPosition charaPosition = m_Decoparts.SetBoardAngle(angle);
		if (m_Param.characterIndex == 0 && m_Param.isSleepingMode)
		{
			charaPosition.offset += m_Decoparts.RevisionTurn(m_Decoparts.view.charaOffsetAddSleep);
		}
		if (m_Param.characterIndex == 1)
		{
			charaPosition.offset += m_Decoparts.RevisionTurn(m_Decoparts.view.charaOffsetAddWeight);
			charaPosition.offset.z += m_Decoparts.view.charaOffsetZAddWeight;
		}
		SetPosition(charaPosition.offset);
		SetRotate(charaPosition.angle);
	}

	private void _SyncAngle()
	{
		_SetAngle(m_Decoparts.GetBoardAngle());
	}

	protected override void TapReaction()
	{
		if (playing)
		{
			taped = true;
		}
	}

	private IEnumerator _Wait()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		float actionTimer = 0f;
		float limit = m_Param.maxWaitTimeSec;
		while (_GetPartner() == null && !RequestingAbort() && limit > 0f && m_Decoparts.GetPartnerState(m_Param) != BalancoDouble.CharaState.RUN)
		{
			float dt = Time.deltaTime;
			actionTimer -= dt;
			limit -= dt;
			if (actionTimer < 0f)
			{
				if (decoparts.GetGotoDecopartsChara() == 0)
				{
					CatController.GotoFreeCatToDecoparts(objManager, false, 1);
				}
				else
				{
					limit += actionTimer * 0.5f;
				}
				Character.DIRECTION beforeDirection = character.Direction;
				character.SetLeftOrRight(Random.Range(0, 2) == 0);
				character.SetFrontOrBack(Random.Range(0, 2) == 0);
				actionTimer = m_Param.waitActionInterval;
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
			}
			yield return null;
		}
		if (_GetPartner() == null)
		{
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
		}
	}

	private CharacterState_Decoparts_BalancoDouble _GetPartner()
	{
		return m_Decoparts.GetPartner(m_Param);
	}

	public void SyncAngle(float angle)
	{
		_SetAngle(angle);
	}
}
