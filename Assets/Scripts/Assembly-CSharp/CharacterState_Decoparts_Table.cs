using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Table : CharacterState_DecopartsBase
{
	private const int SEATCOUNT = 4;

	private Table table;

	private Table.RoutineParam param;

	public CharacterState_Decoparts_Table(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Table)
	{
	}

	public override void OnFinished()
	{
		if (table != null)
		{
			table.Finish(param);
		}
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (param.teaPourFlag)
		{
			ResetTable();
		}
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		table.Finish(param);
		return base.OnDecopartsMoving();
	}

	public void ResetTable()
	{
		for (int i = 0; i < 4; i++)
		{
			table.PlayTeaAnimationDefault(i);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		param = (Table.RoutineParam)param_;
		table = (Table)decoparts;
		KeepGotoNoNormalize(param.sitStartPoint);
		yield return null;
		character.Direction = character.GetDirectionByVector(param.sitStartPoint - param.sitPoint);
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown2, param.sitPoint, table.sittingTime);
		yield return null;
		SetLookDirection(param.lookPoint);
		animeManager.SetActiveShadow(false);
		if (param.teaPourFlag)
		{
			switch (param.index)
			{
			case 0:
			{
				PlayLoop(CharaAnime.Sit2);
				table.PlayTeaAnimationBegin(0);
				float sitTime4 = Random.Range(table.minSitTime, table.maxSitTime);
				WaitForSecondWithRequestingAbort(sitTime4);
				yield return null;
				SetLookDirection(param.sitStartPoint);
				PlayAnimeAndMoveAsync(CharaAnime.Situp2, param.sitStartPoint, table.sittingTime);
				yield return null;
				GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
				table.PlayTeaAnimationEnd(0);
				yield return null;
				break;
			}
			case 1:
			{
				PlayLoop(CharaAnime.Sit2);
				table.PlayTeaAnimationBegin(1);
				float sitTime6 = Random.Range(table.minSitTime, table.maxSitTime);
				WaitForSecondWithRequestingAbort(sitTime6);
				yield return null;
				SetLookDirection(param.sitStartPoint);
				PlayAnimeAndMoveAsync(CharaAnime.Situp2, param.sitStartPoint, table.sittingTime);
				yield return null;
				GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
				table.PlayTeaAnimationEnd(1);
				yield return null;
				break;
			}
			case 2:
			{
				PlayLoop(CharaAnime.Sit2);
				WaitForSecondWithRequestingAbort(1f);
				yield return null;
				PlayLoopOnlyOnce(CharaAnime.TeaPourBegin);
				table.PlayTeapotBeginAnimationL();
				yield return null;
				WaitForSecondWithRequestingAbort(0.25f);
				yield return null;
				PlayLoopOnlyOnce(CharaAnime.TeaPourMiddle);
				table.PlayTeapotMiddleAnimationL();
				table.PlayTeaAnimationBegin(2);
				yield return null;
				WaitForSecondWithRequestingAbort(3f);
				yield return null;
				PlayLoopOnlyOnce(CharaAnime.TeaPourEnd);
				table.PlayTeapotEndAnimationL();
				yield return null;
				WaitForSecondWithRequestingAbort(0.25f);
				yield return null;
				do
				{
					if (Random.Range(0, 100) > 25)
					{
						int repeat4 = Random.Range(1, 5);
						PlayAnimeAsync(CharaAnime.SitShake, repeat4);
						yield return null;
					}
					else
					{
						PlayLoop(CharaAnime.Sit2);
						float sitTime5 = Random.Range(2f, 10f);
						WaitForSecondWithRequestingAbort(sitTime5);
						yield return null;
					}
				}
				while (Random.Range(0, 100) > 10 && !RequestingAbort());
				PlayLoop(CharaAnime.Sit2);
				float lastSitTime3 = Random.Range(table.minSitTime, table.maxSitTime);
				WaitForSecondWithRequestingAbort(lastSitTime3);
				yield return null;
				SetLookDirection(param.sitStartPoint);
				PlayAnimeAndMoveAsync(CharaAnime.Situp2, param.sitStartPoint, table.sittingTime);
				yield return null;
				GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
				table.PlayTeaAnimationEnd(2);
				yield return null;
				break;
			}
			case 3:
			{
				PlayLoop(CharaAnime.Sit2);
				WaitForSecondWithRequestingAbort(1f);
				yield return null;
				PlayLoopOnlyOnce(CharaAnime.TeaPourBegin);
				table.PlayTeapotBeginAnimationR();
				yield return null;
				WaitForSecondWithRequestingAbort(0.25f);
				yield return null;
				PlayLoopOnlyOnce(CharaAnime.TeaPourMiddle);
				table.PlayTeapotMiddleAnimationR();
				table.PlayTeaAnimationBegin(3);
				yield return null;
				WaitForSecondWithRequestingAbort(2f);
				yield return null;
				PlayLoopOnlyOnce(CharaAnime.TeaPourEnd);
				table.PlayTeapotEndAnimationR();
				yield return null;
				WaitForSecondWithRequestingAbort(0.25f);
				yield return null;
				do
				{
					if (Random.Range(0, 100) > 25)
					{
						int repeat3 = Random.Range(1, 5);
						PlayAnimeAsync(CharaAnime.SitShake, repeat3);
						yield return null;
					}
					else
					{
						PlayLoop(CharaAnime.Sit2);
						float sitTime3 = Random.Range(2f, 10f);
						WaitForSecondWithRequestingAbort(sitTime3);
						yield return null;
					}
				}
				while (Random.Range(0, 100) > 10 && !RequestingAbort());
				PlayLoop(CharaAnime.Sit2);
				float lastSitTime2 = Random.Range(table.minSitTime, table.maxSitTime);
				WaitForSecondWithRequestingAbort(lastSitTime2);
				yield return null;
				SetLookDirection(param.sitStartPoint);
				PlayAnimeAndMoveAsync(CharaAnime.Situp2, param.sitStartPoint, table.sittingTime);
				yield return null;
				GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
				table.PlayTeaAnimationEnd(3);
				yield return null;
				break;
			}
			}
		}
		else
		{
			PlayLoop(CharaAnime.Sit2);
			float sitTime7 = Random.Range(table.minSitTime, table.maxSitTime);
			WaitForSecondWithRequestingAbort(sitTime7);
			yield return null;
			SetLookDirection(param.sitStartPoint);
			PlayAnimeAndMoveAsync(CharaAnime.Situp2, param.sitStartPoint, table.sittingTime);
			yield return null;
			animeManager.SetActiveShadow(true);
			GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
			yield return null;
		}
	}
}
