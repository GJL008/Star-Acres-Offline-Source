using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_EatBesideTable : CharacterState_DecopartsBase
{
	private EatBesideTable m_Deco;

	private EatBesideTable.RoutineParam m_Param;

	private Vector3 m_BasePos;

	private Vector3 m_EntryPos;

	private Vector3 m_EatPos;

	private Vector3 m_StayPos;

	private int m_Index;

	private EatBesideTable.Food m_Food;

	private ObjectManager m_ObjManager;

	public CharacterState_Decoparts_EatBesideTable(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_EatBesideTable)
	{
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		animeManager.SetActiveShadow(true);
		if (m_Deco != null)
		{
			m_Deco.Finish(m_Param.useMask);
		}
		if (m_Food != null)
		{
			m_Food.animation.Play((!m_ObjManager.TurnFlag) ? m_Food.AppearAnimName : (m_Food.AppearAnimName + "___turn"));
			m_Food.shadow.SetActive(true);
		}
		yield return null;
	}

	public override void OnFinished()
	{
		base.OnFinished();
		animeManager.SetActiveShadow(true);
		if (m_Deco != null)
		{
			m_Deco.Finish(m_Param.useMask);
		}
		if (m_Food != null)
		{
			m_Food.animation.Play((!m_ObjManager.TurnFlag) ? m_Food.AppearAnimName : (m_Food.AppearAnimName + "___turn"));
			m_Food.shadow.SetActive(true);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Deco = (EatBesideTable)decoparts;
		m_Param = (EatBesideTable.RoutineParam)param_;
		m_BasePos = decoparts.transform.localPosition;
		m_EntryPos = m_BasePos + m_Param.entryPoint;
		m_EatPos = m_BasePos + m_Param.eatPoint;
		m_StayPos = m_BasePos + m_Param.stayPoint;
		m_Index = m_Param.index;
		m_Food = m_Param.food;
		m_ObjManager = m_Param.objManager;
		playing = true;
		RunAsyncAndBlockedResume(_MainAction());
		yield return null;
		playing = false;
		GotoWalkLinerNoNormalize(m_EntryPos);
		yield return null;
	}

	private IEnumerator _MainAction()
	{
		while (!RequestingAbort())
		{
			if (m_Param.isEatMode)
			{
				GotoRunningLinerNoNormalize(m_EatPos);
				yield return null;
				SetDirection();
				PlayAnimeAsync(CharaAnime.Wait);
				yield return null;
				m_Food.animation.Stop();
				WaitForSecond(2f);
				yield return null;
				m_Food.shadow.SetActive(false);
				m_Food.animation.Play((!m_ObjManager.TurnFlag) ? m_Food.EatAnimNames[0] : (m_Food.EatAnimNames[0] + "___turn"));
				PlayAnimeAsync(CharaAnime.EatFood);
				yield return null;
				PlayLoop(CharaAnime.EatFoodWait);
				WaitForSecondWithRequestingAbort(Random.Range(m_Param.minEatInterval, m_Param.maxEatInterval));
				yield return null;
				m_Food.animation.Play((!m_ObjManager.TurnFlag) ? m_Food.EatAnimNames[1] : (m_Food.EatAnimNames[1] + "___turn"));
				PlayAnimeAsync(CharaAnime.EatFood);
				yield return null;
				PlayLoop(CharaAnime.EatFoodWait);
				WaitForSecondWithRequestingAbort(Random.Range(m_Param.minEatInterval, m_Param.maxEatInterval));
				yield return null;
				m_Food.animation.Play((!m_ObjManager.TurnFlag) ? m_Food.EatAnimNames[2] : (m_Food.EatAnimNames[2] + "___turn"));
				PlayAnimeAsync(CharaAnime.EatFood);
				yield return null;
				PlayLoop(CharaAnime.EatFoodWait);
				WaitForSecondWithRequestingAbort(Random.Range(m_Param.minEatInterval, m_Param.maxEatInterval));
				yield return null;
				m_Food.animation.Play((!m_ObjManager.TurnFlag) ? m_Food.EatAnimNames[3] : (m_Food.EatAnimNames[3] + "___turn"));
				PlayAnimeAsync(CharaAnime.EatFood);
				yield return null;
				PlayLoop(CharaAnime.EatFoodWait);
				WaitForSecondWithRequestingAbort(Random.Range(m_Param.minEatInterval, m_Param.maxEatInterval));
				yield return null;
				m_Food.animation.Play((!m_ObjManager.TurnFlag) ? m_Food.VanishAnimName : (m_Food.VanishAnimName + "___turn"));
				PlayLoop(CharaAnime.Wait);
				WaitForSecondWithRequestingAbort(Random.Range(m_Param.minEatInterval, m_Param.maxEatInterval));
				yield return null;
				PlayAnimeAsync(CharaAnime.FarmCare);
				yield return null;
				break;
			}
			KeepGotoNoNormalize(m_StayPos);
			yield return null;
			SetDirection();
			character.SetFront();
			PlayAnimeAsync(CharaAnime.Wait);
			yield return null;
			if (m_Param.nextIndex == 0)
			{
				while (m_Deco.IsMeat0Eaten())
				{
					PlayAnimeAsync(CharaAnime.Wait);
					yield return null;
				}
			}
			else if (m_Param.nextIndex == 1)
			{
				while (m_Deco.IsMeat1Eaten())
				{
					PlayAnimeAsync(CharaAnime.Wait);
					yield return null;
				}
			}
			if (m_Param.isAngryMode)
			{
				yield return null;
				PlayAnimeAsync(CharaAnime.Glad, 2);
				yield return null;
				PlayAnimeAsync(CharaAnime.Angry);
				yield return null;
				break;
			}
			yield return null;
			yield return new WaitForSeconds(0.5f);
			m_Param.isEatMode = true;
			m_Deco.ChangeUseMask(m_Param.useMask, m_Param.nextUseMask);
			m_Param.useMask = m_Param.nextUseMask;
		}
		yield return null;
	}
}
