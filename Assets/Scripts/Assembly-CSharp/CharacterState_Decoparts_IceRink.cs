using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_IceRink : CharacterState_DecopartsBase
{
	private IceRink m_Decoparts;

	private IceRink.RoutineParam m_Param;

	public CharacterState_Decoparts_IceRink(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_IceRink)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		m_Decoparts.Finish(m_Param.useMask);
		RestoreShadow();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (IceRink)decoparts;
		m_Param = (IceRink.RoutineParam)param_;
		if (m_Param.action == IceRink.Action.SKATE)
		{
			RunAsyncAndBlockedResume(_RoutineSkate());
			character.ForceTryUseDcopartsFrame = 3;
			yield return null;
		}
		else if (m_Param.action == IceRink.Action.PANIC)
		{
			int random = Random.Range(0, 100);
			if (random < 70)
			{
				RunAsyncAndBlockedResume(_RoutinePanic());
			}
			else if (random < 80)
			{
				RunAsyncAndBlockedResume(_RoutineJump());
			}
			else if (random < 90)
			{
				RunAsyncAndBlockedResume(_RoutineTumble());
			}
			else if (random < 100)
			{
				RunAsyncAndBlockedResume(_RoutineSlide());
			}
			yield return null;
		}
		else
		{
			yield return null;
		}
	}

	private IEnumerator _RoutineSkate()
	{
		SetLookDirection(m_Param.toPoint);
		PlayLoop(CharaAnime.Wait);
		yield return null;
		Tween.EasingFunctionVector3 lerpEaseOutCubic = Tween.GetEasingFunctionVector3(iTween.EaseType.easeOutCubic);
		float now = 0f;
		float limit = m_Param.minActionTime * (float)m_Param.toPointLength;
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(lerpEaseOutCubic(m_Param.fromPoint, m_Param.toPoint, now / limit));
			yield return null;
		}
		yield return null;
	}

	private IEnumerator _RoutinePanic()
	{
		bool isEnableLoop = true;
		int walkIndex = 0;
		float walkWait = 1f / (float)m_Param.maxWalkIndex;
		while (isEnableLoop)
		{
			if (RequestingAbort())
			{
				walkIndex++;
				GotoWalkLiner(Vector3.Lerp(m_Param.fromPoint, m_Param.toPoint, (float)walkIndex * walkWait));
				yield return null;
			}
			else
			{
				int random = Random.Range(0, 100);
				if (random < 10)
				{
					RunAsyncAndBlockedResume(_SlipShort());
					yield return null;
				}
				else if (random < 20)
				{
					RunAsyncAndBlockedResume(_SlipShort());
					yield return null;
				}
				else if (random < 30)
				{
					RunAsyncAndBlockedResume(_RunSlip());
					yield return null;
				}
				else if (random < 40)
				{
					RunAsyncAndBlockedResume(_RunSlip());
					yield return null;
				}
				else if (random < 50)
				{
					walkIndex++;
					RunAsyncAndBlockedResume(_RunMoveSlip(Vector3.Lerp(m_Param.fromPoint, m_Param.toPoint, (float)walkIndex * walkWait)));
					yield return null;
				}
				else if (random < 60)
				{
					walkIndex++;
					RunAsyncAndBlockedResume(_RunMoveSlip(Vector3.Lerp(m_Param.fromPoint, m_Param.toPoint, (float)walkIndex * walkWait)));
					yield return null;
				}
				else if (random < 70)
				{
					walkIndex++;
					GotoWalkLiner(Vector3.Lerp(m_Param.fromPoint, m_Param.toPoint, (float)walkIndex * walkWait));
					yield return null;
				}
				else if (random < 80)
				{
					walkIndex++;
					GotoWalkLiner(Vector3.Lerp(m_Param.fromPoint, m_Param.toPoint, (float)walkIndex * walkWait));
					yield return null;
				}
				else if (random < 90)
				{
					walkIndex++;
					GotoWalkLiner(Vector3.Lerp(m_Param.fromPoint, m_Param.toPoint, (float)walkIndex * walkWait));
					yield return null;
				}
				else
				{
					walkIndex++;
					GotoWalkLiner(Vector3.Lerp(m_Param.fromPoint, m_Param.toPoint, (float)walkIndex * walkWait));
					yield return null;
				}
			}
			if (walkIndex == m_Param.maxWalkIndex)
			{
				isEnableLoop = false;
			}
		}
		yield return null;
	}

	private IEnumerator _SlipShort()
	{
		SetLookDirection(m_Param.toPoint);
		PlayAnimeAsync(CharaAnime.Tumble);
		yield return null;
		PlayAnimeAsync(CharaAnime.Wait);
		yield return null;
	}

	private IEnumerator _RunSlip()
	{
		SetLookDirection(m_Param.toPoint);
		PlayLoop(CharaAnime.Run);
		yield return null;
		WaitForSecondWithRequestingAbort(1f);
		yield return null;
		PlayAnimeAsync(CharaAnime.Tumble);
		yield return null;
		PlayAnimeAsync(CharaAnime.Wait);
		yield return null;
	}

	private IEnumerator _RunMoveSlip(Vector3 toPosition)
	{
		SetLookDirection(m_Param.toPoint);
		PlayLoop(CharaAnime.Run);
		yield return null;
		WaitForSecondWithRequestingAbort(0.5f);
		yield return null;
		float now = 0f;
		float limit = 1f;
		Vector3 fromPosition = GetPosition();
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPosition, toPosition, now / limit));
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.Tumble);
		yield return null;
		PlayAnimeAsync(CharaAnime.Wait);
		yield return null;
	}

	private IEnumerator _RoutineJump()
	{
		SetLookDirection(m_Param.toPoint);
		Vector3 fromPosition = GetPosition();
		Vector3 runEndPosition = Vector3.Lerp(fromPosition, m_Param.toPoint, 0.3f);
		PlayLoop(CharaAnime.Run);
		yield return null;
		WaitForSecondWithRequestingAbort(0.5f);
		yield return null;
		float now = 0f;
		float limit = 1f;
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPosition, runEndPosition, now / limit));
			yield return null;
		}
		Vector3 fromPosition2 = GetPosition();
		Vector3 target = m_Param.toPoint;
		float height = 1f;
		Transform shadow = character.transform.Find("Shadow");
		Vector3 shadowLocalPosition = shadow.localPosition;
		Vector3 shadowBeginPositon = character.transform.position + shadowLocalPosition;
		Vector3 shadowEndPosition = character.transform.position + (target - fromPosition2) + shadow.localPosition;
		Bezier2 bezier = new Bezier2(fromPosition2, (fromPosition2 + target) * 0.5f + Character.JumpVector * height, target);
		animeManager.Play(CharaAnime.FastTurn);
		float speed = 9.748491f;
		float time = bezier.GetLength() / speed;
		for (float t = 0f; t <= time; t += Time.deltaTime)
		{
			float a = Mathf.Clamp01(t / time);
			character.transform.localPosition = bezier.GetPointAtTime(a);
			shadow.position = Vector3.Lerp(shadowBeginPositon, shadowEndPosition, a);
			yield return null;
		}
		shadow.localPosition = shadowLocalPosition;
		character.transform.localPosition = target;
		yield return null;
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		animeManager.PlayLoop(CharaAnime.SigPose);
		WaitForSecondWithRequestingAbort(2f);
		yield return null;
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		yield return null;
	}

	private IEnumerator _RoutineTumble()
	{
		SetLookDirection(m_Param.toPoint);
		Vector3 fromPosition = GetPosition();
		Vector3 runEndPosition = Vector3.Lerp(fromPosition, m_Param.toPoint, 0.3f);
		PlayLoop(CharaAnime.Run);
		yield return null;
		WaitForSecondWithRequestingAbort(0.5f);
		yield return null;
		float now = 0f;
		float limit = 1f;
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPosition, runEndPosition, now / limit));
			yield return null;
		}
		Vector3 fromPosition2 = GetPosition();
		Vector3 endPosition = m_Param.toPoint;
		PlayLoop(CharaAnime.Wait);
		yield return null;
		Tween.EasingFunctionVector3 lerpEaseOutCubic = Tween.GetEasingFunctionVector3(iTween.EaseType.easeOutCubic);
		float now2 = 0f;
		float limit2 = 1.5f;
		while (now2 < limit2)
		{
			now2 += Time.deltaTime;
			SetPosition(lerpEaseOutCubic(fromPosition2, endPosition, now2 / limit2));
			yield return null;
		}
		yield return null;
		yield return null;
	}

	private IEnumerator _RoutineSlide()
	{
		SetLookDirection(m_Param.toPoint);
		Vector3 fromPosition = GetPosition();
		Vector3 runEndPosition = Vector3.Lerp(fromPosition, m_Param.toPoint, 0.3f);
		PlayLoop(CharaAnime.Run);
		yield return null;
		WaitForSecondWithRequestingAbort(0.5f);
		yield return null;
		float now = 0f;
		float limit = 1f;
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPosition, runEndPosition, now / limit));
			yield return null;
		}
		float limit2 = 1.5f;
		PlayAnimeAndMoveAsync(CharaAnime.Tumble1, _GetTumbleSkateToPosition, Vector3.zero, iTween.EaseType.easeOutCubic, limit2);
		yield return null;
		PlayAnimeAsync(CharaAnime.Tumble2);
		yield return null;
		PlayAnimeAsync(CharaAnime.Surprise);
		yield return null;
		PlayAnimeAsync(CharaAnime.Wait);
		yield return null;
		WaitForSecondWithRequestingAbort(0.5f);
		yield return null;
		yield return null;
	}

	private Vector3 _GetTumbleSkateToPosition()
	{
		return m_Param.toPoint;
	}

	public override int GetExtraUseInterval()
	{
		if (m_Decoparts == null || m_Param == null)
		{
			return 0;
		}
		if (m_Param.action == IceRink.Action.SKATE)
		{
			return 0;
		}
		if (m_Param.action == IceRink.Action.PANIC)
		{
			return 5;
		}
		return 0;
	}
}
