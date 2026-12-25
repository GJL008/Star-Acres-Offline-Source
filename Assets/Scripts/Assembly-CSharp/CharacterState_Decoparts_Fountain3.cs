using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Fountain3 : CharacterState_DecopartsBase
{
	private Fountain3 Fountain3;

	private Fountain3.RoutineParam routineParam;

	public CharacterState_Decoparts_Fountain3(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Fountain3)
	{
	}

	public override void OnFinished()
	{
		RestoreShadow();
		base.OnFinished();
		if (decoparts != null)
		{
			((Fountain3)decoparts).Finish(routineParam.useFlag);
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
		routineParam = (Fountain3.RoutineParam)param_;
		Fountain3 = decoparts.GetComponent<Fountain3>();
		Vector3 fromPosition = routineParam.entryPoint;
		Vector3 toPosition = routineParam.actionPoint;
		Vector3 middlePosition = routineParam.middlePoint;
		KeepGotoNoNormalize(fromPosition);
		yield return null;
		playing = true;
		if (routineParam.actionType == Fountain3.ActionType.SitAround)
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
		SetLookDirection(toPosition);
		PlayJumpMotionAsync(toPosition);
		yield return null;
		if (routineParam.ripple != null)
		{
			InstantiateRippleBesideNyanko(routineParam.ripple, character.transform.position);
		}
		int MaxJumpCount = 3;
		for (int count = 0; count < MaxJumpCount; count++)
		{
			animeManager.Play(CharaAnime.GladMute);
			exSpriteAnimation anime = animeManager.exSpriteAnime;
			while (animeManager.IsPlaying())
			{
				if (anime.GetCurFrameIndex() == 6 && routineParam.ripple != null)
				{
					InstantiateRippleBesideNyanko(routineParam.ripple, character.transform.position);
				}
				yield return null;
			}
			yield return null;
		}
		SetLookDirection(fromPosition);
		PlayJumpMotionAsync(fromPosition);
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
