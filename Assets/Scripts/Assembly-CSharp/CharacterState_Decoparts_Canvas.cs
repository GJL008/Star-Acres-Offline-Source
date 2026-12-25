using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Canvas : CharacterState_DecopartsBase
{
	private Canvas m_Deco;

	private Canvas.RoutineParam m_Param;

	private Vector3 m_BasePos;

	private Vector3 m_EntryPos;

	private Vector3[] m_ActionPos;

	private Vector3 m_ActionCenterPos;

	public CharacterState_Decoparts_Canvas(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Canvas)
	{
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (decoparts != null)
		{
			((Canvas)decoparts).OnDecopartsMoving(m_Param.useFlag);
		}
		animeManager.SetActiveShadow(true);
		yield return null;
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((Canvas)decoparts).Finish(m_Param.useFlag);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Deco = decoparts.GetComponent<Canvas>();
		m_Param = (Canvas.RoutineParam)param_;
		m_BasePos = decoparts.transform.localPosition;
		m_EntryPos = m_BasePos + m_Param.entryPoint;
		m_ActionPos = new Vector3[m_Param.actionPoints.Length];
		for (int i = 0; i < m_Param.actionPoints.Length; i++)
		{
			m_ActionPos[i] = m_BasePos + m_Param.actionPoints[i];
		}
		m_ActionCenterPos = m_ActionPos[1];
		if (m_Deco.IsPainted())
		{
			m_Deco.ErasePicture();
		}
		KeepGotoNoNormalize(m_ActionCenterPos);
		yield return null;
		playing = true;
		while (!RequestingAbort())
		{
			SetDirection(true);
			character.SetBack();
			PlayLoop(CharaAnime.Wait);
			yield return null;
			WaitForSecondWithRequestingAbort(1f);
			yield return null;
			float paintCount = 0f;
			int pictureIndex = Random.Range(0, 3);
			while (!RequestingAbort() && !((float)m_Param.paintCount < paintCount))
			{
				PlayAnimeAsync(CharaAnime.Paint);
				yield return null;
				m_Deco.Paint(pictureIndex, paintCount / (float)m_Param.paintCount);
				paintCount++;
			}
			SetDirection(true);
			character.SetBack();
			PlayLoop(CharaAnime.Wait);
			yield return null;
			WaitForSecondWithRequestingAbort(1f);
			yield return null;
			if (RequestingAbort())
			{
				continue;
			}
			if (Random.Range(0, 100) < 90)
			{
				character.SetFront();
				SetDirection();
				if (50 < Random.Range(0, 100))
				{
					PlayAnimeAsync(CharaAnime.FarmCare);
				}
				else
				{
					PlayAnimeAsync(CharaAnime.Glad, 2);
				}
				yield return null;
				break;
			}
			character.SetFront();
			SetDirection();
			PlayAnimeAsync(CharaAnime.Angry);
			m_Deco.ErasePicture();
			yield return null;
		}
		playing = false;
		GotoWalkLinerNoNormalize(m_EntryPos);
		yield return null;
	}
}
