using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Turret2 : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	public CharacterState_Decoparts_Turret2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Turret2)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(defaultPosition);
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		RestoreShadow();
		if (decoparts != null)
		{
			((Turret2)decoparts).Finish();
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		Turret2.RoutineParam routineParam = (Turret2.RoutineParam)param_;
		Turret2 turret2 = (Turret2)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 drumPosition = decoparts.transform.localPosition + routineParam.drumPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		playing = true;
		UpdateCharacterDivision(true);
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + drumPosition) * 0.5f + Character.JumpVector * 2f, drumPosition);
		SetDirection();
		character.SetFront();
		animeManager.SetActiveShadow(false);
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump2);
		float time = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t = 0f;
		while (animeManager.IsPlaying())
		{
			float a = Mathf.Clamp01(t / time);
			SetPosition(bezier.GetPointAtTime(a));
			t += Time.deltaTime;
			yield return null;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump3);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		SetDirection();
		character.SetFront();
		SetPosition(drumPosition);
		animeManager.SetActiveShadow(true);
		turret2.SummonVisitor(character);
		animeManager.PlayLoop(CharaAnime.Drum);
		EL_Singleton<SoundManager>.GetInstance().PlayLoop(SoundManager.SE.Torret2, turret2.GetComponent<ObjectManager>().m_MapId);
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(1f);
		float sittime = Random.Range(routineParam.drumTimeMin, routineParam.drumTimeMax);
		float now = 0f;
		float counter = 0f;
		while (now < sittime && !RequestingAbort())
		{
			if (counter < now)
			{
				turret2.GetComponent<Animation>().Play("TurretMove");
				counter++;
			}
			now += Time.deltaTime;
			yield return null;
		}
		yield return null;
		turret2.LeaveVisitor();
		Bezier2 bezier_a = new Bezier2(drumPosition, (drumPosition + exitPosition) * 0.5f + Character.JumpVector * 2f, exitPosition);
		SetDirection(true);
		character.SetBack();
		animeManager.SetActiveShadow(false);
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		SetDirection(true);
		character.SetBack();
		animeManager.Play(CharaAnime.Jump2);
		float time_a = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t_a = 0f;
		while (animeManager.IsPlaying())
		{
			float a2 = Mathf.Clamp01(t_a / time_a);
			SetPosition(bezier_a.GetPointAtTime(a2));
			t_a += Time.deltaTime;
			yield return null;
		}
		SetPosition(exitPosition);
		animeManager.Play(CharaAnime.Jump3);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		yield return null;
		animeManager.SetActiveShadow(true);
		playing = false;
		if (decoparts != null)
		{
			((Turret2)decoparts).Finish();
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}

	private void UpdateCharacterDivision(bool IsEnteringRoom)
	{
		if (IsEnteringRoom)
		{
			character.SetBack();
			if (objManager.TurnFlag)
			{
				character.SetRight();
			}
			else
			{
				character.SetLeft();
			}
		}
		else
		{
			character.SetFront();
			if (objManager.TurnFlag)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
		}
	}
}
