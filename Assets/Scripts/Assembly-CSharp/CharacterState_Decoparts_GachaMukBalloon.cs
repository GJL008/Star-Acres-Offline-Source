using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_GachaMukBalloon : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private GachaMukBalloon bal;

	private GachaMukBalloon.RoutineParam param;

	public CharacterState_Decoparts_GachaMukBalloon(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_GachaMukBalloon)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (bal != null)
		{
			bal.ShowBalloon(param, false);
			bal.Release(this, param);
			bal.Finish(param);
		}
	}

	private CharacterState_Decoparts_GachaMukBalloon _GetPartner()
	{
		return bal.GetPartner(param);
	}

	private IEnumerator _Wait()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		float actionTimer = 0f;
		float limit = bal.maxWaitTime;
		while (_GetPartner() == null && !RequestingAbort() && limit > 0f)
		{
			float dt = Time.deltaTime;
			actionTimer -= dt;
			limit -= dt;
			if (actionTimer < 0f)
			{
				if (decoparts.GetGotoDecopartsChara() == 0)
				{
					CatController.GotoFreeCatToDecoparts(objManager, false, 1);
				}
				else
				{
					limit += actionTimer * 0.5f;
				}
				if (actionTimer < 0f)
				{
					if (decoparts.GetGotoDecopartsChara() == 0)
					{
						CatController.GotoFreeCatToDecoparts(objManager, false, 1);
					}
					else
					{
						limit += actionTimer * 0.5f;
					}
					Character.DIRECTION beforeDirection = character.Direction;
					character.SetLeftOrRight(Random.Range(0, 2) == 0);
					character.SetFrontOrBack(Random.Range(0, 2) == 0);
					actionTimer = bal.waitActionInterval;
					if (character.Direction != beforeDirection)
					{
						animeManager.UpdateImage();
					}
				}
			}
			yield return null;
		}
		if (_GetPartner() == null)
		{
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		param = (GachaMukBalloon.RoutineParam)param_;
		bal = (GachaMukBalloon)decoparts;
		playing = true;
		defaultPosition = GetPosition();
		Animation balloonAnimation = param.balloonAnimation;
		Transform balloonObjects = param.balloonObjects;
		if (!balloonAnimation.IsPlaying("BalloonAnimation") && !RequestingAbort())
		{
			exSprite balSprite = bal.GetComponent<exSprite>();
			KeepGotoNoNormalize(param.jumpPoint);
			yield return null;
			bal.Assign(this, param);
			RunAsyncAndBlockedResume(_Wait());
			yield return null;
			if (!RequestingAbort())
			{
				character.SetFront();
				SetLookDirection(decoparts.GetCenter());
				PlayJumpMotionAsync(param.ridePoint);
				yield return null;
				SetPosition(param.ridePoint);
				PlayLoop(CharaAnime.Wait);
				balloonAnimation.Play("BalloonAnimation");
				Vector3 charadefaultPosition = GetPosition();
				float actionTimer = 0f;
				float gladTimer = 20f;
				float seTime = 10f;
				while (gladTimer > 0f)
				{
					Vector3 newPosition = new Vector3(charadefaultPosition.x, Mathf.Clamp(balloonObjects.position.y + param.charaOffset, charadefaultPosition.y, balloonObjects.position.y + 3f), charadefaultPosition.z);
					if (balSprite != null)
					{
						balSprite.offset = new Vector2(0f, balloonObjects.localPosition.y + 1f);
					}
					SetPosition(newPosition);
					float dt = Time.deltaTime;
					actionTimer -= dt;
					gladTimer -= dt;
					seTime -= dt;
					if (seTime <= 0f)
					{
						bal.PlayOnTopSE();
						bal.SetOnTop(true);
						seTime = 30f;
					}
					if (actionTimer < 0f)
					{
						Character.DIRECTION beforeDirection = character.Direction;
						character.SetLeftOrRight(Random.Range(0, 2) == 0);
						character.SetFrontOrBack(Random.Range(0, 2) == 0);
						actionTimer = bal.waitActionInterval + 1f;
						if (character.Direction != beforeDirection)
						{
							animeManager.UpdateImage();
						}
					}
					yield return null;
				}
				HideShadow();
				Vector3 endPos = param.jumpPoint + Vector3.up * 3.9f;
				bal.PlayFlySE();
				SetLookDirection(endPos);
				RunAsyncAndBlockedResume(_PlayJumpMotion(GetPosition(), (GetPosition() + endPos) * 0.5f + Vector3.up * 1f, endPos, 7.2f));
				yield return null;
			}
			float t = 0f;
			float flyTime = 3f;
			Vector3 _from = GetPosition() + Vector3.down * 1f;
			Vector3 _to = param.jumpPoint + Vector3.down * 1f;
			bal.ShowBalloon(param, true);
			bal.SetBalloonLR(param, _from.x > bal.transform.position.x);
			PlayLoop(CharaAnime.Balloon);
			for (; t < flyTime; t += Time.deltaTime)
			{
				SetPosition(Vector3.Lerp(_from, _to, t / flyTime));
				bal.SetBalloon(param, GetPosition());
				yield return null;
			}
			RestoreShadow();
			SetPosition(_to + Vector3.up * 1f);
			bal.ShowBalloon(param, false);
			PlayAnimeAsync(CharaAnime.Glad, 4);
			yield return null;
			PlayLoop(CharaAnime.Wait);
			while (balloonAnimation.IsPlaying("BalloonAnimation"))
			{
				if (balSprite != null)
				{
					balSprite.offset = new Vector2(0f, balloonObjects.localPosition.y + 1f);
				}
				SetLookDirection(balloonObjects.transform.position);
				yield return null;
			}
			playing = false;
			if (bal != null)
			{
				bal.LidSetDefault();
			}
			GotoWalkLinerNoNormalize(param.entryPoint, null, 1.5f);
			yield return null;
		}
		else
		{
			playing = false;
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
			GotoWalkLinerNoNormalize(param.entryPoint);
			yield return null;
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (bal != null)
		{
			bal.Release(this, param);
			bal.Finish(param);
			bal.LidSetDefault();
		}
		yield return null;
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
		while (t < time)
		{
			float a = Mathf.Clamp01(t * invTime);
			SetPosition(path.GetPointAtTime(a));
			t += Time.deltaTime;
			yield return null;
		}
		SetPosition(toPosition);
	}
}
