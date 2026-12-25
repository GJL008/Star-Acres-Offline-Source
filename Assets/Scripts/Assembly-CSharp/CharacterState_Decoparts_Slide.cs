using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Slide : CharacterState_DecopartsBase
{
	private Slide.RoutineParam routineParam;

	private Slide slide;

	private Slide.MoveType beforeMoveType;

	public bool exit;

	public bool goReversePath;

	public bool reverseSuccess;

	public CharacterState_Decoparts_Slide(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Slide)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		SetRotate(0f);
		if (decoparts != null)
		{
			((Slide)decoparts).Finish(routineParam);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		SetRotate(0f);
		animeManager.SetActiveShadow(true);
		return base.OnDecopartsMoving();
	}

	private IEnumerator _GoRoutes(Slide.Route[] routes, bool reverse = false)
	{
		Slide.MoveType slideConvertTo = Slide.MoveType.Slide;
		switch (Random.Range(0, 6))
		{
		case 0:
		case 1:
		case 2:
			slideConvertTo = Slide.MoveType.Slide;
			break;
		case 3:
		case 4:
			slideConvertTo = Slide.MoveType.Tumble;
			break;
		case 5:
			slideConvertTo = Slide.MoveType.Running;
			break;
		}
		foreach (Slide.Route route in routes)
		{
			Vector3 fromPosition = GetPosition();
			Vector3 toPosition = route.p + slide.baseOffset * routineParam.index;
			float charaRotate = ((!decoparts.IsTurned()) ? route.charaRotate : (0f - route.charaRotate));
			float moveSpeed = character.WalkSpeed;
			CharaAnime animeType = CharaAnime.Walk;
			Character.DIRECTION beforeDirection = character.Direction;
			character.SetLeftOrRight((fromPosition.x > toPosition.x) ^ route.reverseLR);
			character.SetFrontOrBack(route.front);
			Character.DIRECTION currentDirection = character.Direction;
			Slide.MoveType moveType = route.moveType;
			if (moveType == Slide.MoveType.Slide)
			{
				moveType = slideConvertTo;
			}
			switch (moveType)
			{
			case Slide.MoveType.Running:
				moveSpeed = character.RunningSpeed * route.runningSpeed;
				animeType = CharaAnime.Run;
				goto default;
			case Slide.MoveType.Jump:
				PlayJumpMotionAsync(toPosition, slide.jumpSpeed);
				yield return null;
				break;
			case Slide.MoveType.Tumble:
				if (beforeMoveType != Slide.MoveType.Tumble)
				{
					Vector3 offset = ((!reverse) ? slide.RevisionTurn(slide.tumbleOffset) : Vector3.zero);
					PlayAnimeAndTransformAsync(CharaAnime.Tumble1, fromPosition + offset, charaRotate, slide.tumbleTime);
					yield return null;
					animeManager.SetFrame(CharaAnime.Tumble1, 2);
				}
				MoveRotateLinearAsync(toPosition, charaRotate, route.slideSpeed);
				yield return null;
				break;
			case Slide.MoveType.Slide:
				if (beforeMoveType != Slide.MoveType.Slide)
				{
					character.Direction = beforeDirection;
					animeManager.SetActiveShadow(false);
					PlayAnimeAndTransformAsync(CharaAnime.Sitdown, fromPosition + slide.RevisionTurn(slide.sitdownOffset), charaRotate, slide.sitdownTime);
					yield return null;
					character.Direction = currentDirection;
				}
				PlayAnimeAndTransformAsync(CharaAnime.Sit, toPosition + slide.RevisionTurn(slide.sitdownOffset), charaRotate, ((Vector2)(toPosition - fromPosition)).magnitude / route.slideSpeed);
				yield return null;
				break;
			default:
				if (beforeMoveType == Slide.MoveType.Slide || beforeMoveType == Slide.MoveType.Tumble)
				{
					character.Direction = beforeDirection;
					switch (beforeMoveType)
					{
					case Slide.MoveType.Slide:
						animeManager.SetFrame(CharaAnime.Situp, 1);
						yield return null;
						break;
					case Slide.MoveType.Tumble:
						PlayAnimeAndTransformAsync(CharaAnime.Tumble2, GetPosition(), charaRotate, -1f);
						yield return null;
						break;
					}
					character.Direction = currentDirection;
					animeManager.SetActiveShadow(true);
				}
				if (animeType == CharaAnime.Run)
				{
					PlayLoopAnimeAndTransformAsync(animeType, toPosition, charaRotate, ((Vector2)(toPosition - fromPosition)).magnitude / moveSpeed);
				}
				else
				{
					PlayAnimeAndTransformAsync(animeType, toPosition, charaRotate, ((Vector2)(toPosition - fromPosition)).magnitude / moveSpeed);
				}
				yield return null;
				break;
			}
			if (route.reversePoint && (float)Random.Range(0, 100) < slide.reverseParsent)
			{
				goReversePath = true;
				yield break;
			}
			if (route.end && (float)Random.Range(0, 100) < slide.endParsent)
			{
				exit = true;
				break;
			}
			beforeMoveType = moveType;
			reverseSuccess = route.reverseSuccess;
		}
		animeManager.SetActiveShadow(true);
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		slide = (Slide)decoparts;
		routineParam = (Slide.RoutineParam)param_;
		RunAsyncAndBlockedResume(_GoRoutes(routineParam.routes));
		yield return null;
		while (true)
		{
			animeManager.PlayLoop(CharaAnime.Wait);
			WaitForSecond(slide.waitTimeOnTop);
			yield return null;
			Hashtable param = new Hashtable
			{
				{ routineParam.jumpPath1, slide.jumpPath1Parsent },
				{ routineParam.jumpPath2, slide.jumpPath2Parsent },
				{ routineParam.slide, slide.slideParsent }
			};
			float allPercentage = 0f;
			foreach (float value in param.Values)
			{
				allPercentage += value;
			}
			float lotValue = Random.Range(0f, allPercentage);
			float baseValue = 0f;
			Slide.Route[] route = routineParam.slide;
			foreach (Slide.Route[] key in param.Keys)
			{
				if (lotValue < baseValue + (float)param[key])
				{
					route = key;
					break;
				}
				baseValue += (float)param[key];
			}
			slide.PlayRandomSE();
			RunAsyncAndBlockedResume(_GoRoutes(route));
			Character.DIRECTION directionOnTop = character.Direction;
			yield return null;
			if (RequestingAbort())
			{
				break;
			}
			if (goReversePath)
			{
				goReversePath = false;
				Slide.Route[][] reverseRoutes = new Slide.Route[2][] { routineParam.reverse, routineParam.reverse2 };
				RunAsyncAndBlockedResume(_GoRoutes(reverseRoutes[Random.Range(0, reverseRoutes.Length)], true));
				yield return null;
				if (reverseSuccess)
				{
					reverseSuccess = false;
					character.Direction = directionOnTop;
					PlayAnimeAsync(CharaAnime.FarmCare);
					yield return null;
					continue;
				}
			}
			if (!exit)
			{
				character.ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(objManager));
				yield return null;
				Exit();
				yield return null;
			}
			switch (Random.Range(0, 2))
			{
			case 0:
				PlayAnimeAsync(CharaAnime.Glad, 3);
				yield return null;
				break;
			case 1:
				PlayAnimeAsync(CharaAnime.FarmCare);
				yield return null;
				break;
			}
			break;
		}
	}
}
