using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Spa : CharacterState_DecopartsBase
{
	private Spa.RoutineParam routineParam;

	public CharacterState_Decoparts_Spa(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Spa)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (decoparts != null)
		{
			((Spa)decoparts).Finish(routineParam.useFlag);
		}
	}

	private IEnumerator _AnimationWait(GameObject dag, GameObject rice)
	{
		if (dag != null && rice == null)
		{
			while (dag.GetComponent<Animation>().IsPlaying("Spa_dag"))
			{
				yield return null;
			}
			dag.GetComponent<Animation>().Play("Spa_common");
			yield break;
		}
		if (dag == null && rice != null)
		{
			while (rice.GetComponent<Animation>().IsPlaying("Spa_rice"))
			{
				yield return null;
			}
			rice.GetComponent<Animation>().Play("Spa_common");
			yield break;
		}
		while (dag.GetComponent<Animation>().IsPlaying("Spa_dag") || rice.GetComponent<Animation>().IsPlaying("Spa_rice"))
		{
			yield return null;
		}
		dag.GetComponent<Animation>().Play("Spa_common");
		rice.GetComponent<Animation>().Play("Spa_common");
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (Spa.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Spa spa = decoparts.GetComponent<Spa>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 prePosition = basePosition + routineParam.preactionPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		if (!spa.dag.activeSelf && !spa.rice.activeSelf)
		{
			float random = Random.value;
			if (random < routineParam.dagParsent)
			{
				spa.DagAnimationPlay();
				RunAsyncAndBlockedResume(_AnimationWait(spa.dag, null));
			}
			else if (random < routineParam.dagParsent + routineParam.riceParsent)
			{
				spa.RiceAnimationPlay();
				RunAsyncAndBlockedResume(_AnimationWait(null, spa.rice));
			}
			else
			{
				spa.DagAnimationPlay();
				spa.RiceAnimationPlay();
				RunAsyncAndBlockedResume(_AnimationWait(spa.dag, spa.rice));
			}
		}
		HideShadow();
		if (routineParam.actionType == Spa.ActionType.Sleep)
		{
			GotoWalkLinerNoNormalize(toPosition);
			yield return null;
			SetLookDirection(toPosition);
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sleeping);
			float t = 0f;
			float limit = Random.Range(routineParam.minSleepTime, routineParam.maxSleepTime);
			while (t < limit && !RequestingAbort())
			{
				t += Time.deltaTime;
				yield return null;
			}
			PlayAnimeAsync(CharaAnime.SleepEnd);
			yield return null;
		}
		else if (routineParam.actionType == Spa.ActionType.Jump)
		{
			SetLookDirection(toPosition);
			PlayJumpMotionAsync(prePosition);
			yield return null;
			if (Random.value < routineParam.standParsent)
			{
				int term_count = 0;
				int term_playCount = Random.Range(routineParam.minTermCount, routineParam.maxTermCount);
				while (term_count < term_playCount && !RequestingAbort())
				{
					int count = 0;
					int lastRippleCount = -1;
					int playCount = Random.Range(routineParam.minJumpCount, routineParam.maxJumpCount);
					while (count < playCount && !RequestingAbort())
					{
						Debug.Log("count:" + count);
						Debug.Log("playCount:" + playCount);
						SetDirection();
						character.SetFront();
						animeManager.Play(CharaAnime.GladMute);
						exSpriteAnimation anime = animeManager.exSpriteAnime;
						while (animeManager.IsPlaying())
						{
							if (anime.GetCurFrameIndex() == 6 && lastRippleCount != count)
							{
								InstantiateRippleBesideNyanko(spa, routineParam.ripple, character.transform.position);
								lastRippleCount = count;
							}
							yield return null;
						}
						count++;
						yield return null;
					}
					animeManager.Play(CharaAnime.Wait);
					while (animeManager.IsPlaying())
					{
						yield return null;
					}
					term_count++;
					yield return null;
				}
				if (Random.value < 0.8f)
				{
					animeManager.PlayLoop(CharaAnime.HalfSitting);
					yield return null;
					WaitForSecond(Random.Range(routineParam.minEnduranceTime, routineParam.maxEnduranceTime));
					yield return null;
					SetPosition(toPosition);
					PlayAnimeAndMoveAsync(CharaAnime.Sitdown, toPosition, animeManager.GetAnimeLength(CharaAnime.Sitdown));
					yield return null;
					animeManager.PlayLoop(CharaAnime.Sit);
					WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
					yield return null;
					PlayAnimeAndMoveAsync(CharaAnime.Situp, toPosition, animeManager.GetAnimeLength(CharaAnime.Situp));
					yield return null;
				}
				SetLookDirection(fromPosition);
				PlayJumpMotionAsync(fromPosition);
				yield return null;
			}
			else
			{
				animeManager.PlayLoop(CharaAnime.HalfSitting);
				yield return null;
				WaitForSecond(Random.Range(routineParam.minEnduranceTime, routineParam.maxEnduranceTime));
				yield return null;
				SetPosition(toPosition);
				PlayAnimeAndMoveAsync(CharaAnime.Sitdown, toPosition, animeManager.GetAnimeLength(CharaAnime.Sitdown));
				yield return null;
				animeManager.PlayLoop(CharaAnime.Sit);
				WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
				yield return null;
				PlayAnimeAndMoveAsync(CharaAnime.Situp, toPosition, animeManager.GetAnimeLength(CharaAnime.Situp));
				yield return null;
				SetLookDirection(fromPosition);
				PlayJumpMotionAsync(fromPosition);
				yield return null;
			}
		}
		else if (routineParam.actionType == Spa.ActionType.SitBack)
		{
			SetLookDirection(decoparts.GetCenter());
			character.SetBack();
			SetPosition(toPosition);
			PlayAnimeAndMoveAsync(CharaAnime.Sitdown2, toPosition, animeManager.GetAnimeLength(CharaAnime.Sitdown2));
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sit2);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.Situp2, toPosition, animeManager.GetAnimeLength(CharaAnime.Situp2));
			yield return null;
		}
		else if (routineParam.actionType == Spa.ActionType.SitFront)
		{
			SetLookDirection(decoparts.GetCenter());
			character.SetFront();
			SetPosition(toPosition);
			PlayAnimeAndMoveAsync(CharaAnime.Sitdown, toPosition, animeManager.GetAnimeLength(CharaAnime.Sitdown));
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sit);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.Situp, toPosition, animeManager.GetAnimeLength(CharaAnime.Situp));
			yield return null;
		}
		RestoreShadow();
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}

	private void InstantiateRippleBesideNyanko(Spa spa, GameObject rippleeffect, Vector3 nyankoPosition)
	{
		GameObject gameObject = Object.Instantiate(rippleeffect);
		GameObject gameObject2 = Object.Instantiate(rippleeffect);
		gameObject.SetParent(decoparts.transform);
		gameObject2.SetParent(decoparts.transform);
		gameObject.transform.position = nyankoPosition + new Vector3(-0.5f, 0f, 0f);
		gameObject2.transform.position = nyankoPosition + new Vector3(0.5f, 0f, 0f);
		spa.PlayRippleSound();
	}
}
