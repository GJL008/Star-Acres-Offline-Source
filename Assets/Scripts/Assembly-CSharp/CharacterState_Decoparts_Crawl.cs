using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Crawl : CharacterState_DecopartsBase
{
	private Crawl m_Decoparts;

	private Crawl.RoutineParam m_Param;

	public CharacterState_Decoparts_Crawl(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Crawl)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish(m_Param.useMask);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (m_Decoparts != null)
		{
			m_Decoparts.transform.localScale = Vector3.one;
			m_Decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (Crawl)decoparts;
		m_Param = (Crawl.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + m_Param.entryPoint;
		Vector3 middlePosition = basePosition + m_Param.middlePoint;
		Vector3 toPosition = basePosition + m_Param.crawlPoint;
		Vector3 exitPosition = basePosition + m_Param.exitPoint;
		character.Direction = ((fromPosition.x < middlePosition.x) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		GotoWalkLinerNoNormalize(middlePosition);
		yield return null;
		if ((fromPosition.y < middlePosition.y) ? true : false)
		{
			animeManager.PlayLoop(CharaAnime.CrawlBack);
			float t = 0f;
			float time = m_Param.crawlTime;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
				yield return null;
			}
		}
		else
		{
			animeManager.PlayLoop(CharaAnime.CrawlFront);
			float t2 = 0f;
			float time2 = m_Param.crawlTime;
			while (t2 < time2)
			{
				t2 += Time.deltaTime;
				SetPosition(Vector3.Lerp(middlePosition, toPosition, t2 / time2));
				yield return null;
			}
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}
}
