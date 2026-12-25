using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_CloudRide : CharacterState_DecopartsBase
{
	private CloudRide m_Deco;

	private CloudRide.RoutineParam m_Param;

	private Vector3 m_BasePos;

	private Vector3 m_EntryPos;

	private Vector3 m_ActionPos;

	private Vector3 m_SitPos;

	private Vector3 shadowLocalPosition;

	private Transform shadow;

	private float velocity;

	private float positionY;

	public CharacterState_Decoparts_CloudRide(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_CloudRide)
	{
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		yield return null;
	}

	public override void OnFinished()
	{
		base.OnFinished();
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		if (m_Deco != null)
		{
			m_Deco.Finish();
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Deco = (CloudRide)decoparts;
		m_Param = (CloudRide.RoutineParam)param_;
		m_BasePos = decoparts.transform.localPosition;
		m_EntryPos = m_BasePos + m_Param.entryPoint;
		m_ActionPos = m_BasePos + m_Param.stepPoint;
		m_SitPos = m_BasePos + m_Param.sitPoint;
		shadow = character.transform.Find("Shadow");
		shadowLocalPosition = shadow.localPosition;
		SetDirection();
		animeManager.PlayLoop(CharaAnime.Wait);
		yield return null;
		animeManager.SetActiveShadow(false);
		playing = true;
		RunAsyncAndBlockedResume(_JumpTo());
		yield return null;
		RunAsyncAndBlockedResume(_MainRoutine());
		yield return null;
		RunAsyncAndBlockedResume(_JumpFrom());
		yield return null;
		playing = false;
		animeManager.SetActiveShadow(true);
		GotoWalkLinerNoNormalize(m_EntryPos);
		yield return null;
	}

	private IEnumerator _MainRoutine()
	{
		int i = Random.Range(1, 3);
		while (i > 0 && !RequestingAbort())
		{
			PlayLoop(CharaAnime.Wait);
			yield return null;
			WaitForSecondWithRequestingAbort(1f);
			yield return null;
			SetDirection(true);
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((m_EntryPos.x < m_ActionPos.x) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			PlayAnimeAndMoveAsync(CharaAnime.Sitdown, m_SitPos, -1f);
			WaitForSecond(m_Param.stayAnimTime);
			yield return null;
			int jumpCount = Random.Range(3, 5);
			while (jumpCount > 0 && !RequestingAbort())
			{
				RunAsyncAndBlockedResume(_Jump());
				yield return null;
				jumpCount--;
			}
			PlayAnimeAndMoveAsync(CharaAnime.Situp, m_ActionPos, -1f);
			yield return null;
			i--;
		}
	}

	private IEnumerator _JumpTo()
	{
		RunAsyncAndBlockedResume(_FirstStayAnimation(m_Param.stayAnimTime));
		yield return null;
		Bezier2 bezier = new Bezier2(m_EntryPos, (m_EntryPos + m_ActionPos) * 0.5f + Character.JumpVector * 2f, m_ActionPos);
		if (m_Deco.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPos.x > m_ActionPos.x)) ? 1 : 0) | ((m_EntryPos.x > m_ActionPos.x) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPos.x < m_ActionPos.x) ? 1 : 0) | ((m_EntryPos.x < m_ActionPos.x) ? 2 : 0));
		}
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		if (m_Deco.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPos.x > m_ActionPos.x)) ? 1 : 0) | ((m_EntryPos.x > m_ActionPos.x) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPos.x < m_ActionPos.x) ? 1 : 0) | ((m_EntryPos.x < m_ActionPos.x) ? 2 : 0));
		}
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float now = 0f;
		while (now < limit)
		{
			SetPosition(bezier.GetPointAtTime(now / limit));
			now += Time.deltaTime;
			yield return null;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		m_Deco.PlayAnimationByCharacter();
		WaitForSecond(m_Param.stayAnimTime);
		yield return null;
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
	}

	private IEnumerator _JumpFrom()
	{
		SetPosition(m_ActionPos);
		Bezier2 bezier = new Bezier2(m_ActionPos, (m_ActionPos + m_EntryPos) * 0.5f + Character.JumpVector * 2f, m_EntryPos);
		if (m_Deco.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPos.x > m_ActionPos.x) ? 1 : 0) | ((!(m_EntryPos.x > m_ActionPos.x)) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPos.x < m_ActionPos.x)) ? 1 : 0) | ((!(m_EntryPos.x < m_ActionPos.x)) ? 2 : 0));
		}
		PlayAnimeAsync(CharaAnime.Jump1);
		m_Deco.PlayAnimationByCharacter();
		WaitForSecond(m_Param.stayAnimTime);
		yield return null;
		if (m_Deco.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPos.x > m_ActionPos.x) ? 1 : 0) | ((!(m_EntryPos.x > m_ActionPos.x)) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPos.x < m_ActionPos.x)) ? 1 : 0) | ((!(m_EntryPos.x < m_ActionPos.x)) ? 2 : 0));
		}
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float now = 0f;
		while (now < limit)
		{
			SetPosition(bezier.GetPointAtTime(now / limit));
			now += Time.deltaTime;
			yield return null;
		}
		SetPosition(m_EntryPos);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}

	public IEnumerator _Jump()
	{
		RunAsyncAndBlockedResume(_Jump(m_Deco.Param2, m_Deco.Param3));
		yield return null;
	}

	public IEnumerator _Jump(float upParam, float downParam)
	{
		bool quit1 = false;
		bool quit2 = false;
		positionY = 0f;
		velocity = 2.3f;
		float param1 = m_Deco.Param1;
		float param4 = m_Deco.Param4;
		float param5 = m_Deco.Param5;
		float param6 = m_Deco.Param6;
		float param7 = upParam * Random.Range(1.5f, 1.7f);
		float param8 = downParam * Random.Range(1.5f, 1.7f);
		float dt = Time.deltaTime;
		Vector3 defaultPosition = GetPosition();
		while (true)
		{
			Vector3 position = GetPosition();
			int partition = 16;
			float dt2 = dt / (float)partition;
			for (int d = 0; d < partition; d++)
			{
				if (positionY > 0f)
				{
					velocity += param1 * dt2;
					quit1 = true;
					if (quit2)
					{
						yield break;
					}
				}
				else if (velocity <= 0f)
				{
					velocity += (param1 + positionY * param7) * dt2;
				}
				else
				{
					velocity += param8 * dt2;
					if (quit1)
					{
						quit2 = true;
					}
				}
				positionY += velocity * dt2;
			}
			Vector3 jump = Character.JumpVector;
			if (positionY > 0f)
			{
				decoparts.transform.localScale = Vector3.one;
			}
			else
			{
				float r = Mathf.Min(positionY / param4, param5);
				decoparts.transform.localScale = new Vector3(1f - r * param6, 1f - r, 1f);
				jump.z = 0f;
			}
			Vector3 pos = jump * positionY;
			SetPosition(pos + defaultPosition);
			shadow.localPosition = shadowLocalPosition - pos;
			yield return null;
		}
	}

	protected IEnumerator _FirstStayAnimation(float animTime)
	{
		CloudRide decoRide = (CloudRide)decoparts;
		float now = 0f;
		decoRide.PlayTapAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		yield return null;
	}
}
