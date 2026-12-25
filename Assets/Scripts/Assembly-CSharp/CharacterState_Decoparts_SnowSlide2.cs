using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SnowSlide2 : CharacterState_DecopartsBase
{
	private SnowSlide2.RoutineParam routineParam;

	private SnowSlide2 slide;

	private SnowSlide2.MoveType beforeMoveType;

	public bool exit;

	public bool goReversePath;

	public bool reverseSuccess;

	public CharacterState_Decoparts_SnowSlide2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SnowSlide2)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		SetRotate(0f);
		if (decoparts != null)
		{
			((SnowSlide2)decoparts).Finish();
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			((SnowSlide2)decoparts).TrySetSemaphore(false);
		}
		RestoreShadow();
		SetRotate(0f);
		animeManager.SetActiveShadow(true);
		return base.OnDecopartsMoving();
	}

	private IEnumerator _GoRoutes(SnowSlide2.Route[] routes, bool reverse = false)
	{
		SnowSlide2.MoveType slideConvertTo = SnowSlide2.MoveType.Slide;
		switch (Random.Range(0, 6))
		{
		case 0:
		case 1:
		case 2:
			slideConvertTo = SnowSlide2.MoveType.Slide;
			break;
		case 3:
		case 4:
			slideConvertTo = SnowSlide2.MoveType.Tumble;
			break;
		case 5:
			slideConvertTo = SnowSlide2.MoveType.Running;
			break;
		}
		foreach (SnowSlide2.Route route in routes)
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
			SnowSlide2.MoveType moveType = route.moveType;
			if (moveType == SnowSlide2.MoveType.Slide)
			{
				moveType = slideConvertTo;
			}
			switch (moveType)
			{
			case SnowSlide2.MoveType.Running:
				moveSpeed = character.RunningSpeed * route.runningSpeed;
				animeType = CharaAnime.Run;
				goto default;
			case SnowSlide2.MoveType.Jump:
				PlayJumpMotionAsync(toPosition, slide.jumpSpeed);
				yield return null;
				break;
			case SnowSlide2.MoveType.Tumble:
				if (beforeMoveType != SnowSlide2.MoveType.Tumble)
				{
					Vector3 offset = ((!reverse) ? slide.RevisionTurn(slide.tumbleOffset) : Vector3.zero);
					PlayAnimeAndTransformAsync(CharaAnime.Tumble1, fromPosition + offset, charaRotate, slide.tumbleTime);
					yield return null;
					animeManager.SetFrame(CharaAnime.Tumble1, 2);
				}
				MoveRotateLinearAsync(toPosition, charaRotate, route.slideSpeed);
				yield return null;
				break;
			case SnowSlide2.MoveType.Slide:
				if (beforeMoveType != SnowSlide2.MoveType.Slide)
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
				if (beforeMoveType == SnowSlide2.MoveType.Slide || beforeMoveType == SnowSlide2.MoveType.Tumble)
				{
					character.Direction = beforeDirection;
					switch (beforeMoveType)
					{
					case SnowSlide2.MoveType.Slide:
						animeManager.SetFrame(CharaAnime.Situp, 1);
						yield return null;
						break;
					case SnowSlide2.MoveType.Tumble:
						PlayAnimeAndTransformAsync(CharaAnime.Tumble2, GetPosition(), charaRotate, -1f);
						yield return null;
						break;
					}
					character.Direction = currentDirection;
					animeManager.SetActiveShadow(true);
				}
				PlayAnimeAndTransformAsync(animeType, toPosition, charaRotate, ((Vector2)(toPosition - fromPosition)).magnitude / moveSpeed);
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
		slide = (SnowSlide2)decoparts;
		routineParam = (SnowSlide2.RoutineParam)param_;
		RunAsyncAndBlockedResume(_GoRoutes(routineParam.routes));
		yield return null;
		while (true)
		{
			animeManager.PlayLoop(CharaAnime.Wait);
			while (!slide.TrySetSemaphore())
			{
				yield return null;
			}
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
			SnowSlide2.Route[] route = routineParam.slide;
			foreach (SnowSlide2.Route[] key in param.Keys)
			{
				if (lotValue < baseValue + (float)param[key])
				{
					route = key;
					break;
				}
				baseValue += (float)param[key];
			}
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
				SnowSlide2.Route[][] reverseRoutes = new SnowSlide2.Route[2][] { routineParam.reverse, routineParam.reverse2 };
				RunAsyncAndBlockedResume(_GoRoutes(reverseRoutes[Random.Range(0, reverseRoutes.Length)], true));
				yield return null;
				if (reverseSuccess)
				{
					reverseSuccess = false;
					character.Direction = directionOnTop;
					PlayAnimeAsync(CharaAnime.FarmCare);
					yield return null;
					slide.TrySetSemaphore(false);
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
		bool flag = slide.TrySetSemaphore(false);
		yield return null;
	}
}
