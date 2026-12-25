using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_HalloweenCastle : CharacterState_DecopartsBase
{
	private static readonly HalloweenCastle.ActionType[] RandomActionTargets;

	private static readonly HalloweenCastle.ActionType randomActionTargetMask;

	private HalloweenCastle castle;

	private HalloweenCastle.RoutineParam routineParam;

	private List<int> routeHistory = new List<int>();

	private static int[] candidate;

	public CharacterState_Decoparts_HalloweenCastle(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_HalloweenCastle)
	{
	}

	static CharacterState_Decoparts_HalloweenCastle()
	{
		RandomActionTargets = new HalloweenCastle.ActionType[4]
		{
			HalloweenCastle.ActionType.LookAround,
			HalloweenCastle.ActionType.LookAt,
			HalloweenCastle.ActionType.Wait,
			HalloweenCastle.ActionType.Sleep
		};
		candidate = new int[32];
		HalloweenCastle.ActionType actionType = (HalloweenCastle.ActionType)0;
		HalloweenCastle.ActionType[] randomActionTargets = RandomActionTargets;
		foreach (HalloweenCastle.ActionType actionType2 in randomActionTargets)
		{
			actionType |= actionType2;
		}
		randomActionTargetMask = actionType;
	}

	public override void OnFinished()
	{
		if (castle != null)
		{
			castle.Release();
		}
		base.OnFinished();
	}

	private Vector3 _TransformPoint(Vector3 p)
	{
		return castle.TransformPoint(p);
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (HalloweenCastle.RoutineParam)param_;
		castle = (HalloweenCastle)decoparts;
		castle.Assign();
		GotoWalkLiner(castle.TransformPoint(castle.relayPoint));
		yield return null;
		HalloweenCastle.Route route = _GetRandomRoute(castle.relayRouteMask);
		while (true)
		{
			HalloweenCastle.Action[] actions = route.actions;
			foreach (HalloweenCastle.Action action in actions)
			{
				route.lastUseTime = GameController.GetNowTime();
				HalloweenCastle.ActionType type = action.type;
				Vector3 p = _TransformPoint(action.point);
				if (action.randomPosition > 0f)
				{
					Vector3 d = Random.insideUnitCircle * action.randomPosition;
					d.z = d.y * 0.1f;
					p += d;
				}
				if ((type & HalloweenCastle.ActionType.OpenDoor) != 0)
				{
					castle.OpenDoor();
				}
				if ((type & HalloweenCastle.ActionType.Walk) != 0)
				{
					GotoWalkLinerNoNormalize(p);
					yield return null;
				}
				else if ((type & HalloweenCastle.ActionType.Run) != 0)
				{
					GotoRunningLinerNoNormalize(p);
					yield return null;
				}
				else if ((type & HalloweenCastle.ActionType.Jump) != 0)
				{
					SetLookDirection(p);
					PlayJumpMotionAsync(p);
					yield return null;
				}
				if ((type & HalloweenCastle.ActionType.CloseDoor) != 0)
				{
					castle.CloseDoor();
				}
				if ((type & HalloweenCastle.ActionType.Escape) != 0)
				{
					BackToHomeOrEscape(_TransformPoint(action.paramPoint), 2);
					yield return null;
					yield break;
				}
				if ((type & randomActionTargetMask) == 0 || RequestingAbort())
				{
					continue;
				}
				List<HalloweenCastle.ActionType> randomActionList = new List<HalloweenCastle.ActionType>();
				HalloweenCastle.ActionType[] randomActionTargets = RandomActionTargets;
				foreach (HalloweenCastle.ActionType tmp in randomActionTargets)
				{
					if ((type & tmp) != 0)
					{
						randomActionList.Add(tmp);
					}
				}
				float randomParam = Random.Range(action.paramFloat1, action.paramFloat2);
				switch (randomActionList[Random.Range(0, randomActionList.Count)])
				{
				case HalloweenCastle.ActionType.LookAround:
					LookAround(randomParam, true, 1f);
					yield return null;
					break;
				case HalloweenCastle.ActionType.LookAt:
					animeManager.PlayLoop(CharaAnime.Wait);
					SetLookDirection(_TransformPoint(action.paramPoint));
					WaitForSecondWithRequestingAbort(randomParam);
					yield return null;
					break;
				case HalloweenCastle.ActionType.Wait:
					animeManager.PlayLoop(CharaAnime.Wait);
					WaitForSecondWithRequestingAbort(randomParam * 0.5f);
					yield return null;
					break;
				case HalloweenCastle.ActionType.Sleep:
					PlayAnimeAsync(CharaAnime.SleepBegin);
					yield return null;
					PlaySleepingAnimeWithRequestingAbort(randomParam * 2f);
					yield return null;
					PlayAnimeAsync(CharaAnime.SleepEnd);
					yield return null;
					break;
				}
				if (action.gimik != HalloweenCastle.GimikType.None)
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
			route = _GetRandomRoute(nextRoutes);
		}
		GotoRunningOrWalkNoNormalizeIfAbort(routineParam.entryPoint);
		yield return null;
		QuitCurrentState();
		yield return null;
	}

	private HalloweenCastle.Route _GetRandomRoute(int mask)
	{
		int num = 0;
		HalloweenCastle.Route[] routes = castle.routes;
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
			if ((num3 & mask) != 0)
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
