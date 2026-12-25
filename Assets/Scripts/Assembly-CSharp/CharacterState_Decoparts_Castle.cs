using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_Castle : CharacterState_DecopartsBase
{
	private static readonly Castle.ActionType[] RandomActionTargets;

	private static readonly Castle.ActionType randomActionTargetMask;

	private Castle castle;

	private Castle.RoutineParam routineParam;

	private int catIndex;

	private List<int> routeHistory = new List<int>();

	private static int[] candidate;

	public CharacterState_Decoparts_Castle(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Castle)
	{
	}

	static CharacterState_Decoparts_Castle()
	{
		RandomActionTargets = new Castle.ActionType[7]
		{
			Castle.ActionType.LookAround,
			Castle.ActionType.LookAt,
			Castle.ActionType.Wait,
			Castle.ActionType.Sleep,
			Castle.ActionType.Sit,
			Castle.ActionType.Pose,
			Castle.ActionType.Slide
		};
		candidate = new int[32];
		Castle.ActionType actionType = (Castle.ActionType)0;
		Castle.ActionType[] randomActionTargets = RandomActionTargets;
		foreach (Castle.ActionType actionType2 in randomActionTargets)
		{
			actionType |= actionType2;
		}
		randomActionTargetMask = actionType;
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		castle.SetResetIsUsingIndex();
		yield return null;
		SetPosition(CharacterStateBase.NormalizePosition(GetPosition()));
		if (playing)
		{
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
		}
		character.LastUseDecopartsTime = GameController.GetNowTime();
		QuitCurrentState();
		yield return null;
	}

	public override void OnFinished()
	{
		if (castle != null)
		{
			castle.ResetUsingFlag();
			castle.Release();
			castle.SetNotUsingIndex(catIndex);
		}
		base.OnFinished();
	}

	private Vector3 _TransformPoint(Vector3 p)
	{
		return castle.TransformPoint(p);
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (Castle.RoutineParam)param_;
		castle = (Castle)decoparts;
		castle.Assign();
		catIndex = routineParam.index;
		GotoWalkLinerNoNormalize(castle.TransformPoint(castle.relayPoint + castle.baseOffset * routineParam.index));
		yield return null;
		Castle.Route route = _GetRandomRoute(castle.relayRouteMask);
		while (true)
		{
			Castle.Action[] actions = route.actions;
			foreach (Castle.Action action in actions)
			{
				route.lastUseTime = GameController.GetNowTime();
				Castle.ActionType type = action.type;
				Vector3 p = _TransformPoint(action.point + castle.baseOffset * routineParam.index);
				if (action.randomPosition > 0f)
				{
					Vector3 d = Random.insideUnitCircle * action.randomPosition;
					d.z = d.y * 0.1f;
					p += d;
				}
				if ((type & Castle.ActionType.OpenDoor) != 0)
				{
					castle.OpenDoor();
				}
				if ((type & Castle.ActionType.Walk) != 0)
				{
					GotoWalkLinerNoNormalize(p);
					yield return null;
				}
				else if ((type & Castle.ActionType.Run) != 0)
				{
					GotoRunningLinerNoNormalize(p);
					yield return null;
				}
				else if ((type & Castle.ActionType.Jump) != 0)
				{
					SetLookDirection(p);
					PlayJumpMotionAsync(p);
					yield return null;
				}
				if ((type & Castle.ActionType.CloseDoor) != 0)
				{
					castle.CloseDoor();
				}
				if ((type & Castle.ActionType.Escape) != 0)
				{
					GotoRunningOrWalkNoNormalizeIfAbort(routineParam.entryPoint + castle.baseOffset * routineParam.index);
					yield return null;
					yield break;
				}
				if ((type & randomActionTargetMask) == 0 || RequestingAbort())
				{
					continue;
				}
				List<Castle.ActionType> randomActionList = new List<Castle.ActionType>();
				Castle.ActionType[] randomActionTargets = RandomActionTargets;
				foreach (Castle.ActionType tmp in randomActionTargets)
				{
					if ((type & tmp) != 0)
					{
						randomActionList.Add(tmp);
					}
				}
				float randomParam = Random.Range(action.paramFloat1, action.paramFloat2);
				switch (randomActionList[Random.Range(0, randomActionList.Count)])
				{
				case Castle.ActionType.LookAround:
					LookAround(randomParam, true, 1f);
					yield return null;
					break;
				case Castle.ActionType.LookAt:
					animeManager.PlayLoop(CharaAnime.Wait);
					SetLookDirection(_TransformPoint(action.paramPoint) + castle.baseOffset * routineParam.index);
					WaitForSecondWithRequestingAbort(randomParam);
					yield return null;
					break;
				case Castle.ActionType.Wait:
					animeManager.PlayLoop(CharaAnime.Wait);
					WaitForSecondWithRequestingAbort(randomParam * 0.5f);
					yield return null;
					break;
				case Castle.ActionType.Sleep:
					PlayAnimeAsync(CharaAnime.SleepBegin);
					yield return null;
					PlaySleepingAnimeWithRequestingAbort(randomParam * 2f);
					yield return null;
					PlayAnimeAsync(CharaAnime.SleepEnd);
					yield return null;
					break;
				case Castle.ActionType.Sit:
					PlayAnimeAndWaitTime(CharaAnime.Sitdown2);
					yield return null;
					animeManager.PlayLoop(CharaAnime.Sit2);
					WaitForSecondWithRequestingAbort(randomParam);
					yield return null;
					PlayAnimeAndWaitTime(CharaAnime.Situp2);
					yield return null;
					break;
				case Castle.ActionType.Pose:
				{
					Vector3 basePosition = character.transform.localPosition;
					SetPosition(action.paramPoint + basePosition + castle.baseOffset * routineParam.index);
					PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
					yield return null;
					animeManager.PlayLoop(CharaAnime.SigPose);
					WaitForSecondWithRequestingAbort(randomParam);
					yield return null;
					PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
					yield return null;
					break;
				}
				case Castle.ActionType.Slide:
				{
					Vector3 basePosition = character.transform.localPosition;
					Vector3 pos = _TransformPoint(action.point) + castle.baseOffset * routineParam.index;
					float charaRotate = ((!decoparts.IsTurned()) ? route.charaRotate : (0f - route.charaRotate));
					SetLookDirection(_TransformPoint(action.paramPoint) + castle.baseOffset * routineParam.index);
					animeManager.SetActiveShadow(false);
					PlayAnimeAndTransformAsync(CharaAnime.Sit, pos, charaRotate, 0.6f);
					yield return null;
					break;
				}
				}
				if (action.gimik != Castle.GimikType.None)
				{
					castle.PlayGimik(action.gimik);
					WaitAsync(0.3f);
					yield return null;
				}
			}
			int nextRoutes = route.nextRoutes;
			if ((RequestingAbort() || Random.Range(0, 100) < castle.exitParsent) && nextRoutes == 0)
			{
				break;
			}
			if (nextRoutes == 0)
			{
				nextRoutes = castle.relayRouteMask;
			}
			SetUsingRouteFlag(route, false);
			route = _GetRandomRoute(nextRoutes);
			SetUsingRouteFlag(route, true);
		}
		GotoRunningOrWalkNoNormalizeIfAbort(routineParam.entryPoint);
		yield return null;
		QuitCurrentState();
		yield return null;
	}

	private Castle.Route _GetRandomRoute(int mask)
	{
		int num = 0;
		Castle.Route[] routes = castle.routes;
		if (RequestingAbort())
		{
			int num2 = 0;
			int num3 = 0;
			int num4 = 1;
			while (num3 < routes.Length)
			{
				if ((num4 & mask) != 0 && routes[num3].returnRoute)
				{
					num2 |= num4;
				}
				num3++;
				num4 += num4;
			}
			num = _GetRandomRouteIndex(num2);
		}
		else
		{
			for (int i = 0; i < 3; i++)
			{
				int num5 = mask;
				foreach (int item in routeHistory)
				{
					num5 &= ~(1 << item);
				}
				num = _GetRandomRouteIndex(num5);
				if ((num == -1 || (num5 & (num5 - 1)) == 0 || GameController.GetDiffTime(routes[num].lastUseTime) >= 1) && num != -1)
				{
					break;
				}
			}
		}
		if (num == -1)
		{
			num = _GetRandomRouteIndex(mask);
		}
		Debug.Log("Index:" + num);
		if (!routes[num].disableHistory)
		{
			routeHistory.Add(num);
		}
		if (routeHistory.Count > 4)
		{
			routeHistory.RemoveAt(0);
		}
		return routes[num];
	}

	private void SetUsingRouteFlag(Castle.Route route, bool isUsing)
	{
		if (route.usableSingle)
		{
			route.isUsing = isUsing;
		}
		if (route.relationalRoute <= 0)
		{
			return;
		}
		int num = 0;
		int num2 = 1;
		while (num < castle.routes.Length)
		{
			if ((num2 & route.relationalRoute) != 0)
			{
				castle.routes[num].isUsing = isUsing;
			}
			num++;
			num2 += num2;
		}
	}

	private int _GetRandomRouteIndex(int mask)
	{
		if (mask == 0)
		{
			return -1;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 1;
		while (num2 < castle.routes.Length)
		{
			if ((num3 & mask) != 0 && (!castle.routes[num2].usableSingle || !castle.routes[num2].isUsing))
			{
				candidate[num++] = num2;
			}
			num2++;
			num3 += num3;
		}
		if (num == 0)
		{
			return -1;
		}
		return candidate[Random.Range(0, num)];
	}
}
