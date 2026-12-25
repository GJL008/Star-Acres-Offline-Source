using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_JungleGym : CharacterState_DecopartsBase
{
	private JungleGym.RoutineParam m_Param;

	private exSprite m_Shadow;

	public CharacterState_Decoparts_JungleGym(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_JungleGym)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((JungleGym)decoparts).Finish(m_Param.useMask);
		}
		if (m_Shadow != null)
		{
			m_Shadow.color = new Color(1f, 1f, 1f, 1f);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (m_Shadow != null)
		{
			m_Shadow.color = new Color(1f, 1f, 1f, 1f);
		}
		if (m_Param != null)
		{
			Vector3 basePosition = decoparts.transform.localPosition;
			SetPosition(basePosition + m_Param.entryPoint);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		m_Param = (JungleGym.RoutineParam)_param;
		playing = true;
		m_Shadow = character.transform.Find("Shadow").GetComponent<exSprite>();
		switch (m_Param.animeType)
		{
		case CharaAnime.Walk:
			RunAsyncAndBlockedResume(WalkIn());
			yield return null;
			break;
		case CharaAnime.Sit:
			m_Shadow.color = new Color(1f, 1f, 1f, 0f);
			RunAsyncAndBlockedResume(SitOn());
			yield return null;
			break;
		case CharaAnime.Sleeping:
			m_Shadow.color = new Color(1f, 1f, 1f, 0f);
			RunAsyncAndBlockedResume(SleepOn());
			yield return null;
			break;
		}
		playing = false;
	}

	private IEnumerator WalkIn()
	{
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPoint = basePosition + m_Param.entryPoint;
		Vector3[] walkPathes = new Vector3[m_Param.walkPathes.Length];
		for (int index = 0; index < m_Param.walkPathes.Length; index++)
		{
			walkPathes[index] = basePosition + m_Param.walkPathes[index];
		}
		character.SetBack();
		for (int i = 0; i < walkPathes.Length; i++)
		{
			Vector3 toPos = walkPathes[i];
			Vector3 fromPos = GetPosition();
			float limit = ((Vector2)(toPos - fromPos)).magnitude / character.WalkSpeed;
			float t = 0f;
			animeManager.Play(CharaAnime.Walk);
			character.Direction = (Character.DIRECTION)(((fromPos.x < toPos.x) ? 1 : 0) | 0);
			if (toPos.y < fromPos.y)
			{
				character.SetFront();
			}
			else
			{
				character.SetBack();
			}
			while (t < limit && !RequestingAbort())
			{
				SetPosition(Vector3.Lerp(fromPos, toPos, t / limit));
				t += Time.deltaTime;
				yield return null;
			}
			if (RequestingAbort())
			{
				break;
			}
			if (i == m_Param.walkActionIndex)
			{
				animeManager.PlayLoop(CharaAnime.Crouch);
				WaitForSecondWithRequestingAbort(Random.Range(m_Param.minWalkActionTime, m_Param.maxWalkActionTime));
				yield return null;
			}
		}
		if (!RequestingAbort())
		{
			yield break;
		}
		Vector3[] abortRoutes = null;
		abortRoutes = ((!(0f < character.transform.localPosition.x - basePosition.x)) ? new Vector3[2]
		{
			walkPathes[0],
			entryPoint
		} : new Vector3[1] { walkPathes[walkPathes.Length - 1] });
		for (int j = 0; j < abortRoutes.Length; j++)
		{
			Vector3 toPos2 = abortRoutes[j];
			Vector3 fromPos2 = GetPosition();
			float limit2 = ((Vector2)(toPos2 - fromPos2)).magnitude / character.RunningSpeed;
			float t2 = 0f;
			animeManager.Play(CharaAnime.Run);
			character.Direction = (Character.DIRECTION)(((fromPos2.x < toPos2.x) ? 1 : 0) | 0);
			if (toPos2.y < fromPos2.y)
			{
				character.SetFront();
			}
			else
			{
				character.SetBack();
			}
			while (t2 < limit2)
			{
				SetPosition(Vector3.Lerp(fromPos2, toPos2, t2 / limit2));
				t2 += Time.deltaTime;
				yield return null;
			}
		}
	}

	private IEnumerator SitOn()
	{
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + m_Param.entryPoint;
		Vector3 sitLandPosition = basePosition + m_Param.sitLandPoint;
		Vector3 sitRotatePosition = basePosition + m_Param.sitRotatePoint;
		Vector3 sitPosition = basePosition + m_Param.sitPoint;
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + sitLandPosition) * 0.5f + Character.JumpVector * 2f, sitLandPosition);
		character.Direction = (Character.DIRECTION)(((entryPosition.x < sitLandPosition.x) ? 1 : 0) | 2);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((entryPosition.x < sitLandPosition.x) ? 1 : 0) | 2);
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t = 0f;
		while (t < limit)
		{
			SetPosition(bezier.GetPointAtTime(t / limit));
			t += Time.deltaTime;
			yield return null;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		WaitForSecond(0.2f);
		yield return null;
		character.SetFront();
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		WaitForSecond(0.2f);
		yield return null;
		character.Direction = (Character.DIRECTION)(((sitLandPosition.x < sitPosition.x) ? 1 : 0) | 0);
		SetPosition(sitRotatePosition);
		WaitForSecond(0.4f);
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown, sitPosition, animeManager.GetAnimeLength(CharaAnime.Sitdown));
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sit);
		WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSitTime, m_Param.maxSitTime));
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Situp, sitLandPosition, animeManager.GetAnimeLength(CharaAnime.Situp));
		yield return null;
		Bezier2 bezier2 = new Bezier2(sitLandPosition, (sitLandPosition + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < sitLandPosition.x)) ? 1 : 0) | 0);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < sitLandPosition.x)) ? 1 : 0) | 0);
		character.SetFront();
		animeManager.Play(CharaAnime.Jump2);
		float limit2 = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t2 = 0f;
		while (t2 < limit2)
		{
			SetPosition(bezier2.GetPointAtTime(t2 / limit2));
			t2 += Time.deltaTime;
			yield return null;
		}
		SetPosition(entryPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}

	private IEnumerator SleepOn()
	{
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + m_Param.entryPoint;
		Vector3 sleepPosition = basePosition + m_Param.sleepPoint;
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + sleepPosition) * 0.5f + Character.JumpVector * 2f, sleepPosition);
		character.Direction = (Character.DIRECTION)(((entryPosition.x < sleepPosition.x) ? 1 : 0) | 0);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((entryPosition.x < sleepPosition.x) ? 1 : 0) | 0);
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t = 0f;
		while (t < limit)
		{
			SetPosition(bezier.GetPointAtTime(t / limit));
			t += Time.deltaTime;
			yield return null;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		yield return new WaitForSeconds(0.2f);
		do
		{
			if (Random.Range(0, 100) > 50)
			{
				SetDirection(true);
				PlayAnimeAsync(CharaAnime.FarmCare);
				yield return null;
				SetDirection();
				PlayAnimeAsync(CharaAnime.FarmCare);
				yield return null;
			}
			else
			{
				SetDirection(true);
				PlayAnimeAsync(CharaAnime.Wait);
				yield return null;
				PlayAnimeAsync(CharaAnime.DrumNoTool, 4);
				yield return null;
				SetDirection();
				PlayAnimeAsync(CharaAnime.DrumNoTool, 4);
				yield return null;
				PlayAnimeAsync(CharaAnime.Wait);
				yield return null;
			}
		}
		while (Random.Range(0, 100) > 50);
		SetDirection(true);
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sleeping);
		float t2 = 0f;
		float limit2 = Random.Range(m_Param.minSleepTime, m_Param.maxSleepTime);
		while (t2 < limit2 && !RequestingAbort())
		{
			t2 += Time.deltaTime;
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
		Bezier2 bezier2 = new Bezier2(sleepPosition, (sleepPosition + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		SetDirection(true);
		character.SetBack();
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		SetDirection(true);
		character.SetBack();
		animeManager.Play(CharaAnime.Jump2);
		float limit3 = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t3 = 0f;
		while (t3 < limit3)
		{
			SetPosition(bezier2.GetPointAtTime(t3 / limit3));
			t3 += Time.deltaTime;
			yield return null;
		}
		SetPosition(entryPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}
}
