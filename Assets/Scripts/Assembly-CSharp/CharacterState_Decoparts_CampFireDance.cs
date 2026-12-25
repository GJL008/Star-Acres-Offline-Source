using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_CampFireDance : CharacterState_DecopartsBase
{
	private CampFireDance.RoutineParam m_Param;

	public CharacterState_Decoparts_CampFireDance(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_CampFireDance)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((CampFireDance)decoparts).Finish(m_Param.useMask);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (m_Param != null)
		{
			Vector3 basePosition = decoparts.transform.localPosition;
			SetPosition(basePosition + m_Param.entryPoint);
		}
		if (decoparts != null)
		{
			((CampFireDance)decoparts).UnregistSynchronize(m_Param.characterIndex);
			((CampFireDance)decoparts).StopSynchronize();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		m_Param = (CampFireDance.RoutineParam)_param;
		playing = true;
		RunAsyncAndBlockedResume(MainRoutine());
		yield return null;
		playing = false;
	}

	private IEnumerator MainRoutine()
	{
		CampFireDance campFireDance = (CampFireDance)decoparts;
		Vector3 decopartsPos = decoparts.transform.localPosition;
		Vector3 entryPos = decopartsPos + m_Param.entryPoint;
		GotoRunningLiner(campFireDance.GetRoute(m_Param.characterIndex));
		yield return null;
		while (!RequestingAbort())
		{
			GotoRunningLiner(campFireDance.GetPositionFromRatio(m_Param.characterIndex));
			yield return null;
			if (((Vector2)character.transform.localPosition - (Vector2)campFireDance.GetPositionFromRatio(m_Param.characterIndex)).sqrMagnitude > 0.1f)
			{
				continue;
			}
			bool isDancing = true;
			Vector3 reqPosition = Vector3.zero;
			CharaAnime reqAnime = CharaAnime.None;
			campFireDance.RegistSynchronize(m_Param.characterIndex, (bool isPlaying, CharaAnime anime, Vector3 position) =>
			{
				reqAnime = anime;
				reqPosition = position + decopartsPos;
				isDancing = isPlaying;
			});
			campFireDance.StartSynchronize();
			while (true)
			{
				if (isDancing)
				{
					if (reqAnime == CharaAnime.None)
					{
						yield return null;
						continue;
					}
					if (RequestingAbort())
					{
						break;
					}
					animeManager.Play(reqAnime);
					SetLookDirection(reqPosition);
					SetPosition(reqPosition);
					yield return null;
					continue;
				}
				if (Random.Range(0, 100) < 50)
				{
					PlayAnimeAsync(CharaAnime.FarmCare, 1);
					yield return null;
				}
				else
				{
					PlayAnimeAsync(CharaAnime.Glad, 3);
					yield return null;
				}
				break;
			}
			break;
		}
		campFireDance.UnregistSynchronize(m_Param.characterIndex);
		GotoWalkLiner(entryPos);
		yield return null;
	}
}
