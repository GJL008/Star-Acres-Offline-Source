using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_PondAndBridge : CharacterState_DecopartsBase
{
	private PondAndBridge PondAndBridge;

	private PondAndBridge.RoutineParam routineParam;

	public CharacterState_Decoparts_PondAndBridge(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_PondAndBridge)
	{
	}

	public override void OnFinished()
	{
		RestoreShadow();
		base.OnFinished();
		if (decoparts != null)
		{
			((PondAndBridge)decoparts).Finish(routineParam.useFlag);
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
		routineParam = (PondAndBridge.RoutineParam)param_;
		Vector3 fromPosition = routineParam.entryPoint;
		Vector3 middlePosition = routineParam.middlePoint;
		int index = routineParam.index;
		KeepGotoNoNormalize(fromPosition);
		yield return null;
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		playing = true;
		switch (routineParam.actionType)
		{
		case PondAndBridge.ActionType.SleepNearbyPond:
			RunAsyncAndBlockedResume(SleepNearByPond(routineParam, resumed));
			break;
		case PondAndBridge.ActionType.WalkThroughBridge:
			RunAsyncAndBlockedResume(WalkThroughBridge(routineParam, index, resumed));
			break;
		case PondAndBridge.ActionType.WatchFishes:
			RunAsyncAndBlockedResume(WatchFishes(routineParam, resumed));
			break;
		}
		yield return null;
		playing = false;
	}

	private IEnumerator SleepNearByPond(PondAndBridge.RoutineParam param, bool resumed)
	{
		PondAndBridge = decoparts.GetComponent<PondAndBridge>();
		KeepGotoNoNormalize(param.actionPoint);
		yield return null;
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sleeping);
		for (float t = 0f; t < Random.Range(param.minActionTime, param.maxActionTime); t += Time.deltaTime)
		{
			if (RequestingAbort())
			{
				break;
			}
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
		GotoWalkLinerNoNormalize(param.entryPoint);
		yield return null;
	}

	private IEnumerator WalkThroughBridge(PondAndBridge.RoutineParam param, int index, bool resumed)
	{
		PondAndBridge = decoparts.GetComponent<PondAndBridge>();
		KeepGotoNoNormalize(param.actionPoint);
		yield return null;
		Vector3[] myRoute;
		if (param.useFlag == 1 || param.useFlag == 2 || param.useFlag == 4 || param.useFlag == 512)
		{
			myRoute = PondAndBridge.m_BridgeRoute[0].getRoute();
			myRoute = PondAndBridge.AdjustPosArray(myRoute, index);
		}
		else
		{
			myRoute = PondAndBridge.m_BridgeRoute[1].getRoute();
		}
		for (int i = 0; i < myRoute.Length; i++)
		{
			if (RequestingAbort())
			{
				break;
			}
			GotoWalkLinerNoNormalize(TransformPoint(myRoute[i]));
			yield return null;
		}
	}

	private IEnumerator WatchFishes(PondAndBridge.RoutineParam param, bool resumed)
	{
		PondAndBridge = decoparts.GetComponent<PondAndBridge>();
		KeepGotoNoNormalize(param.actionPoint);
		yield return null;
		if (Random.Range(0, 100) < PondAndBridge.Prob_tumble)
		{
			animeManager.Play(CharaAnime.Tumble1);
			exSpriteAnimation anime = animeManager.exSpriteAnime;
			Vector3 offset = ((!PondAndBridge.IsTurned()) ? new Vector3(0.7f, -0.5f, 0f) : new Vector3(-0.7f, -0.5f, 0f));
			bool rippleAppear = false;
			for (float t = 0f; t < animeManager.GetAnimeLength(CharaAnime.Tumble1); t += Time.deltaTime)
			{
				if (RequestingAbort())
				{
					break;
				}
				if (!rippleAppear && anime.GetCurFrameIndex() == 1)
				{
					InstantiateRippleBesideNyanko(param.ripple, character.transform.position + offset);
					rippleAppear = true;
				}
				yield return null;
			}
			PlayAnimeAsync(CharaAnime.Tumble2);
			yield return null;
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Crouch);
		float time = 0f;
		while (!RequestingAbort() && time < Random.Range(param.minActionTime, param.maxActionTime))
		{
			yield return null;
		}
		GotoWalkLinerNoNormalize(param.entryPoint);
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
