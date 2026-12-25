using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Sofa : CharacterState_DecopartsBase
{
	private Sofa.RoutineParam m_routineParam;

	public CharacterState_Decoparts_Sofa(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Sofa)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((Sofa)decoparts).Finish(m_routineParam.useFlag);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		Sofa sofa = decoparts.GetComponent<Sofa>();
		m_routineParam = (Sofa.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + m_routineParam.entryPoint;
		Vector3 toPosition = basePosition + m_routineParam.actionPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, m_routineParam.actionStartTiming);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 0);
		character.Direction = sitDirection;
		animeManager.Play(CharaAnime.Sitdown);
		float time = m_routineParam.actionTime;
		sofa.PlayFluffySE();
		float t = 0f;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sit);
		SetPosition(toPosition);
		WaitForSecondWithRequestingAbort(Random.Range(m_routineParam.minSitTime, m_routineParam.maxSitTime));
		yield return null;
		SetLookDirectionLR(fromPosition);
		animeManager.Play(CharaAnime.Situp);
		t = 0f;
		time = m_routineParam.situpTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, middlePosition, t / time));
			yield return null;
		}
		SetPosition(middlePosition);
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
