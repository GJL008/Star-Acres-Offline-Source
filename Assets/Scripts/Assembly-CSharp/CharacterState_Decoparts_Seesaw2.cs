using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Seesaw2 : CharacterState_DecopartsBase
{
	private Seesaw.RoutineParam routineParam;

	private Seesaw seesaw;

	public CharacterState_Decoparts_Seesaw2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Seesaw2)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		SetRotate(0f);
		if (seesaw != null)
		{
			seesaw.Finish(routineParam);
		}
	}

	private SeesawBoard.CharaTransform _GetTransform()
	{
		return seesaw.GetCatTransform(routineParam);
	}

	private IEnumerator _Walking()
	{
		Vector3 move = seesaw.GetCenterCharaPosition(0.5f);
		SetLookDirection(move);
		PlayJumpMotionAsync(move);
		yield return null;
		bool turn = true;
		float t = 0.5f;
		float speed = Random.Range(seesaw.minSpeedByCenterChara, seesaw.maxSpeedByCenterChara);
		float time = 2f;
		bool wait = false;
		animeManager.PlayLoop(CharaAnime.Run);
		while (!RequestingAbort() && (seesaw.IsRowed() || time > 0f) && !seesaw.IsJumpeMode())
		{
			float dt = Time.deltaTime;
			time -= dt;
			if (wait)
			{
				if (!animeManager.IsPlaying())
				{
					animeManager.PlayLoop(CharaAnime.Wait);
				}
				if (seesaw.IsEdgeAngular())
				{
					animeManager.PlayLoop(CharaAnime.Run);
					wait = false;
				}
			}
			if (!wait)
			{
				t += ((!turn) ? (0f - speed) : speed) * dt;
			}
			bool beforeWait = wait;
			if (t < 0f)
			{
				t = 0f;
				turn = true;
				wait = Random.Range(0, 100) < seesaw.centerCharaAsyncParsent;
			}
			else if (t > 1f)
			{
				t = 1f;
				turn = false;
				wait = Random.Range(0, 100) < seesaw.centerCharaAsyncParsent;
			}
			if (wait && wait != beforeWait)
			{
				if (Random.Range(0, 100) < 20)
				{
					character.SetFront();
					animeManager.Play(CharaAnime.FarmCare);
				}
				else
				{
					animeManager.PlayLoop(CharaAnime.Wait);
				}
			}
			move = seesaw.GetCenterCharaPosition(t);
			SetLookDirection(move);
			SetPosition(move);
			yield return null;
		}
		SetLookDirection(routineParam.sitStartPoint);
		PlayJumpMotionAsync(routineParam.sitStartPoint);
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (Seesaw.RoutineParam)param_;
		seesaw = decoparts.GetComponent<Seesaw>();
		KeepGotoNoNormalize(routineParam.sitStartPoint);
		yield return null;
		bool watched = false;
		if (!RequestingAbort())
		{
			if (!seesaw.IsJumpeMode())
			{
				RunAsyncAndBlockedResume(_Walking());
				yield return null;
			}
			if (!RequestingAbort() && seesaw.IsJumpeMode())
			{
				float time = 2f;
				bool glad = false;
				watched = true;
				while (!RequestingAbort() && (seesaw.IsRowed() || time > 0f))
				{
					float dt = Time.deltaTime;
					time -= dt;
					Vector3? p = seesaw.GetJumpCharaPosition();
					if (p.HasValue)
					{
						bool left = p.Value.x < GetPosition().x;
						character.SetLeftOrRight(left);
						character.SetFrontOrBack(left ^ seesaw.IsTurned());
						if (!glad)
						{
							animeManager.Play(CharaAnime.GladMute2, 2, () =>
							{
								animeManager.PlayLoop(CharaAnime.Wait);
							});
						}
						glad = true;
					}
					else
					{
						animeManager.PlayLoop(CharaAnime.Wait);
						glad = false;
					}
					yield return null;
				}
			}
		}
		if (!RequestingAbort())
		{
			if (watched || Random.Range(0, 2) == 0)
			{
				PlayAnimeAsync(CharaAnime.Glad, 3);
			}
			else
			{
				PlayAnimeAsync(CharaAnime.FarmCare);
			}
			yield return null;
		}
		else
		{
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
		}
		GotoRunningOrWalkNoNormalizeIfAbort(routineParam.entryPoint);
		yield return null;
	}
}
