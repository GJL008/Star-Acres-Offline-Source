using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Balanco : CharacterState_DecopartsBase
{
	public enum Mode
	{
		Accelerate = 1,
		Decelerate = 2,
		Fly = 4
	}

	public enum FlyPhase
	{
		None = 0,
		Situp = 1,
		PreJump = 2,
		WaitPreJump = 3,
		Jump = 4,
		Jumping = 5,
		PostJump = 6,
		WaitPlayAnimeFinished = 7,
		Wait = 8
	}

	private Balanco.RoutineParam routineParam;

	private Transform shadowTransform;

	private Vector3 defaultShadowOffset;

	private Balanco balanco;

	private bool taped;

	public CharacterState_Decoparts_Balanco(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Flower)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		SetRotate(0f);
		if (decoparts != null)
		{
			((Balanco)decoparts).Finish();
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (balanco != null)
		{
			balanco.SetBoardAngle(0f);
			balanco.SetParam(0f, 0f);
		}
		SetRotate(0f);
		_RestoreShadowPosition();
		return base.OnDecopartsMoving();
	}

	private void _RestoreShadowPosition()
	{
		if (shadowTransform != null)
		{
			shadowTransform.localPosition = defaultShadowOffset;
			shadowTransform.gameObject.SetActive(true);
		}
	}

	private Vector3 _CalcLandingOffset(float flyLength)
	{
		return flyLength * balanco.RevisionTurn(new Vector3(-2f, -1f, -1f));
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		balanco = (Balanco)decoparts;
		routineParam = (Balanco.RoutineParam)param_;
		shadowTransform = character.transform.Find("Shadow");
		defaultShadowOffset = shadowTransform.localPosition;
		if (!balanco.IsStoped())
		{
			SetLookDirection(balanco.GetCenter());
			animeManager.PlayLoop(CharaAnime.Wait);
			bool finished = false;
			balanco.Deceleate(() =>
			{
				finished = true;
			});
			while (!finished)
			{
				yield return null;
			}
			GotoRunningLinerNoNormalize(routineParam.sitStartPoint);
			yield return null;
		}
		else
		{
			if (routineParam.threshouldActions.Count == 1)
			{
				KeepGotoNoNormalize(routineParam.threshouldActions[0].point);
				yield return null;
				PlayAnimeAsync(routineParam.threshouldActions[0].anime, 2);
				yield return null;
			}
			else if (routineParam.threshouldActions.Count > 1)
			{
				int animIndex = Random.Range(0, routineParam.threshouldActions.Count);
				KeepGotoNoNormalize(routineParam.threshouldActions[animIndex].point);
				yield return null;
				PlayAnimeAsync(routineParam.threshouldActions[animIndex].anime);
				yield return null;
			}
			KeepGotoNoNormalize(routineParam.sitStartPoint);
			yield return null;
		}
		Vector3 sitPosition = balanco.SetBoardAngle(0f).offset;
		playing = true;
		SetLookDirection(routineParam.entryPoint);
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown, sitPosition, routineParam.sitTime);
		yield return null;
		float angle = -0.001f;
		float maxAngularSpeed = balanco.maxAngularSpeed * Random.Range(1f, 1.15f);
		float angularSpeed = balanco.startAngularSpeed * Random.Range(0.8f, 1.5f);
		float angularForce = balanco.angularForce * Random.Range(1f, 1.1f);
		float acceleForceMultipier = balanco.acceleForceMultipier * Random.Range(1f, 1.2f);
		float deceleForceMultipier = balanco.deceleForceMultipier;
		float exitAngle = balanco.exitAngular;
		float exitAngularSpeed = balanco.exitAngularSpeed;
		float flyLimitAngularSpeed = balanco.flyLimitAngularSpeed;
		float flyKickAngle = balanco.flyKickAngle;
		Mode mode = Mode.Accelerate;
		mode = Mode.Accelerate;
		float swingTime = Random.Range(balanco.minSwingTime, balanco.maxSwingTime);
		bool angry = false;
		FlyPhase flyPhase = FlyPhase.None;
		FlyPhase nextFlyPhase = FlyPhase.None;
		float flyAnimeTime = 0f;
		float flyAnimeTimeCount = 0f;
		float flyCharaRotate = 0f;
		Bezier2 flyPath = null;
		Vector3 beginShadowPosition = Vector3.zero;
		Vector3 endShadowPosition = Vector3.zero;
		int partiion = 8;
		float timeScale = balanco.timeScale / (float)partiion;
		bool fly = (float)Random.Range(0, 100) < balanco.flyPersent;
		float flyLength = 0f;
		if (fly)
		{
			swingTime *= 0.5f;
		}
		while (true)
		{
			float dt = Time.deltaTime;
			float realDt = dt;
			dt *= timeScale;
			swingTime -= realDt;
			if (mode == Mode.Accelerate)
			{
				if ((!fly && swingTime < 0f) || swingTime < -10f || RequestingAbort())
				{
					mode = Mode.Decelerate;
					if (RequestingAbort())
					{
						angry = true;
					}
				}
				else if (fly && swingTime < 0f && angularSpeed < flyLimitAngularSpeed && flyKickAngle < angle)
				{
					fly = false;
					Vector3 center = balanco.GetCenter();
					for (int tryCount = 0; tryCount < 3; tryCount++)
					{
						float length = Random.Range(balanco.minFlyLength, balanco.maxFlyLength);
						Vector3 p = center + _CalcLandingOffset(length);
						if (CharacterStateBase.IsMovable(p))
						{
							mode |= Mode.Fly;
							flyLength = length;
						}
					}
				}
			}
			if (mode == Mode.Decelerate && Mathf.Abs(angle) < exitAngle && Mathf.Abs(angularSpeed) < exitAngularSpeed)
			{
				_SetAngle(0f);
				yield return new WaitForSeconds(0.5f);
				break;
			}
			if ((mode & Mode.Fly) != 0)
			{
				if (flyPhase == FlyPhase.Situp || flyPhase == FlyPhase.PostJump)
				{
					flyAnimeTimeCount += realDt;
					if (flyAnimeTimeCount >= flyAnimeTime)
					{
						flyPhase = nextFlyPhase;
					}
				}
				switch (flyPhase)
				{
				case FlyPhase.None:
					nextFlyPhase = FlyPhase.PreJump;
					flyPhase = FlyPhase.Situp;
					flyAnimeTimeCount = 0f;
					flyAnimeTime = animeManager.GetAnimeLength(CharaAnime.Situp);
					animeManager.Play(CharaAnime.Situp);
					break;
				case FlyPhase.PreJump:
					flyPhase = FlyPhase.WaitPreJump;
					animeManager.Play(CharaAnime.Jump1, () =>
					{
						flyPhase = FlyPhase.Jump;
					});
					if (routineParam.isFunassyi)
					{
						balanco.PlayActionSE();
					}
					break;
				case FlyPhase.Jump:
				{
					mode |= Mode.Decelerate;
					angularSpeed += balanco.jumpDecelerate;
					flyPhase = FlyPhase.Jumping;
					if (routineParam.isFunassyi)
					{
						animeManager.Play(CharaAnime.FunassyiJumpNyankoSequence);
					}
					else
					{
						animeManager.Play(CharaAnime.Jump2);
					}
					Vector3 begin = GetPosition();
					Vector3 end = _CalcLandingOffset(flyLength) + balanco.GetCenter();
					Vector3 middle = (begin + end) * 0.5f + new Vector3(0f, 1f, 0f) * flyLength * balanco.jumpHeightCoeff;
					flyPath = new Bezier2(begin, middle, end);
					flyAnimeTimeCount = 0f;
					flyAnimeTime = flyPath.GetLength() / balanco.flySpeed;
					beginShadowPosition = begin;
					endShadowPosition = end;
					break;
				}
				}
			}
			bool playVoice = false;
			for (int i = 0; i < partiion; i++)
			{
				angle += angularSpeed * dt;
				float s = ((!(angle > 0f)) ? angularForce : (0f - angularForce));
				if ((mode & Mode.Accelerate) != 0 && angularSpeed * s > 0f)
				{
					if (taped)
					{
						playVoice = true;
						s *= acceleForceMultipier * balanco.tapCoeff;
					}
					else
					{
						s *= acceleForceMultipier;
					}
				}
				else if ((mode & Mode.Decelerate) != 0 && angularSpeed * s < 0f)
				{
					s *= deceleForceMultipier;
				}
				angularSpeed += s * dt;
				angularSpeed = Mathf.Clamp(angularSpeed, 0f - maxAngularSpeed, maxAngularSpeed);
			}
			taped = false;
			if (playVoice)
			{
				animeManager.PlayGladSE();
			}
			if ((mode & Mode.Fly) == 0)
			{
				_SetAngle(angle);
			}
			else
			{
				switch (flyPhase)
				{
				case FlyPhase.Situp:
					break;
				case FlyPhase.WaitPreJump:
					goto IL_0c74;
				case FlyPhase.Jumping:
					goto IL_0ce7;
				default:
					goto IL_0e67;
				}
				BalancoView.CharaPosition charaPosition = balanco.SetBoardAngle(angle);
				SetPosition(charaPosition.offset + Vector3.Lerp(Vector3.zero, balanco.GetSitupOffset(), flyAnimeTimeCount / flyAnimeTime));
				SetRotate(charaPosition.angle);
			}
			goto IL_0e7d;
			IL_0e7d:
			yield return null;
			continue;
			IL_0c74:
			BalancoView.CharaPosition charaPosition2 = balanco.SetBoardAngle(angle);
			SetPosition(charaPosition2.offset + balanco.GetSitupOffset());
			SetRotate(charaPosition2.angle);
			flyCharaRotate = charaPosition2.angle;
			goto IL_0e7d;
			IL_0ce7:
			if (flyCharaRotate != 0f)
			{
				float revision = balanco.flyCharaRotateReivion * realDt;
				flyCharaRotate = ((!(flyCharaRotate > 0f)) ? Mathf.Min(flyCharaRotate + revision, 0f) : Mathf.Max(flyCharaRotate - revision, 0f));
				SetRotate(flyCharaRotate);
			}
			flyAnimeTimeCount += realDt;
			float a = Mathf.Clamp01(flyAnimeTimeCount / flyAnimeTime);
			SetPosition(flyPath.GetPointAtTime(a));
			balanco.SetBoardAngle(angle);
			shadowTransform.localPosition = Vector3.Lerp(beginShadowPosition, endShadowPosition, a) - GetPosition();
			if (a >= 1f)
			{
				flyPhase = FlyPhase.PostJump;
				SetRotate(0f);
				balanco.Deceleate();
				balanco.SetParam(angle, angularSpeed);
				break;
			}
			goto IL_0e7d;
			IL_0e67:
			_SetAngle(angle);
			goto IL_0e7d;
		}
		playing = false;
		_RestoreShadowPosition();
		if (flyPhase != FlyPhase.PostJump)
		{
			PlayAnimeAndMoveAsync(CharaAnime.Situp, routineParam.sitStartPoint, routineParam.sitTime);
			yield return null;
			if (angry)
			{
				if (Random.Range(0, 100) < 80)
				{
					PlayAngryOrHeartBrokenAnimeAsync();
					yield return null;
				}
			}
			else
			{
				PlayAnimeAsync(CharaAnime.Glad, 3);
				yield return null;
			}
			if (!RequestingAbort())
			{
				GotoWalkLinerNoNormalize(routineParam.entryPoint);
			}
			else
			{
				GotoRunningLinerNoNormalize(routineParam.entryPoint);
			}
			yield return null;
		}
		else
		{
			PlayAnimeAsync(CharaAnime.Jump3);
			yield return null;
			if (Random.Range(0, 100) < 70)
			{
				PlayAnimeAsync(CharaAnime.Glad, 3);
			}
			else
			{
				PlayAnimeAsync(CharaAnime.FarmCare);
			}
			yield return null;
			if (!RequestingAbort())
			{
				character.ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(objManager));
				yield return null;
			}
		}
	}

	private void _SetAngle(float angle)
	{
		BalancoView.CharaPosition charaPosition = balanco.SetBoardAngle(angle);
		SetPosition(charaPosition.offset);
		SetRotate(charaPosition.angle);
	}

	protected override void TapReaction()
	{
		if (playing)
		{
			taped = true;
		}
	}
}
