using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Sing : CharacterState_DecopartsBase
{
	private MikeStand.RoutineParam routineParam;

	public CharacterState_Decoparts_Sing(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Sing)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((MikeStand)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		playing = false;
		EL_Singleton<SoundManager>.GetInstance().StopSE(SoundManager.SE.Vocal);
		if (decoparts != null)
		{
			((MikeStand)decoparts).Finish(routineParam.useFlag);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (MikeStand.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		MikeStand mikeStand = decoparts.GetComponent<MikeStand>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		KeepGotoNoNormalize(toPosition);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		WaitForSecond(1f);
		yield return null;
		int counter = 0;
		int maxSingCount = Random.Range(3, 5);
		while (counter < maxSingCount && !RequestingAbort())
		{
			if (!EL_Singleton<SoundManager>.GetInstance().IsPlayingSE(SoundManager.SE.Vocal))
			{
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Vocal);
				Transform child = mikeStand.transform.Find("stand");
				if (child != null)
				{
					PlaySinging(child.GetComponent<Renderer>());
				}
				counter++;
			}
			if (!animeManager.IsPlaying())
			{
				animeManager.Play(CharaAnime.Sing);
			}
			yield return null;
		}
		while ((EL_Singleton<SoundManager>.GetInstance().IsPlayingSE(SoundManager.SE.Vocal) || animeManager.IsPlaying()) && !RequestingAbort())
		{
			yield return null;
		}
		if (RequestingAbort())
		{
			EL_Singleton<SoundManager>.GetInstance().StopSE(SoundManager.SE.Vocal);
		}
		GotoWalkLinerNoNormalize(fromPosition);
	}

	private void PlaySinging(Renderer renderer)
	{
		if (renderer.isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().DefaultVolumeSE(SoundManager.SE.Vocal);
		}
		else
		{
			EL_Singleton<SoundManager>.GetInstance().MuteSE(SoundManager.SE.Vocal);
		}
	}
}
