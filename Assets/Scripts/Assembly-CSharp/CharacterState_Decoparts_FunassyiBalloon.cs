using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FunassyiBalloon : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private FunassyiBalloon bal;

	private FunassyiBalloon.RoutineParam param;

	public CharacterState_Decoparts_FunassyiBalloon(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FunassyiBalloon)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (bal != null)
		{
			bal.Release(this, param);
			bal.Finish(param);
		}
	}

	private CharacterState_Decoparts_FunassyiBalloon _GetPartner()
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
		param = (FunassyiBalloon.RoutineParam)param_;
		bal = (FunassyiBalloon)decoparts;
		playing = true;
		defaultPosition = GetPosition();
		Animation balloonAnimation = param.balloonAnimation;
		Transform balloonObjects = param.balloonObjects;
		if (!balloonAnimation.IsPlaying("BalloonAnimation") && !RequestingAbort())
		{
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
				float gladTimer = 10f;
				bool gladFlag = true;
				exSprite balSprite = bal.GetComponent<exSprite>();
				while (balloonAnimation.IsPlaying("BalloonAnimation"))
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
					if (gladFlag && gladTimer < 0f)
					{
						if (param.characterIndex == 0)
						{
							bal.PlaySE();
						}
						switch (Random.Range(0, 5))
						{
						case 0:
							PlayAnimeAsync(CharaAnime.FunassyiHeadBangingNyanko);
							break;
						case 1:
							PlayAnimeAsync(CharaAnime.FunassyiPoseNyanko);
							break;
						default:
							PlayAnimeAsync(CharaAnime.GladMute, 5);
							break;
						}
						gladFlag = false;
						yield return null;
						PlayLoop(CharaAnime.Wait);
					}
					yield return null;
				}
				SetLookDirection(param.jumpPoint);
				character.SetBack();
				PlayJumpMotionAsync(param.jumpPoint);
				yield return null;
			}
			playing = false;
			if (bal != null)
			{
				bal.LidSetDefault();
			}
			GotoWalkLinerNoNormalize(param.entryPoint);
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
}
