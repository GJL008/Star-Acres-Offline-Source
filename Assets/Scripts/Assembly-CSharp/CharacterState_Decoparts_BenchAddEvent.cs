using System.Collections;
using System.Linq;
using UnityEngine;

public class CharacterState_Decoparts_BenchAddEvent : CharacterState_DecopartsBase
{
	private BenchAddEvent.RoutineParam m_param;

	public CharacterState_Decoparts_BenchAddEvent(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BenchAddEvent)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((BenchAddEvent)decoparts).Finish(m_param.useFlag);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_param = (BenchAddEvent.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		BenchAddEvent bench = decoparts.GetComponent<BenchAddEvent>();
		Vector3 fromPosition = basePosition + m_param.entryPoint;
		Vector3 toPosition = basePosition + m_param.actionPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, m_param.actionStartTiming);
		ExecuteEvent(BenchAddEvent.ActionEvent.ON_STATE_CHANGE);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		ExecuteEvent(BenchAddEvent.ActionEvent.ON_SIT_START);
		if (m_param.actionType == BenchAddEvent.ActionType.Sit)
		{
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			animeManager.Play(CharaAnime.Sitdown);
			float t = 0f;
			float time = m_param.actionTime;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sit);
		}
		else if (m_param.actionType == BenchAddEvent.ActionType.Dive)
		{
			SetLookDirection(toPosition);
			Bezier2 bezier = new Bezier2(middlePosition, (toPosition + middlePosition) * 0.5f + Character.JumpVector * m_param.diveJumpHeight, toPosition);
			PlayAnimeAsync(CharaAnime.Jump1);
			yield return null;
			animeManager.Play(CharaAnime.Jump2);
			float t2 = 0f;
			float time2 = m_param.actionTime;
			bool switchAnime = false;
			while (t2 < time2)
			{
				t2 += Time.deltaTime;
				float a = Mathf.Clamp01(t2 / time2);
				if (!switchAnime && a > m_param.action2StartTiming)
				{
					animeManager.Play(CharaAnime.Dive);
					switchAnime = true;
				}
				SetPosition(bezier.GetPointAtTime(a));
				yield return null;
			}
			if (bench != null)
			{
				bench.EmmitDustParticle();
			}
			middlePosition = fromPosition + m_param.diveLandingOffset;
		}
		ExecuteEvent(BenchAddEvent.ActionEvent.ON_SIT);
		SetPosition(toPosition);
		WaitForSecondWithRequestingAbort(Random.Range(m_param.minSitTime, m_param.maxSitTime));
		yield return null;
		SetLookDirectionLR(fromPosition);
		ExecuteEvent(BenchAddEvent.ActionEvent.ON_STAND);
		animeManager.Play(CharaAnime.Situp);
		float t3 = 0f;
		float time3 = m_param.situpTime;
		while (t3 < time3)
		{
			t3 += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, middlePosition, t3 / time3));
			yield return null;
		}
		SetPosition(middlePosition);
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}

	private void ExecuteEvent(BenchAddEvent.ActionEvent _type)
	{
		foreach (BenchAddEvent.ActionEventData item in m_param.actionEventList.Where((BenchAddEvent.ActionEventData d) => d.onType == _type))
		{
			if (item.seList.Count > 0)
			{
				int index = Random.Range(0, item.seList.Count);
				EL_Singleton<SoundManager>.GetInstance().Play(item.seList[index]);
			}
		}
	}
}
