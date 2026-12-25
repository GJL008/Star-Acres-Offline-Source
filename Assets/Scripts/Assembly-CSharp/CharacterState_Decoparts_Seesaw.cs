using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Seesaw : CharacterState_DecopartsBase
{
	public enum PlayMode
	{
		None = 0,
		Sit = 1,
		Situp = 2,
		WaitJump = 3,
		Jumping = 4,
		Jumped = 5
	}

	private Seesaw.RoutineParam routineParam;

	private Seesaw seesaw;

	private int jumpCount;

	private PlayMode mode;

	private bool rowed;

	public bool Jumping { get; private set; }

	public bool Jumped
	{
		get
		{
			return mode == PlayMode.Jumped;
		}
	}

	public CharacterState_Decoparts_Seesaw(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Seesaw)
	{
	}

	public Vector3 GetCharaPosition()
	{
		return GetPosition();
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		SetRotate(0f);
		if (seesaw != null)
		{
			seesaw.GetOff(routineParam);
			seesaw.EndUsed();
			seesaw.Finish(routineParam);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		SetRotate(0f);
		if (routineParam != null)
		{
			SetPosition(routineParam.entryPoint);
		}
		return base.OnDecopartsMoving();
	}

	private SeesawBoard.CharaTransform _GetTransform()
	{
		return seesaw.GetCatTransform(routineParam);
	}

	private void _SetDirectionByGetOn()
	{
		SetLookDirection(seesaw.GetBoardCenter());
	}

	private IEnumerator _GetOn()
	{
		while (!seesaw.IsStoped())
		{
			yield return null;
		}
		SeesawBoard.CharaTransform target = _GetTransform();
		SetLookDirection(target.position);
		PlayJumpMotionAsync(target.position + seesaw.GetStandOffset(routineParam) + seesaw.getonOffset);
		yield return null;
		_SetDirectionByGetOn();
		seesaw.GetOn(this, routineParam);
		_PlayAnimeAndTransformOnBoardAsync(CharaAnime.Sitdown2, seesaw.GetSitOffset(routineParam), null, -1f);
		yield return null;
	}

	private int _GetPartnerJumpCount()
	{
		if (seesaw != null)
		{
			return seesaw.GetPartnerJumpCount(routineParam);
		}
		return 0;
	}

	public int GetJumpCount()
	{
		return jumpCount;
	}

	private PlayMode _GetPartnerMode()
	{
		PlayMode result = PlayMode.None;
		if (seesaw != null)
		{
			result = seesaw.GetPartnerMode(routineParam);
		}
		return result;
	}

	public PlayMode GetMode()
	{
		return mode;
	}

	private IEnumerator _GetOff()
	{
		if (mode == PlayMode.Sit)
		{
			_PlayAnimeAndTransformOnBoardAsync(CharaAnime.Situp2, seesaw.GetStandOffset(routineParam), 0f, -1f);
			yield return null;
		}
		_PlayJumpMotionFromBoardAsync(routineParam.sitStartPoint);
		yield return null;
	}

	private IEnumerator _Rowed()
	{
		playing = true;
		RunAsyncAndBlockedResume(_GetOn());
		yield return null;
		mode = PlayMode.Sit;
		bool jumpModeActived = Random.Range(0, 100) < seesaw.jumpModeParsent;
		rowed = false;
		float time = 0f;
		float rowedTime = Random.Range(seesaw.minPlayTime, seesaw.maxPlayTime);
		float oneTime = 0f;
		bool getoff = false;
		if (!seesaw.ExistPartner(routineParam))
		{
			CatController.GotoFreeCatToDecoparts(objManager, false, 1);
		}
		while (!RequestingAbort() && time < rowedTime && oneTime < 7f && !getoff)
		{
			float dt = Time.deltaTime;
			if (jumpModeActived && mode == PlayMode.Sit && time > 10f)
			{
				mode = PlayMode.Situp;
				jumpModeActived = false;
			}
			if (seesaw.ExistPartner(routineParam))
			{
				rowed = true;
			}
			else if (!rowed)
			{
				oneTime += dt;
				time = 0f;
			}
			else
			{
				getoff = true;
			}
			SeesawBoard.CharaTransform trans = _GetTransform();
			if (mode == PlayMode.Sit)
			{
				SetPosition(trans.position + seesaw.GetSitOffset(routineParam));
				SetRotate(trans.rotate);
				if (_GetPartnerMode() == PlayMode.WaitJump)
				{
					mode = PlayMode.Situp;
				}
			}
			else if (mode == PlayMode.Situp)
			{
				_PlayAnimeAndTransformOnBoardAsync(CharaAnime.Situp2, seesaw.GetStandOffset(routineParam), 0f, -1f);
				yield return null;
				animeManager.PlayLoop(CharaAnime.Wait);
				mode = PlayMode.WaitJump;
			}
			else if (mode == PlayMode.WaitJump)
			{
				SetPosition(trans.position + seesaw.GetStandOffset(routineParam));
				if (_GetPartnerMode() == PlayMode.WaitJump && seesaw.OnTop(routineParam))
				{
					animeManager.SetActiveShadow(false);
					RunAsyncAndBlockedResume(_Jump());
					yield return null;
					animeManager.SetActiveShadow(true);
					mode = PlayMode.Jumped;
				}
			}
			else if (mode == PlayMode.Jumped)
			{
				SetPosition(trans.position + seesaw.GetStandOffset(routineParam));
				if (seesaw.OnBottom(routineParam))
				{
					mode = PlayMode.WaitJump;
					if (Random.Range(0, 100) < 40)
					{
						animeManager.Play(CharaAnime.GladMute2, 2, () =>
						{
							if (!RequestingAbort())
							{
								animeManager.PlayLoop(CharaAnime.Wait);
							}
						});
					}
				}
			}
			time += dt;
			yield return null;
		}
		rowed = time > rowedTime * 0.25f;
		RunAsyncAndBlockedResume(_GetOff());
		yield return null;
		playing = false;
	}

	private IEnumerator _Jump()
	{
		Jumping = true;
		Vector3 firstPosition = GetPosition();
		bool firstJump = _GetPartnerJumpCount() == 0 && jumpCount == 0;
		jumpCount++;
		animeManager.Play(CharaAnime.Jump1, () =>
		{
			animeManager.PlayLoop(CharaAnime.Jump2);
		});
		float height = 0.01f;
		float gravity = seesaw.gravity;
		float endHeight = seesaw.jumpEndHeight;
		float velocity = ((!firstJump) ? Random.Range(seesaw.minJumpSpeed, seesaw.maxJumpSpeed) : seesaw.firstJumpSpeed);
		while (true)
		{
			int partition = 8;
			float dt = Time.deltaTime / (float)partition;
			for (int i = 0; i < partition; i++)
			{
				if (!(height <= endHeight) || !(velocity < 0f))
				{
					velocity += gravity * dt;
					height += velocity * dt;
					continue;
				}
				SetPosition(new Vector3(0f, height, 0f) + firstPosition);
				animeManager.Play(CharaAnime.Jump3, () =>
				{
					if (!RequestingAbort())
					{
						animeManager.PlayLoop(CharaAnime.Wait);
					}
				});
				Jumping = false;
				yield break;
			}
			SetPosition(new Vector3(0f, height, 0f) + firstPosition);
			yield return null;
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		seesaw = (Seesaw)decoparts;
		routineParam = (Seesaw.RoutineParam)param_;
		seesaw.BeginUsed();
		if (seesaw.GetUsedCount() == 1 && decoparts.GetGotoDecopartsChara() == 0)
		{
			CatController.GotoFreeCatToDecoparts(objManager, false, 1);
		}
		KeepGotoNoNormalize(routineParam.sitStartPoint);
		yield return null;
		rowed = false;
		if (seesaw.GetUsedCount() <= 1)
		{
			float time = Random.Range(seesaw.minWaitTime, seesaw.maxWaitTime);
			float flipCount = 0f;
			animeManager.PlayLoop(CharaAnime.Wait);
			character.SetFront();
			while (time > 0f && seesaw.GetUsedCount() <= 1)
			{
				if (flipCount > 0.8f)
				{
					Character.DIRECTION beforeDirection = character.Direction;
					character.SetLeftOrRight(Random.Range(0, 2) == 0);
					flipCount = 0f;
					if (character.Direction != beforeDirection)
					{
						animeManager.UpdateImage();
					}
				}
				float dt = Time.deltaTime;
				flipCount += dt;
				time -= dt;
				yield return null;
			}
			rowed = seesaw.GetUsedCount() > 1 || Random.Range(0, 100) < 20;
		}
		else
		{
			rowed = true;
		}
		if (rowed)
		{
			RunAsyncAndBlockedResume(_Rowed());
			yield return null;
		}
		if (!rowed)
		{
			PlayAnimeAsync(CharaAnime.Heartbroken, 5);
			yield return null;
		}
		else if (!RequestingAbort())
		{
			PlayAnimeAsync(CharaAnime.GladMute, 3);
			yield return null;
		}
		else
		{
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
		}
		GotoRunningOrWalkNoNormalizeIfAbort(routineParam.entryPoint);
		yield return null;
	}

	private void _PlayAnimeAndTransformOnBoardAsync(CharaAnime anime, Vector3 toOffset, float? toRotate = null, float time = -1f)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndTransformOnBoard(anime, toOffset, toRotate, time));
	}

	private IEnumerator _PlayAnimeAndTransformOnBoard(CharaAnime anime, Vector3 toOffset, float? toRotate, float time)
	{
		if (time == -1f)
		{
			time = animeManager.GetAnimeLength(anime);
		}
		Vector3 currentPosition = _GetTransform().position;
		Vector3 fromOffset = GetPosition() - currentPosition;
		float currentRotate = GetRotate();
		animeManager.Play(anime);
		float t = 0f;
		SeesawBoard.CharaTransform trans;
		while (t < time)
		{
			t += Time.deltaTime;
			float a = t / time;
			trans = _GetTransform();
			SetPosition(trans.position + Vector3.Lerp(fromOffset, toOffset, a));
			if (toRotate.HasValue)
			{
				SetRotate(Mathf.LerpAngle(trans.rotate, toRotate.Value, a));
			}
			else
			{
				SetRotate(Mathf.LerpAngle(currentRotate, trans.rotate, a));
			}
			yield return null;
		}
		trans = _GetTransform();
		SetPosition(trans.position + toOffset);
		if (toRotate.HasValue)
		{
			SetRotate(toRotate.Value);
		}
		else
		{
			SetRotate(trans.rotate);
		}
	}

	private void _PlayJumpMotionFromBoardAsync(Vector3 toPosition, float moveSpeed = 7.2f, float jumpHeight = 1f)
	{
		Vector3 position = GetPosition();
		Vector3 middlePosition = (position + toPosition) * 0.5f;
		middlePosition.y = Mathf.Max(position.y, toPosition.y) + jumpHeight;
		RunAsyncAndBlockedResume(_PlayJumpMotionFromBoard(position, middlePosition, toPosition, moveSpeed));
	}

	private IEnumerator _PlayJumpMotionFromBoard(Vector3 fromPosition, Vector3 middlePosition, Vector3 toPosition, float moveSpeed)
	{
		Bezier2 path = new Bezier2(fromPosition, middlePosition, toPosition);
		_PlayAnimeAndTransformOnBoardAsync(CharaAnime.Jump1, Vector3.zero, 0f, -1f);
		yield return null;
		seesaw.GetOff(routineParam);
		SetLookDirection(toPosition);
		animeManager.PlayLoop(CharaAnime.Jump2);
		float time = path.GetLength() / moveSpeed;
		float invTime = 1f / time;
		float t = 0f;
		Transform shadowTransform = animeManager.shadow.transform;
		exSprite sprite = shadowTransform.GetComponent<exSprite>();
		bool shadowActived = shadowTransform.gameObject.activeSelf;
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
			if (shadowActived != active)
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
