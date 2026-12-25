using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_SnowCastle2 : CharacterState_DecopartsBase
{
	private static readonly SnowCastle2.ActionType[] RandomActionTargets;

	private static readonly SnowCastle2.ActionType randomActionTargetMask;

	private SnowCastle2 castle;

	private SnowCastle2.RoutineParam routineParam;

	private List<int> routeHistory = new List<int>();

	private static int[] candidate;

	public CharacterState_Decoparts_SnowCastle2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SnowCastle2)
	{
	}

	static CharacterState_Decoparts_SnowCastle2()
	{
		RandomActionTargets = new SnowCastle2.ActionType[6]
		{
			SnowCastle2.ActionType.LookAround,
			SnowCastle2.ActionType.LookAt,
			SnowCastle2.ActionType.Wait,
			SnowCastle2.ActionType.Sleep,
			SnowCastle2.ActionType.Sit,
			SnowCastle2.ActionType.Pose
		};
		candidate = new int[32];
		SnowCastle2.ActionType actionType = (SnowCastle2.ActionType)0;
		SnowCastle2.ActionType[] randomActionTargets = RandomActionTargets;
		foreach (SnowCastle2.ActionType actionType2 in randomActionTargets)
		{
			actionType |= actionType2;
		}
		randomActionTargetMask = actionType;
	}

	public override void OnFinished()
	{
		if (castle != null)
		{
			castle.ResetUsingFlag();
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
		routineParam = (SnowCastle2.RoutineParam)param_;
		castle = (SnowCastle2)decoparts;
		castle.Assign();
		GotoWalkLiner(castle.TransformPoint(castle.relayPoint));
		yield return null;
		SnowCastle2.Route route = _GetRandomRoute(castle.relayRouteMask);
		while (true)
		{
			SnowCastle2.Action[] actions = route.actions;
			foreach (SnowCastle2.Action action in actions)
			{
				route.lastUseTime = GameController.GetNowTime();
				SnowCastle2.ActionType type = action.type;
				Vector3 p = _TransformPoint(action.point);
				if (action.randomPosition > 0f)
				{
					Vector3 d = Random.insideUnitCircle * action.randomPosition;
					d.z = d.y * 0.1f;
					p += d;
				}
				if ((type & SnowCastle2.ActionType.OpenDoor) != 0)
				{
					castle.OpenDoor();
				}
				if ((type & SnowCastle2.ActionType.Walk) != 0)
				{
					GotoWalkLinerNoNormalize(p);
					yield return null;
				}
				else if ((type & SnowCastle2.ActionType.Run) != 0)
				{
					GotoRunningLinerNoNormalize(p);
					yield return null;
				}
				else if ((type & SnowCastle2.ActionType.Jump) != 0)
				{
					SetLookDirection(p);
					PlayJumpMotionAsync(p);
					yield return null;
				}
				if ((type & SnowCastle2.ActionType.CloseDoor) != 0)
				{
					castle.CloseDoor();
				}
				if ((type & SnowCastle2.ActionType.Escape) != 0)
				{
					GotoRunningOrWalkNoNormalizeIfAbort(routineParam.entryPoint);
					yield return null;
					yield break;
				}
				if ((type & randomActionTargetMask) == 0 || RequestingAbort())
				{
					continue;
				}
				List<SnowCastle2.ActionType> randomActionList = new List<SnowCastle2.ActionType>();
				SnowCastle2.ActionType[] randomActionTargets = RandomActionTargets;
				foreach (SnowCastle2.ActionType tmp in randomActionTargets)
				{
					if ((type & tmp) != 0)
					{
						randomActionList.Add(tmp);
					}
				}
				float randomParam = Random.Range(action.paramFloat1, action.paramFloat2);
				switch (randomActionList[Random.Range(0, randomActionList.Count)])
				{
				case SnowCastle2.ActionType.LookAround:
					LookAround(randomParam, true, 1f);
					yield return null;
					break;
				case SnowCastle2.ActionType.LookAt:
					animeManager.PlayLoop(CharaAnime.Wait);
					SetLookDirection(_TransformPoint(action.paramPoint));
					WaitForSecondWithRequestingAbort(randomParam);
					yield return null;
					break;
				case SnowCastle2.ActionType.Wait:
					animeManager.PlayLoop(CharaAnime.Wait);
					WaitForSecondWithRequestingAbort(randomParam * 0.5f);
					yield return null;
					break;
				case SnowCastle2.ActionType.Sleep:
					PlayAnimeAsync(CharaAnime.SleepBegin);
					yield return null;
					PlaySleepingAnimeWithRequestingAbort(randomParam * 2f);
					yield return null;
					PlayAnimeAsync(CharaAnime.SleepEnd);
					yield return null;
					break;
				case SnowCastle2.ActionType.Sit:
					PlayAnimeAndWaitTime(CharaAnime.Sitdown2);
					yield return null;
					animeManager.PlayLoop(CharaAnime.Sit2);
					WaitForSecondWithRequestingAbort(randomParam);
					yield return null;
					PlayAnimeAndWaitTime(CharaAnime.Situp2);
					yield return null;
					break;
				case SnowCastle2.ActionType.Pose:
				{
					Vector3 basePosition = character.transform.localPosition;
					SetPosition(action.paramPoint + basePosition);
					PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
					yield return null;
					animeManager.PlayLoop(CharaAnime.SigPose);
					WaitForSecondWithRequestingAbort(randomParam);
					yield return null;
					PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
					yield return null;
					break;
				}
				}
				if (action.gimik != SnowCastle2.GimikType.None)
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

	private SnowCastle2.Route _GetRandomRoute(int mask)
	{
		int num = 0;
		SnowCastle2.Route[] routes = castle.routes;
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

	private void SetUsingRouteFlag(SnowCastle2.Route route, bool isUsing)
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
