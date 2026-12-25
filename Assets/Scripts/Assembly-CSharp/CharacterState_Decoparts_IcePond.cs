using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_IcePond : CharacterState_DecopartsBase
{
	private IcePond m_IcePond;

	private IcePond.RoutineParam m_Param;

	private Vector3 m_BasePosition;

	private Vector3 m_EntryPoint;

	private Vector3 m_ExitPoint;

	private Vector3 m_TumbleToPoint;

	private float first = 0.5f;

	private float second = 0.7f;

	public CharacterState_Decoparts_IcePond(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_IcePond)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(m_EntryPoint);
		m_IcePond.Finish(m_Param.useFlag);
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (m_IcePond != null)
		{
			animeManager.SetActiveShadow(true);
			m_IcePond.Finish(m_Param.useFlag);
		}
		yield return null;
	}

	private bool IsLeftPosition()
	{
		return GetPosition().x < m_BasePosition.x;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Param = (IcePond.RoutineParam)param_;
		m_IcePond = (IcePond)decoparts;
		m_BasePosition = decoparts.transform.localPosition;
		m_EntryPoint = m_BasePosition + m_Param.entryPoint;
		m_ExitPoint = m_BasePosition + m_Param.exitPoint;
		playing = true;
		if (m_Param.isSkateMode)
		{
			int index = Random.Range(0, 100);
			if (0 <= index && index < 25)
			{
				RunAsyncAndBlockedResume(_SkateMode());
			}
			else if (25 <= index && index < 50)
			{
				RunAsyncAndBlockedResume(_TurnSkateMode());
			}
			else if (50 <= index && index < 75)
			{
				RunAsyncAndBlockedResume(_TumbleSkateMode());
			}
			else
			{
				RunAsyncAndBlockedResume(_SlipSkateMode());
			}
			yield return null;
		}
		else
		{
			RunAsyncAndBlockedResume(_SitMode());
			yield return null;
		}
		playing = false;
		yield return null;
	}

	private IEnumerator _SkateMode()
	{
		Vector3 skateFromPoint = m_BasePosition + m_Param.skateFromPoint;
		Vector3 skateToPoint = m_BasePosition + m_Param.skateToPoint;
		character.SetFront();
		GotoRunningLinerNoNormalize(skateFromPoint);
		yield return null;
		PlayLoop(CharaAnime.Wait);
		yield return null;
		Tween.EasingFunctionVector3 lerpEaseOutCubic = Tween.GetEasingFunctionVector3(iTween.EaseType.easeOutCubic);
		float now = 0f;
		float limit = Random.Range(m_Param.minActionTime, m_Param.maxActionTime);
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(lerpEaseOutCubic(skateFromPoint, skateToPoint, now / limit));
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.Glad, 3);
		yield return null;
		GotoRunningLinerNoNormalize(m_ExitPoint);
		yield return null;
	}

	private IEnumerator _TurnSkateMode()
	{
		Vector3 skateFromPoint = m_BasePosition + m_Param.skateFromPoint;
		Vector3 skateToPoint = m_BasePosition + m_Param.skateToPoint;
		character.SetFront();
		GotoRunningLinerNoNormalize(skateFromPoint);
		yield return null;
		PlayLoop(CharaAnime.FastTurn);
		yield return null;
		Tween.EasingFunctionVector3 lerpEaseOutCubic = Tween.GetEasingFunctionVector3(iTween.EaseType.easeOutCubic);
		float now = 0f;
		float limit = Random.Range(m_Param.minActionTime, m_Param.maxActionTime);
		bool isFastTurn = true;
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(lerpEaseOutCubic(skateFromPoint, skateToPoint, now / limit));
			if (isFastTurn && 0.5f < now / limit)
			{
				PlayLoop(CharaAnime.Turn);
				isFastTurn = false;
			}
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.Wait);
		yield return null;
		WaitForSecondWithRequestingAbort(0.5f);
		yield return null;
		PlayAnimeAsync(CharaAnime.Glad, 3);
		yield return null;
		GotoRunningLinerNoNormalize(m_ExitPoint);
		yield return null;
	}

	private IEnumerator _TumbleSkateMode()
	{
		Vector3 skateFromPoint = m_BasePosition + m_Param.skateFromPoint;
		Vector3 offset = ((!IsLeftPosition()) ? (m_Param.tumbleModeOffset * -1f) : m_Param.tumbleModeOffset);
		m_TumbleToPoint = m_BasePosition + m_Param.skateToPoint + offset;
		character.SetFront();
		GotoRunningLinerNoNormalize(skateFromPoint);
		yield return null;
		PlayAnimeAndMoveAsync(time: Random.Range(m_Param.minActionTime, m_Param.maxActionTime), anime: CharaAnime.Tumble1, getBasePosition: _GetTumbleSkateToPosition, toOffset: Vector3.zero, easeType: iTween.EaseType.easeOutCubic);
		yield return null;
		PlayAnimeAsync(CharaAnime.Tumble2);
		yield return null;
		PlayAnimeAsync(CharaAnime.Surprise);
		yield return null;
		PlayAnimeAsync(CharaAnime.Wait);
		yield return null;
		WaitForSecondWithRequestingAbort(0.5f);
		yield return null;
		GotoRunningLinerNoNormalize(m_ExitPoint);
		yield return null;
	}

	private Vector3 _GetTumbleSkateToPosition()
	{
		return m_TumbleToPoint;
	}

	private IEnumerator _SlipSkateMode()
	{
		Vector3 offset = ((!IsLeftPosition()) ? (m_Param.slipModeOffset * -1f) : m_Param.slipModeOffset);
		Vector3 skateFromPoint = m_BasePosition + m_Param.skateFromPoint - offset;
		Vector3 skateToPoint = m_BasePosition + m_Param.skateToPoint;
		Vector3 skateMiddlePoint = Vector3.Lerp(skateFromPoint, skateToPoint, 0.5f);
		character.SetFront();
		GotoWalkLinerNoNormalize(skateFromPoint);
		yield return null;
		PlayAnimeAsync(CharaAnime.Wait);
		yield return null;
		WaitForSecondWithRequestingAbort(1f);
		yield return null;
		SetLookDirection(m_ExitPoint);
		character.SetFront();
		PlayLoop(CharaAnime.Run);
		yield return null;
		float moveLimit = Random.Range(m_Param.minActionTime, m_Param.maxActionTime);
		Tween.EasingFunctionVector3 ease = Tween.GetEasingFunctionVector3(iTween.EaseType.easeInQuart);
		float now = 0f;
		while (now < moveLimit)
		{
			now += Time.deltaTime;
			SetPosition(ease(skateFromPoint, skateMiddlePoint, now / moveLimit));
			yield return null;
		}
		PlayLoop(CharaAnime.Wait);
		yield return null;
		float now2 = 0f;
		float halfLimit = moveLimit / 2.5f;
		while (now2 < halfLimit)
		{
			now2 += Time.deltaTime;
			SetPosition(Vector3.Lerp(skateMiddlePoint, skateToPoint, now2 / halfLimit));
			yield return null;
		}
		PlayAnimeAndMoveAsync(time: animeManager.GetAnimeLength(CharaAnime.Tumble1) * 3f, anime: CharaAnime.Tumble1, getBasePosition: _GetSlipSkateTumbleToPosition, toOffset: Vector3.zero);
		yield return null;
		PlayAnimeAsync(CharaAnime.Tumble2);
		yield return null;
		PlayAnimeAsync(CharaAnime.Angry);
		yield return null;
		SetLookDirection(m_ExitPoint);
		character.SetFront();
		WaitForSecondWithRequestingAbort(0.7f);
		yield return null;
		GotoRunningLinerNoNormalize(m_ExitPoint);
		yield return null;
	}

	private Vector3 _GetSlipSkateTumbleToPosition()
	{
		return m_BasePosition + m_Param.skateToPoint;
	}

	private IEnumerator _TripleAxelSkateMode()
	{
		Vector3 skateFromPoint = m_BasePosition + m_Param.skateFromPoint;
		Vector3 skateToPoint = m_BasePosition + m_Param.skateToPoint;
		Vector3 skateFromPointFirst = m_BasePosition + m_Param.skateFromPoint;
		Vector3 skateToPointFirst = Vector3.Lerp(skateFromPoint, skateToPoint, first);
		Vector3 skateFromPointSecond = Vector3.Lerp(skateFromPoint, skateToPoint, second);
		Vector3 skateToPointSecond = m_BasePosition + m_Param.skateToPoint;
		GotoRunningLinerNoNormalize(skateFromPoint);
		yield return null;
		PlayLoop(CharaAnime.Wait);
		yield return null;
		Tween.EasingFunctionVector3 lerpEaseOutCubic = Tween.GetEasingFunctionVector3(iTween.EaseType.easeOutCubic);
		float now = 0f;
		float limit = Random.Range(m_Param.minActionTime, m_Param.maxActionTime) * first;
		while (now < limit)
		{
			now += Time.deltaTime;
			Vector3 pos = lerpEaseOutCubic(skateFromPointFirst, skateToPointFirst, now / limit);
			SetPosition(pos);
			yield return null;
		}
		Tween.EasingFunctionVector3 lerpEaseOutCubic2 = Tween.GetEasingFunctionVector3(iTween.EaseType.easeOutCubic);
		float now2 = 0f;
		float limit2 = Random.Range(m_Param.minActionTime, m_Param.maxActionTime) * (1f - second);
		while (now2 < limit2)
		{
			now2 += Time.deltaTime;
			Vector3 pos2 = lerpEaseOutCubic2(skateFromPointSecond, skateToPointSecond, now2 / limit2);
			SetPosition(pos2);
			yield return null;
		}
		Vector3 lowPos = Vector3.zero;
		PlayAnimeAsync(CharaAnime.Glad, 3);
		yield return null;
		GotoRunningLinerNoNormalize(m_ExitPoint);
		yield return null;
	}

	private IEnumerator _SitMode()
	{
		Vector3 sitFromPoint = m_BasePosition + m_Param.sitFromPoint;
		Vector3 sitToPoint = m_BasePosition + m_Param.sitToPoint;
		GotoWalkLinerNoNormalize(sitFromPoint);
		yield return null;
		GotoWalkLinerNoNormalize(sitToPoint);
		yield return null;
		PlayLoop(CharaAnime.Crouch);
		WaitForSecondWithRequestingAbort(Random.Range(m_Param.minActionTime, m_Param.maxActionTime));
		yield return null;
		PlayLoop(CharaAnime.Wait);
		WaitForSecondWithRequestingAbort(1f);
		yield return null;
		GotoWalkLinerNoNormalize(sitFromPoint);
		yield return null;
		GotoWalkLinerNoNormalize(m_ExitPoint);
		yield return null;
	}
}
