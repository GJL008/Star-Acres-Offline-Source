using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_GramoPhone : CharacterState_DecopartsBase
{
	private GramoPhone gramoPhone;

	private GramoPhone.RoutineParam routineParam;

	public CharacterState_Decoparts_GramoPhone(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_GramoPhone)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((GramoPhone)decoparts).Finish(routineParam.useFlag, RequestingAbort());
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		yield return new WaitForEndOfFrame();
		playing = false;
		if (decoparts != null)
		{
			((GramoPhone)decoparts).OnMoving(routineParam.useFlag);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (GramoPhone.RoutineParam)param_;
		gramoPhone = (GramoPhone)decoparts;
		Vector3 entryPoint = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 sleepPoint = decoparts.transform.localPosition + routineParam.sleepPoint;
		Vector3 crouchPoint = decoparts.transform.localPosition + routineParam.crouchPoint;
		Vector3 listenPoint = decoparts.transform.localPosition + routineParam.listenPoint;
		float soundTime = 40f;
		int rate = Random.Range(0, 100);
		playing = true;
		if (rate < routineParam.sleepRate)
		{
			KeepGotoNoNormalize(sleepPoint);
			yield return null;
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			ReadyToListenning();
			PlayAnimeAsync(CharaAnime.Sleeping);
			yield return null;
			RunAsyncAndBlockedResume(GramoPhoneIsPlaying(soundTime));
			yield return null;
			gramoPhone.StopGramoPhoneAnimation();
			PlayAnimeAsync(CharaAnime.SleepEnd);
			yield return null;
		}
		else if (rate < routineParam.sleepRate + routineParam.crouchRate)
		{
			KeepGotoNoNormalize(crouchPoint);
			yield return null;
			ReadyToListenning();
			animeManager.PlayLoop(CharaAnime.Crouch);
			RunAsyncAndBlockedResume(GramoPhoneIsPlaying(soundTime));
			yield return null;
			gramoPhone.StopGramoPhoneAnimation();
		}
		else
		{
			KeepGotoNoNormalize(listenPoint);
			yield return null;
			ReadyToListenning();
			float c_t = 0f;
			animeManager.PlayLoop(CharaAnime.Sing);
			RunAsyncAndBlockedResume(GramoPhoneIsPlaying(soundTime));
			yield return null;
			gramoPhone.StopGramoPhoneAnimation();
		}
		playing = false;
		GotoWalkLinerNoNormalize(entryPoint);
		yield return null;
	}

	private void ReadyToListenning()
	{
		gramoPhone.PlayBGM();
		gramoPhone.PlayGramoPhoneAnimation();
	}

	private IEnumerator GramoPhoneIsPlaying(float soundTime)
	{
		float t = 0f;
		SoundManager manager = EL_Singleton<SoundManager>.GetInstance();
		while (!RequestingAbort() && t < soundTime)
		{
			t += Time.deltaTime;
			yield return null;
		}
	}
}
