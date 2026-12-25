using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SnoopyCampfire : CharacterState_DecopartsBase
{
	private SnoopyCampfire SnoopyCampfire;

	private SnoopyCampfire.RoutineParam routineParam;

	public CharacterState_Decoparts_SnoopyCampfire(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SnoopyCampfire)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((SnoopyCampfire)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
			((SnoopyCampfire)decoparts).Finish(routineParam.useFlag);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (SnoopyCampfire.RoutineParam)param_;
		SnoopyCampfire = decoparts.GetComponent<SnoopyCampfire>();
		Vector3 fromPosition = routineParam.entryPoint;
		Vector3 toPosition = routineParam.actionPoint;
		Vector3 middlePosition = routineParam.middlePoint;
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		KeepGotoNoNormalize(toPosition);
		yield return null;
		playing = true;
		if (fromPosition.x > character.transform.position.x)
		{
			character.SetRight();
		}
		else
		{
			character.SetLeft();
		}
		if (routineParam.actionType == SnoopyCampfire.ActionType.SitAround)
		{
			if (Random.Range(0, 99) < 50)
			{
				animeManager.PlayLoop(CharaAnime.Crouch);
				for (float t = 0f; t < Random.Range(routineParam.minSitTime, routineParam.maxSitTime); t += Time.deltaTime)
				{
					if (RequestingAbort())
					{
						break;
					}
					yield return null;
				}
			}
			else
			{
				animeManager.PlayLoop(CharaAnime.Wait);
				bool surprised = false;
				for (float t2 = 0f; t2 < Random.Range(routineParam.minSitTime, routineParam.maxSitTime); t2 += Time.deltaTime)
				{
					if (RequestingAbort())
					{
						break;
					}
					if (Random.Range(0, 99) < SnoopyCampfire.SURPRISE_PERCENT && Random.Range(routineParam.minSitTime, routineParam.maxSitTime) * (float)Random.Range(0, 1) < t2 && !surprised)
					{
						PlayAnimeAsync(CharaAnime.SurpriseMute);
						surprised = true;
						yield return null;
						animeManager.PlayLoop(CharaAnime.Wait);
					}
					yield return null;
				}
			}
		}
		else if (routineParam.actionType == SnoopyCampfire.ActionType.Cooking)
		{
			animeManager.PlayLoop(CharaAnime.Facility_BBQGRILL);
			float maxPlayTime = animeManager.GetAnimeLength(CharaAnime.Facility_BBQGRILL) * (float)Random.Range(1, 5);
			for (float t3 = 0f; t3 < maxPlayTime; t3 += Time.deltaTime)
			{
				if (RequestingAbort())
				{
					break;
				}
				yield return null;
			}
		}
		else if (routineParam.actionType == SnoopyCampfire.ActionType.Waiting)
		{
			if (Random.Range(0, 99) < SnoopyCampfire.WAIT_PERCENT)
			{
				if (Random.Range(0, 99) < 50)
				{
					animeManager.PlayLoop(CharaAnime.Crouch);
					for (float t4 = 0f; t4 < Random.Range(routineParam.minSitTime, routineParam.maxSitTime); t4 += Time.deltaTime)
					{
						if (RequestingAbort())
						{
							break;
						}
						yield return null;
					}
				}
				else
				{
					PlayAnimeAsync(CharaAnime.SleepBegin);
					yield return null;
					animeManager.PlayLoop(CharaAnime.Sleeping);
					for (float t5 = 0f; t5 < Random.Range(routineParam.minSitTime, routineParam.maxSitTime); t5 += Time.deltaTime)
					{
						if (RequestingAbort())
						{
							break;
						}
						yield return null;
					}
					PlayAnimeAsync(CharaAnime.SleepEnd);
					yield return null;
				}
			}
			else
			{
				for (int i = 0; i < 6; i++)
				{
					PlayAnimeAsync(CharaAnime.Sing);
					yield return null;
				}
			}
		}
		playing = false;
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		KeepGotoNoNormalize(fromPosition);
		yield return null;
	}
}
