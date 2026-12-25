using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FrogSlide : CharacterState_DecopartsBase
{
	private FrogSlide.RoutineParam routineParam;

	private FrogSlide slide;

	private FrogSlide.MoveType beforeMoveType;

	public bool exit;

	public bool goReversePath;

	public bool reverseSuccess;

	public CharacterState_Decoparts_FrogSlide(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FrogSlide)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		SetRotate(0f);
		if (decoparts != null)
		{
			((FrogSlide)decoparts).SetNotUsingIndex(routineParam.index);
			((FrogSlide)decoparts).Finish();
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			((FrogSlide)decoparts).TrySetSemaphore(false);
			((FrogSlide)decoparts).SetResetIsUsingIndex();
		}
		RestoreShadow();
		SetRotate(0f);
		animeManager.SetActiveShadow(true);
		return base.OnDecopartsMoving();
	}

	private IEnumerator _GoRoutes(FrogSlide.Route[] routes, bool reverse = false)
	{
		FrogSlide.MoveType slideConvertTo = FrogSlide.MoveType.Slide;
		switch (Random.Range(0, 6))
		{
		case 0:
		case 1:
		case 2:
			slideConvertTo = FrogSlide.MoveType.Slide;
			break;
		case 3:
		case 4:
			slideConvertTo = FrogSlide.MoveType.Tumble;
			break;
		case 5:
			slideConvertTo = FrogSlide.MoveType.Running;
			break;
		}
		foreach (FrogSlide.Route route in routes)
		{
			Vector3 fromPosition = GetPosition();
			Vector3 toPosition = route.p + slide.baseOffset * routineParam.index + slide.baseOffset2;
			float charaRotate = ((!decoparts.IsTurned()) ? route.charaRotate : (0f - route.charaRotate));
			float moveSpeed = character.WalkSpeed;
			CharaAnime animeType = CharaAnime.Walk;
			Character.DIRECTION beforeDirection = character.Direction;
			character.SetLeftOrRight((fromPosition.x > toPosition.x) ^ route.reverseLR);
			character.SetFrontOrBack(route.front);
			Character.DIRECTION currentDirection = character.Direction;
			FrogSlide.MoveType moveType = route.moveType;
			if (moveType == FrogSlide.MoveType.Slide)
			{
				moveType = slideConvertTo;
			}
			switch (moveType)
			{
			case FrogSlide.MoveType.Running:
				moveSpeed = character.RunningSpeed * route.runningSpeed;
				animeType = CharaAnime.Run;
				goto default;
			case FrogSlide.MoveType.Jump:
				PlayJumpMotionAsync(toPosition, slide.jumpSpeed);
				yield return null;
				break;
			case FrogSlide.MoveType.LawJump:
				PlayLawJumpMotionAsync(toPosition, 0f, slide.jumpSpeed);
				yield return null;
				break;
			case FrogSlide.MoveType.Tumble:
				if (beforeMoveType != FrogSlide.MoveType.Tumble)
				{
					Vector3 offset = ((!reverse) ? slide.RevisionTurn(slide.tumbleOffset) : Vector3.zero);
					PlayAnimeAndTransformAsync(CharaAnime.Tumble1, fromPosition + offset, charaRotate, slide.tumbleTime);
					yield return null;
					animeManager.SetFrame(CharaAnime.Tumble1, 2);
				}
				MoveRotateLinearAsync(toPosition, charaRotate, route.slideSpeed);
				yield return null;
				break;
			case FrogSlide.MoveType.Slide:
				if (beforeMoveType != FrogSlide.MoveType.Slide)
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
			case FrogSlide.MoveType.WaitMove:
				if (beforeMoveType == FrogSlide.MoveType.Slide || beforeMoveType == FrogSlide.MoveType.Tumble)
				{
					character.Direction = beforeDirection;
					switch (beforeMoveType)
					{
					case FrogSlide.MoveType.Slide:
						animeManager.SetFrame(CharaAnime.Situp, 1);
						yield return null;
						break;
					case FrogSlide.MoveType.Tumble:
						PlayAnimeAndTransformAsync(CharaAnime.Tumble2, GetPosition(), charaRotate, -1f);
						yield return null;
						break;
					}
					character.Direction = currentDirection;
					animeManager.SetActiveShadow(true);
				}
				PlayAnimeAndMoveAsync(CharaAnime.Wait, toPosition + slide.RevisionTurn(slide.sitdownOffset), ((Vector2)(toPosition - fromPosition)).magnitude / route.slideSpeed);
				yield return null;
				break;
			default:
				if (beforeMoveType == FrogSlide.MoveType.Slide || beforeMoveType == FrogSlide.MoveType.Tumble)
				{
					character.Direction = beforeDirection;
					switch (beforeMoveType)
					{
					case FrogSlide.MoveType.Slide:
						animeManager.SetFrame(CharaAnime.Situp, 1);
						yield return null;
						break;
					case FrogSlide.MoveType.Tumble:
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
		slide = (FrogSlide)decoparts;
		routineParam = (FrogSlide.RoutineParam)param_;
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
			FrogSlide.Route[] route = routineParam.slide;
			foreach (FrogSlide.Route[] key in param.Keys)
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
				FrogSlide.Route[][] reverseRoutes = new FrogSlide.Route[2][] { routineParam.reverse, routineParam.reverse2 };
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

	private void PlayLawJumpMotionAsync(Vector3 toPosition, float jumpHeight, float moveSpeed = 7.2f)
	{
		Vector3 position = GetPosition();
		Vector3 middlePosition = (position + toPosition) * 0.5f;
		middlePosition.y = Mathf.Max(position.y, toPosition.y) + jumpHeight;
		RunAsyncAndBlockedResume(_PlayJumpMotion(position, middlePosition, toPosition, moveSpeed));
	}

	private IEnumerator _PlayJumpMotion(Vector3 fromPosition, Vector3 middlePosition, Vector3 toPosition, float moveSpeed)
	{
		Bezier2 path = new Bezier2(fromPosition, middlePosition, toPosition);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Jump2);
		float time = path.GetLength() / moveSpeed;
		float invTime = 1f / time;
		float t = 0f;
		Transform shadowTransform = animeManager.shadow.transform;
		exSprite sprite = shadowTransform.GetComponent<exSprite>();
		bool shadowActived = shadowTransform.gameObject.activeSelf;
		bool beginShadowActived = shadowActived;
		Vector3 beginShadow = character.transform.position + CharacterStateBase.DEFAULT_SHADOW_LOCALPOSITION;
		Vector3 endShadow = beginShadow + toPosition - fromPosition;
		float r = 0.2f;
		while (t < time)
		{
			float a = Mathf.Clamp01(t * invTime);
			bool active = false;
			if (a < r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, 1f - a / r);
			}
			else if (a > 1f - r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, (a - 1f + r) / r);
			}
			else
			{
				active = false;
			}
			if (beginShadowActived && shadowActived != active)
			{
				shadowActived = active;
				shadowTransform.gameObject.SetActive(active);
			}
			shadowTransform.position = Vector3.Lerp(beginShadow, endShadow, a);
			SetPosition(path.GetPointAtTime(a));
			t += Time.deltaTime;
			yield return null;
		}
		sprite.color = new Color(1f, 1f, 1f, 1f);
		shadowTransform.localPosition = CharacterStateBase.DEFAULT_SHADOW_LOCALPOSITION;
		SetPosition(toPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}
}
