using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_TableFourNonAction : CharacterState_DecopartsBase
{
	private const int SEATCOUNT = 4;

	private TableFourNonAction m_Table;

	private TableFourNonAction.RoutineParam m_Param;

	public CharacterState_Decoparts_TableFourNonAction(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_TableFourNonAction)
	{
	}

	public override void OnFinished()
	{
		if (m_Table != null)
		{
			m_Table.Finish(m_Param);
		}
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		m_Table.Finish(m_Param);
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Param = (TableFourNonAction.RoutineParam)param_;
		m_Table = (TableFourNonAction)decoparts;
		KeepGotoNoNormalize(m_Param.sitStartPoint);
		yield return null;
		character.Direction = character.GetDirectionByVector(m_Param.sitStartPoint - m_Param.sitPoint);
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown2, m_Param.sitPoint, m_Table.sittingTime);
		yield return null;
		SetLookDirection(m_Param.lookPoint);
		PlayLoop(CharaAnime.Sit2);
		float sitTime = Random.Range(m_Table.minSitTime, m_Table.maxSitTime);
		WaitForSecondWithRequestingAbort(sitTime);
		yield return null;
		SetLookDirection(m_Param.sitStartPoint);
		PlayAnimeAndMoveAsync(CharaAnime.Situp2, m_Param.sitStartPoint, m_Table.sittingTime);
		yield return null;
		GotoRunningOrWalkNoNormalizeIfAbort(m_Param.entryPoint);
		yield return null;
	}
}
