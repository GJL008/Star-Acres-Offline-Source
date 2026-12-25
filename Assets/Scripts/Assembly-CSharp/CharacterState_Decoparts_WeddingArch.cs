using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_WeddingArch : CharacterState_DecopartsBase
{
	private WeddingArch m_Decoparts;

	private WeddingArch.RoutineParam m_Param;

	private Vector3 m_EntryPoint;

	private Vector3 m_ThrethouldPoint;

	private Vector3 m_ExitPoint;

	public CharacterState_Decoparts_WeddingArch(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_WeddingArch)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish(m_Param.index, m_Param.useMask);
			m_Decoparts.ForceStopBellAction();
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (m_Decoparts != null)
		{
			m_Decoparts.transform.localScale = Vector3.one;
			m_Decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
			m_Decoparts.ForceStopBellAction();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (WeddingArch)decoparts;
		m_Param = (WeddingArch.RoutineParam)param_;
		m_EntryPoint = m_Param.entryPoint;
		m_ThrethouldPoint = m_Param.thresholdPoint;
		m_ExitPoint = m_Param.exitPoint;
		SetPosition(m_EntryPoint);
		GotoWalkLinerNoNormalize(m_ThrethouldPoint);
		yield return null;
		m_Decoparts.StartBellAction();
		if (m_Param.isLeft)
		{
			m_Decoparts.RequestLeftHeartAnimation();
		}
		else
		{
			m_Decoparts.RequestRightHeartAnimation();
		}
		PlayAnimeAsync(CharaAnime.Glad, 3);
		yield return null;
		GotoWalkLinerNoNormalize(m_ExitPoint);
		yield return null;
		SetPosition(m_ExitPoint);
	}
}
