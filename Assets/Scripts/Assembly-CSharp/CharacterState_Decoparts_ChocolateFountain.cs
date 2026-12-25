using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_ChocolateFountain : CharacterState_DecopartsBase
{
	private ChocolateFountain ChocolateFountain;

	private ChocolateFountain.RoutineParam routineParam;

	public CharacterState_Decoparts_ChocolateFountain(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_ChocolateFountain)
	{
	}

	public override void OnFinished()
	{
		RestoreShadow();
		base.OnFinished();
		if (decoparts != null)
		{
			((ChocolateFountain)decoparts).Finish(routineParam.useFlag);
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
		routineParam = (ChocolateFountain.RoutineParam)param_;
		ChocolateFountain = decoparts.GetComponent<ChocolateFountain>();
		Vector3 fromPosition = routineParam.entryPoint;
		Vector3 toPosition = routineParam.actionPoint;
		Vector3 middlePosition = routineParam.middlePoint;
		KeepGotoNoNormalize(fromPosition);
		yield return null;
		playing = true;
		if (routineParam.actionType == ChocolateFountain.ActionType.SitAround)
		{
			KeepGotoNoNormalize(middlePosition);
			yield return null;
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | ((!(fromPosition.y < toPosition.y + 0.3f)) ? 2 : 0));
			character.Direction = sitDirection;
			animeManager.Play(CharaAnime.Sitdown2);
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
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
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
			yield break;
		}
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		HideShadow();
		Character.DIRECTION sitDirection2 = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | ((!(fromPosition.y < toPosition.y + 0.3f)) ? 2 : 0));
		character.Direction = sitDirection2;
		animeManager.Play(CharaAnime.Sitdown2);
		float t2 = 0f;
		float time2 = routineParam.actionTime;
		while (t2 < time2)
		{
			t2 += Time.deltaTime;
			SetPosition(Vector3.Lerp(middlePosition, toPosition, t2 / time2));
			yield return null;
		}
		SetPosition(toPosition);
		int count = 0;
		for (int limitCount = 10; count < limitCount; count++)
		{
			if (RequestingAbort())
			{
				break;
			}
			if (Random.value < 0.6f)
			{
				float nowTime = 0f;
				float endTime = 2.5f;
				animeManager.PlayLoop(CharaAnime.SitSide);
				while (nowTime < endTime)
				{
					nowTime += Time.deltaTime;
					yield return null;
				}
			}
			else
			{
				PlayAnimeAsync(CharaAnime.SitSide_ShakeHand);
				yield return null;
			}
		}
		SetLookDirection(fromPosition);
		animeManager.Play(CharaAnime.Situp2);
		t2 = 0f;
		time2 = routineParam.actionStartTiming;
		while (t2 < time2)
		{
			t2 += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, middlePosition, t2 / time2));
			yield return null;
		}
		SetPosition(middlePosition);
		RestoreShadow();
		playing = false;
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}

	private void InstantiateRippleBesideNyanko(GameObject rippleeffect, Vector3 nyankoPosition)
	{
		GameObject gameObject = Object.Instantiate(rippleeffect);
		GameObject gameObject2 = Object.Instantiate(rippleeffect);
		gameObject.SetParent(decoparts.transform);
		gameObject2.SetParent(decoparts.transform);
		gameObject.transform.position = nyankoPosition + new Vector3(-0.5f, 0f, 0f);
		gameObject2.transform.position = nyankoPosition + new Vector3(0.5f, 0f, 0f);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
	}
}
