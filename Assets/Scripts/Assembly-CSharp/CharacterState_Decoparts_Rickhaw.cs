using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Rickhaw : CharacterState_DecopartsBase
{
	private Rickhaw rickhaw;

	private Rickhaw.RoutineParam param;

	public CharacterState_Decoparts_Rickhaw(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Rickhaw)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (rickhaw != null)
		{
			rickhaw.Release(this, param);
			rickhaw.Finish(param);
		}
	}

	private CharacterState_Decoparts_Rickhaw _GetPartner()
	{
		return rickhaw.GetPartner(param);
	}

	private int _GetPartnerCount()
	{
		return rickhaw.GetPartnerCount(param);
	}

	private IEnumerator _Wait()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		float actionTimer = 0f;
		float limit = rickhaw.maxWaitTime;
		Debug.Log("rickhaw.m_IsRiderAssign:" + rickhaw.m_IsRiderAssign);
		while (!RequestingAbort() && limit > 0f && _GetPartnerCount() != 3)
		{
			float dt = Time.deltaTime;
			actionTimer -= dt;
			limit -= dt;
			if (actionTimer < 0f)
			{
				if (decoparts.GetGotoDecopartsChara() == 0)
				{
					CatController.GotoFreeCatToDecoparts(objManager, false, 1);
				}
				else
				{
					limit += actionTimer * 0.5f;
				}
				if (actionTimer < 0f)
				{
					if (decoparts.GetGotoDecopartsChara() == 0)
					{
						CatController.GotoFreeCatToDecoparts(objManager, false, 1);
					}
					else
					{
						limit += actionTimer * 0.5f;
					}
					Character.DIRECTION beforeDirection = character.Direction;
					character.SetLeftOrRight(Random.Range(0, 2) == 0);
					character.SetFrontOrBack(Random.Range(0, 2) == 0);
					actionTimer = rickhaw.waitActionInterval;
					if (character.Direction != beforeDirection)
					{
						animeManager.UpdateImage();
					}
				}
			}
			yield return null;
		}
		if (_GetPartner() == null)
		{
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		param = (Rickhaw.RoutineParam)param_;
		rickhaw = (Rickhaw)decoparts;
		playing = true;
		if (!RequestingAbort())
		{
			KeepGotoNoNormalize(param.jumpPoint);
			yield return null;
			rickhaw.Assign(this, param);
			RunAsyncAndBlockedResume(_Wait());
			yield return null;
			if (!RequestingAbort() && rickhaw.m_IsRiderAssign && _GetPartnerCount() > 1)
			{
				character.SetFront();
				SetLookDirection(decoparts.GetCenter());
				SetLookDirection(param.ridePoint);
				PlayJumpMotionAsync(param.ridePoint);
				yield return null;
				SetPosition(param.ridePoint);
				if (param.characterIndex == 1 || param.characterIndex == 2)
				{
					SetLookDirection(decoparts.GetCenter());
					PlayAnimeAndMoveAsync(CharaAnime.Sitdown, param.ridePoint, animeManager.GetAnimeLength(CharaAnime.Sitdown));
					yield return null;
					animeManager.PlayLoop(CharaAnime.Sit);
					while (!RequestingAbort() && rickhaw.m_IsPlaying)
					{
						yield return null;
					}
					PlayAnimeAndMoveAsync(CharaAnime.Situp, param.ridePoint, animeManager.GetAnimeLength(CharaAnime.Situp));
					yield return null;
					yield return null;
				}
				else if (param.characterIndex == 0)
				{
					int randomTurm = Random.Range(param.minTurm, param.maxTurm);
					for (int turmCount = 0; turmCount < randomTurm; turmCount++)
					{
						rickhaw.m_IsPlaying = true;
						SetLookDirection(param.lookPoint);
						character.SetFront();
						animeManager.PlayLoop(CharaAnime.HalfSitting);
						yield return null;
						WaitForSecondWithRequestingAbort(0.5f);
						yield return null;
						rickhaw.IsOnRickhaw(true);
						PlayLoop(CharaAnime.Standby_Rickshaw);
						WaitForSecondWithRequestingAbort(Random.Range(2f, 5f));
						yield return null;
						PlayLoop(CharaAnime.Rickshaw);
						WaitForSecondWithRequestingAbort(Random.Range(param.minSitTime, param.maxSitTime));
						yield return null;
						rickhaw.IsOnRickhaw(false);
						animeManager.PlayLoop(CharaAnime.HalfSitting);
						yield return null;
						WaitForSecondWithRequestingAbort(0.5f);
						yield return null;
						PlayAnimeAsync(CharaAnime.FarmCare);
						yield return null;
					}
					rickhaw.IsOnRickhaw(false);
					rickhaw.m_IsPlaying = false;
				}
				SetLookDirection(param.jumpPoint);
				PlayJumpMotionAsync(param.jumpPoint);
				yield return null;
			}
			Debug.Log("characharacharacharacharacharacharacharacharachara:" + param.characterIndex);
			rickhaw.Release(this, param);
			playing = false;
			GotoWalkLinerNoNormalize(param.entryPoint);
			yield return null;
		}
		else
		{
			playing = false;
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
			GotoWalkLinerNoNormalize(param.entryPoint);
			yield return null;
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (rickhaw != null)
		{
			rickhaw.Release(this, param);
			rickhaw.Finish(param);
		}
		yield return null;
	}
}
