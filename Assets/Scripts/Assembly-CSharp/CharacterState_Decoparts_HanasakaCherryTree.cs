using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_HanasakaCherryTree : CharacterState_DecopartsBase
{
	private HanasakaCherryTree m_Decoparts;

	private HanasakaCherryTree.RoutineParam m_Param;

	public CharacterState_Decoparts_HanasakaCherryTree(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_HanasakaCherryTree)
	{
	}

	public override void OnFinished()
	{
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish();
		}
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		m_Decoparts.Finish();
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Param = (HanasakaCherryTree.RoutineParam)param_;
		m_Decoparts = (HanasakaCherryTree)decoparts;
		m_Decoparts.m_DeltaTime = 0f;
		GotoRunningLinerNoNormalize(m_Param.actionPoint);
		yield return null;
		SetLookDirection(m_Param.actionPoint);
		int actionCount = Random.Range(m_Decoparts.minActionCount, m_Decoparts.maxActionCount);
		for (int actionPlayCount = 0; actionPlayCount < actionCount; actionPlayCount++)
		{
			if (RequestingAbort())
			{
				break;
			}
			SetLookDirection(decoparts.GetCenter());
			m_Decoparts.RequestEffect();
			PlayAnimeAsync(CharaAnime.Tamaire);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Wait);
			yield return null;
			float waitTime = 0f;
			while (waitTime < m_Decoparts.m_ActionWaitTime)
			{
				waitTime += Time.deltaTime;
				yield return null;
			}
		}
		if (m_Decoparts.m_IsWither)
		{
			m_Decoparts.RecoverTree();
		}
		yield return new WaitForSeconds(m_Decoparts.m_RecoverWaitTime);
		PlayAnimeAsync(CharaAnime.Glad, 3);
		yield return null;
		GotoRunningOrWalkNoNormalizeIfAbort(m_Param.entryPoint);
		m_Decoparts.Finish();
	}
}
