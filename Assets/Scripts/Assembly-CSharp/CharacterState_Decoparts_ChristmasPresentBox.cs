using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_ChristmasPresentBox : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private Animation parentAnimation;

	public CharacterState_Decoparts_ChristmasPresentBox(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_ChristmasPresentBox)
	{
	}

	public override void OnFinished()
	{
		parentAnimation.Stop();
		GotoWalkLiner(defaultPosition);
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		parentAnimation.Stop();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		if (decoparts != null)
		{
			((ChristmasPresentBox)decoparts).Finish();
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		ChristmasPresentBox.RoutineParam routineParam = (ChristmasPresentBox.RoutineParam)param_;
		ChristmasPresentBox pool = (ChristmasPresentBox)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 jumpPosition = decoparts.transform.localPosition + routineParam.jumpPoint;
		Vector3 sleepPosition = decoparts.transform.localPosition + routineParam.sleepPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		Animation pumpkinBox_LidAnimation = routineParam.pumpkinBox_LidAnimation;
		parentAnimation = routineParam.parentAnimation;
		Log();
		float sleepMinTime = routineParam.sleepingMinTime;
		float sleepMaxTime = routineParam.sleepingMaxTime;
		float closeMinTime = routineParam.closeMinTime;
		float closeMaxTime = routineParam.closeMaxTime;
		int sleepCloseLibRate = routineParam.sleepLibCloseRate;
		int jumpRate = routineParam.jumpRate;
		playing = true;
		UpdateCharacterDivision(true);
		pumpkinBox_LidAnimation.Play(pumpkinBox_LidAnimation.name + "_open");
		yield return null;
		SetDirection(true);
		character.SetBack();
		PlayJumpMotionAsync(jumpPosition);
		yield return null;
		int j_rate = Random.Range(0, 100);
		if (j_rate > jumpRate)
		{
			SetPosition(sleepPosition);
			SetDirection();
			character.SetFront();
			animeManager.Play(CharaAnime.SleepBegin);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			float sleep_time = Random.Range(closeMinTime, closeMaxTime);
			float sleep_deltatime = 0f;
			animeManager.PlayLoop(CharaAnime.Sleeping);
			int s_rate = Random.Range(0, 100);
			if (s_rate < sleepCloseLibRate)
			{
				pumpkinBox_LidAnimation.Play(pumpkinBox_LidAnimation.name + "_close");
				parentAnimation.Play("HalloweenPumpkinBoxAnimation");
				float close_time = Random.Range(sleepMinTime, sleepMaxTime);
				float close_deltatime = 0f;
				while (close_deltatime < close_time)
				{
					close_deltatime += Time.deltaTime;
					yield return null;
				}
				parentAnimation.Stop();
				pumpkinBox_LidAnimation.Play(pumpkinBox_LidAnimation.name + "_open");
				if (pumpkinBox_LidAnimation.isPlaying)
				{
					yield return null;
				}
			}
			while (sleep_deltatime < sleep_time)
			{
				sleep_deltatime += Time.deltaTime;
				yield return null;
			}
			animeManager.Play(CharaAnime.SleepEnd);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
		}
		else
		{
			animeManager.PlayLoop(CharaAnime.Crouch);
			pumpkinBox_LidAnimation.Play(pumpkinBox_LidAnimation.name + "_close");
			while (pumpkinBox_LidAnimation.IsPlaying(pumpkinBox_LidAnimation.name + "_close"))
			{
				yield return null;
			}
			float mozomozotime = Random.Range(3f, 6f);
			float mozomozodeltatime = 0f;
			while (mozomozodeltatime < mozomozotime)
			{
				mozomozodeltatime += Time.deltaTime;
				yield return null;
			}
			animeManager.SetActiveShadow(false);
			pumpkinBox_LidAnimation.Play(pumpkinBox_LidAnimation.name + "_jump");
			SetDirection();
			character.SetFront();
			animeManager.Play(CharaAnime.Jump2);
			float nyankodefaultpos = character.transform.localPosition.y;
			float time_j = 0f;
			while (pumpkinBox_LidAnimation.IsPlaying(pumpkinBox_LidAnimation.name + "_jump"))
			{
				time_j += Time.deltaTime;
				float y = 0f;
				y = pumpkinBox_LidAnimation.transform.position.y - 3.5f;
				y = Mathf.Clamp(y, nyankodefaultpos, pumpkinBox_LidAnimation.transform.position.y);
				Vector3 pos = new Vector3(character.transform.localPosition.x, y, character.transform.localPosition.z);
				SetPosition(pos);
				Debug.Log("time_j:" + time_j);
				if (y == nyankodefaultpos && time_j > 1f)
				{
					SetPosition(jumpPosition);
					animeManager.PlayLoop(CharaAnime.Crouch);
				}
				yield return null;
			}
			float yointime = Random.Range(2f, 4f);
			float yoindeltatime = 0f;
			while (yoindeltatime < yointime)
			{
				yoindeltatime += Time.deltaTime;
				yield return null;
			}
			SetPosition(jumpPosition);
			animeManager.PlayLoop(CharaAnime.Crouch);
			pumpkinBox_LidAnimation.Play(pumpkinBox_LidAnimation.name + "_open");
			while (pumpkinBox_LidAnimation.isPlaying)
			{
				yield return null;
			}
			yield return null;
		}
		yield return null;
		Bezier2 bezier_a = new Bezier2(jumpPosition, (jumpPosition + exitPosition) * 0.5f + Character.JumpVector * 2f, exitPosition);
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump2);
		float time_a = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t_a = 0f;
		while (animeManager.IsPlaying())
		{
			float a = Mathf.Clamp01(t_a / time_a);
			SetPosition(bezier_a.GetPointAtTime(a));
			t_a += Time.deltaTime;
			yield return null;
		}
		SetPosition(exitPosition);
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump3);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		yield return null;
		pumpkinBox_LidAnimation.Play(pumpkinBox_LidAnimation.name + "_close");
		playing = false;
		if (decoparts != null)
		{
			((ChristmasPresentBox)decoparts).Finish();
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}

	private void Log()
	{
		Debug.Log("animation:" + parentAnimation.GetComponent<Animation>());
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
