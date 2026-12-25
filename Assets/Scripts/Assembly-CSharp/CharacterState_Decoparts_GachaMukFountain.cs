using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_GachaMukFountain : CharacterState_DecopartsBase
{
	private GachapinMockFountain fountain;

	private GachapinMockFountain.RoutineParam routineParam;

	[SerializeField]
	private bool sitting;

	public CharacterState_Decoparts_GachaMukFountain(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_GachaMukFountain)
	{
	}

	public override void OnFinished()
	{
		RestoreShadow();
		base.OnFinished();
		if (decoparts != null)
		{
			((GachapinMockFountain)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (GachapinMockFountain.RoutineParam)param_;
		fountain = decoparts.GetComponent<GachapinMockFountain>();
		Vector3 fromPosition = routineParam.entryPoint;
		Vector3 toPosition = routineParam.actionPoint;
		Vector3 middlePosition = routineParam.middlePoint;
		KeepGotoNoNormalize(fromPosition);
		yield return null;
		playing = true;
		if (routineParam.actionType == GachapinMockFountain.ActionType.SitAround)
		{
			KeepGotoNoNormalize(middlePosition);
			yield return null;
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | ((!(fromPosition.y < toPosition.y + 0.3f)) ? 2 : 0));
			character.Direction = sitDirection;
			animeManager.Play(CharaAnime.Sitdown2);
			sitting = true;
			float t = 0f;
			float time = routineParam.actionTime;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sit2);
			SetPosition(toPosition);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minActionTime, routineParam.maxActionTime));
			yield return null;
			SetLookDirection(fromPosition);
			animeManager.Play(CharaAnime.Situp2);
			t = 0f;
			time = routineParam.actionStartTiming;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(toPosition, middlePosition, t / time));
				yield return null;
			}
			SetPosition(middlePosition);
			playing = false;
			GotoWalkLinerNoNormalize(fromPosition);
			yield return null;
		}
		else
		{
			if (routineParam.actionType != GachapinMockFountain.ActionType.RandomPose)
			{
				yield break;
			}
			sitting = false;
			KeepGotoNoNormalize(toPosition);
			yield return null;
			float nowTime = 0f;
			float waitTime = Random.Range(routineParam.minPlayTime, routineParam.maxPlayTime);
			float actionTime = 0f;
			float actionInterval = 0f;
			animeManager.Play(CharaAnime.Wait);
			SetPosition(toPosition);
			while (nowTime < waitTime && !RequestingAbort())
			{
				if (actionTime == 0f)
				{
					switch (Random.Range(0, 3))
					{
					case 0:
						actionInterval = animeManager.GetAnimeLength(CharaAnime.GachaMukCossack) * 8f;
						animeManager.PlayLoop(CharaAnime.GachaMukCossack);
						break;
					case 1:
						actionInterval = animeManager.GetAnimeLength(CharaAnime.GachaMukHandclap) * 6f;
						animeManager.PlayLoop(CharaAnime.GachaMukHandclap);
						break;
					case 2:
						actionInterval = animeManager.GetAnimeLength(CharaAnime.GachaMukPose) * 4f;
						animeManager.PlayLoop(CharaAnime.GachaMukPose);
						break;
					}
				}
				nowTime += Time.deltaTime;
				actionTime += Time.deltaTime;
				if (actionInterval < actionTime)
				{
					actionTime = 0f;
				}
				yield return null;
			}
			playing = false;
			GotoWalkLinerNoNormalize(fromPosition);
			yield return null;
		}
	}
}
