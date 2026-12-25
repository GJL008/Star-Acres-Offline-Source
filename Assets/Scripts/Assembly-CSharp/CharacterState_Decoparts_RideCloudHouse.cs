using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_RideCloudHouse : CharacterState_DecopartsBase
{
	private const string SHADOW_NAME = "Shadow";

	private CloudHouse m_Deco;

	private CloudHouse.RoutineParam m_Param;

	private Vector3 m_BasePos;

	private Vector3 m_EntryPos;

	private Vector3 m_ActionPos;

	private Vector3 m_SitPos;

	private Vector3 shadowLocalPosition;

	private Transform shadow;

	private float velocity;

	private float positionY;

	private Vector3 basePositon = Vector3.zero;

	public CharacterState_Decoparts_RideCloudHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_RideCloudHouse)
	{
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		playing = false;
		yield return null;
	}

	public override void OnFinished()
	{
		base.OnFinished();
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		if (m_Deco != null)
		{
			m_Deco.FinishRiding();
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Deco = (CloudHouse)decoparts;
		m_Param = (CloudHouse.RoutineParam)param_;
		m_BasePos = decoparts.transform.localPosition;
		m_EntryPos = m_BasePos + m_Param.entryPoint;
		m_ActionPos = m_BasePos + m_Param.stepPoint;
		m_SitPos = m_BasePos + m_Param.sitPoint;
		shadow = character.transform.Find("Shadow");
		shadowLocalPosition = shadow.localPosition;
		SetDirection();
		RunAsyncAndBlockedResume(_FirstStayAnimation(m_Param.stayAnimTime));
		animeManager.PlayLoop(CharaAnime.Wait);
		yield return null;
		WaitForSecond(0.5f);
		yield return null;
		animeManager.SetActiveShadow(false);
		playing = true;
		RunAsyncAndBlockedResume(_JumpTo());
		yield return null;
		basePositon = GetPosition();
		positionY = 0f;
		velocity = 0f;
		int jumpCount = Random.Range(3, 6);
		while (jumpCount > 0 && !RequestingAbort())
		{
			RunAsyncAndBlockedResume(_Jump());
			yield return null;
			jumpCount--;
		}
		RunAsyncAndBlockedResume(_JumpFrom());
		yield return null;
		playing = false;
		animeManager.SetActiveShadow(true);
		GotoWalkLinerNoNormalize(m_EntryPos);
		yield return null;
	}

	private IEnumerator _JumpTo()
	{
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
		PlayAnimeAsync(CharaAnime.Wait);
		SetPosition(bezier.GetPointAtTime(1f));
		yield return null;
		SetDirection(true);
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown, m_SitPos, -1f);
		WaitForSecond(0.3f);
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
		animeManager.Play(CharaAnime.Jump1);
		yield return null;
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump1);
		WaitForSecond(limit);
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
		float limit2 = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float now = 0f;
		while (now < limit2)
		{
			SetPosition(bezier.GetPointAtTime(now / limit2));
			now += Time.deltaTime;
			yield return null;
		}
		SetPosition(m_EntryPos);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}

	protected IEnumerator _Jump()
	{
		RunAsyncAndBlockedResume(_Jump(m_Deco.Param2, m_Deco.Param3));
		yield return null;
	}

	protected IEnumerator _Jump(float upParam, float downParam)
	{
		bool quit1 = false;
		bool quit2 = false;
		float param1 = m_Deco.Param1;
		float param4 = m_Deco.Param4;
		float param5 = m_Deco.Param5;
		float param6 = m_Deco.Param6;
		float param7 = upParam * Random.Range(0.5f, 0.7f);
		float param8 = downParam * Random.Range(0.5f, 0.7f);
		float minVelocity = 0f;
		float dt = Time.deltaTime;
		Vector3 defaultPosition = GetPosition();
		while (true)
		{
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
			SetPosition(pos + basePositon);
			shadow.localPosition = shadowLocalPosition - pos;
			yield return null;
		}
	}

	protected IEnumerator _FirstStayAnimation(float animTime)
	{
		CloudHouse decoRide = (CloudHouse)decoparts;
		float now = 0f;
		decoRide.PlayTapAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
	}
}
