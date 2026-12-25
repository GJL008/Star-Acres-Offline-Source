using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_Fountain2 : CharacterState_DecopartsBase
{
	private Fountain2.RoutineParam param;

	private Fountain2 fountain;

	public CharacterState_Decoparts_Fountain2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Fountain2)
	{
	}

	private Vector3 _TransformPoint(Vector3 p)
	{
		return fountain.TransformPoint(p);
	}

	public override void OnFinished()
	{
		if (fountain != null)
		{
			fountain.Finish(param);
		}
		base.OnFinished();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		fountain = (Fountain2)decoparts;
		param = (Fountain2.RoutineParam)param_;
		Fountain2.MovePoint[] movePoints = fountain.movePoints;
		Fountain2.MovePoint movePoint = movePoints[param.movePointIndex];
		CharacterAnimeManager.CALLBACK_INFO[] touchCallback = new CharacterAnimeManager.CALLBACK_INFO[1]
		{
			new CharacterAnimeManager.CALLBACK_INFO(0, () =>
			{
				if (fountain != null)
				{
					fountain.CreateTouchRipple(character);
				}
			})
		};
		CharacterAnimeManager.CALLBACK_INFO[] frolicCallback = new CharacterAnimeManager.CALLBACK_INFO[1]
		{
			new CharacterAnimeManager.CALLBACK_INFO(0, () =>
			{
				if (fountain != null)
				{
					fountain.CreateFrolicRipple(character);
				}
			})
		};
		while (true)
		{
			Vector3 p = _TransformPoint(movePoint.point);
			SetLookDirection(p);
			PlayJumpMotionAsync(p, 7.2f, 2f);
			yield return null;
			if (movePoint.exit)
			{
				break;
			}
			if (!RequestingAbort())
			{
				Fountain2.Action action = _GetRandomAction(movePoint);
				switch (action.type)
				{
				case Fountain2.ActionType.Sit:
					character.SetFront();
					character.SetLeftOrRight(GetPosition().x < fountain.transform.localPosition.x);
					PlayAnimeAndMoveAsync(CharaAnime.Sitdown, GetPosition() + action.vectorParam1, -1f);
					yield return null;
					WaitForSecond(Random.Range(action.floatParam1, action.floatParam2));
					yield return null;
					PlayAnimeAndMoveAsync(CharaAnime.Situp, GetPosition() - action.vectorParam1, -1f);
					yield return null;
					break;
				case Fountain2.ActionType.Glad:
				{
					Vector3 move = action.vectorParam1;
					if (GetPosition().x > fountain.transform.localPosition.x)
					{
						move.x = 0f - move.x;
					}
					GotoWalkLinerNoNormalize(GetPosition() + move);
					yield return null;
					int loop2 = Random.Range(5, 10);
					while (loop2 > 0 && !RequestingAbort())
					{
						PlayAnimeAsync(CharaAnime.Glad, frolicCallback);
						yield return null;
						loop2--;
					}
					break;
				}
				case Fountain2.ActionType.Touch:
				{
					int loop = Random.Range(2, 5);
					while (loop > 0 && !RequestingAbort())
					{
						SetLookDirection(fountain.GetCenter() + Vector3.up);
						for (int touches = Random.Range(1, 3); touches > 0; touches--)
						{
							PlayAnimeAsync(CharaAnime.Touch, touchCallback);
							yield return null;
						}
						WaitAsync(Random.Range(0.5f, 1f));
						yield return null;
						loop--;
					}
					break;
				}
				}
			}
			movePoint = _GetNextMovePointIndex(movePoint);
		}
		if (!RequestingAbort())
		{
			PlayAnimeAsync(CharaAnime.Glad, 3);
			yield return null;
		}
	}

	private Fountain2.Action _GetRandomAction(Fountain2.MovePoint movePoint)
	{
		Fountain2.ActionType actionType = Fountain2.ActionType.Touch;
		List<int> actionRatios = movePoint.actionRatios;
		int num = 0;
		foreach (int item in actionRatios)
		{
			num += item;
		}
		int num2 = Random.Range(0, num);
		for (int i = 0; i < fountain.actions.Length; i++)
		{
			int num3 = ((i < actionRatios.Count) ? actionRatios[i] : 0);
			if (num2 >= num3)
			{
				num2 -= num3;
				continue;
			}
			return fountain.actions[i];
		}
		return null;
	}

	private Fountain2.MovePoint _GetNextMovePointIndex(Fountain2.MovePoint movePoint)
	{
		int num = 0;
		foreach (int item in movePoint.moveRatio)
		{
			num += item;
		}
		int num2 = Random.Range(0, num);
		for (int i = 0; i < fountain.movePoints.Length; i++)
		{
			int num3 = ((i < movePoint.moveRatio.Count) ? movePoint.moveRatio[i] : 0);
			if (num2 >= num3)
			{
				num2 -= num3;
				continue;
			}
			return fountain.movePoints[i];
		}
		return null;
	}
}
