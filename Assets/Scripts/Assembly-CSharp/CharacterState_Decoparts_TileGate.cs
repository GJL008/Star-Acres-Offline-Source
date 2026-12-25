using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_TileGate : CharacterState_DecopartsBase
{
	private TileGate m_Decoparts;

	private TileGate.RoutineParam m_Param;

	public CharacterState_Decoparts_TileGate(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_TileGate)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish();
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (m_Decoparts != null)
		{
			m_Decoparts.transform.localScale = Vector3.one;
			m_Decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		m_Decoparts.ResetDoor();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (TileGate)decoparts;
		m_Param = (TileGate.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + m_Param.entryPoint;
		Vector3 waitPosition = basePosition + m_Param.waitPoint;
		Vector3 toPosition = basePosition + m_Param.exitPoint;
		character.Direction = ((fromPosition.x < waitPosition.x) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		GotoWalkLinerNoNormalize(waitPosition);
		yield return null;
		animeManager.Play(CharaAnime.Wait);
		while (m_Decoparts.IsPlayingAnimation())
		{
			yield return null;
		}
		RunAsyncAndBlockedResume(m_Decoparts.PlayOpenDoorAnimation());
		yield return null;
		GotoWalkLinerNoNormalize(Vector3.Lerp(waitPosition, toPosition, 0.7f));
		yield return null;
		RunAsyncAndBlockedResume(m_Decoparts.PlayCloseDoorAnimation());
		yield return null;
		GotoWalkLinerNoNormalize(toPosition);
		yield return null;
	}
}
