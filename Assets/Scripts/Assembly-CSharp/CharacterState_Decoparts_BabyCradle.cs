using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_BabyCradle : CharacterState_DecopartsBase
{
	private BabyCradle cradle;

	public CharacterState_Decoparts_BabyCradle(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BabyCradle)
	{
	}

	public override void OnFinished()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		_ResetCradle();
		base.OnFinished();
		((BabyCradle)decoparts).Finish();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		_ResetCradle();
		return base.OnDecopartsMoving();
	}

	private void _ResetCradle()
	{
		if (cradle != null)
		{
			SetRotate(0f);
			cradle.SetCradleRotate(0f);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		BabyCradle.RoutineParam routineParam = (BabyCradle.RoutineParam)param_;
		cradle = (BabyCradle)decoparts;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.sitPoint;
		Vector3 actionPosition = basePosition + routineParam.sleepPoint;
		character.Direction = ((fromPosition.x < toPosition.x) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		PlayJumpMotionAsync(toPosition);
		yield return null;
		SetDirection();
		playing = true;
		SetDirection();
		SetPosition(basePosition + routineParam.sleepPoint);
		PlayAnimeAsync(CharaAnime.SleepChairBegin);
		yield return null;
		animeManager.Play(CharaAnime.Sleeping);
		float sleepTime = Random.Range(cradle.minSleepTime, cradle.maxSleepTime);
		Quaternion eyeRotate = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, -45f, 0f);
		Vector3 rotateAxis = new Vector3(1f, 0f, 0f);
		Vector3 charaOffsetPositionBase = GetPosition();
		float charaOffsetRotateBase = GetRotate();
		float t = 0f;
		float angle = 0f;
		float swingSpeed = cradle.firstSwingSpeed;
		while (true)
		{
			Vector3 swingOffset = new Vector3(0f, 0f - cradle.swingOffset, 0f);
			Vector3 swingOffsetBase = eyeRotate * swingOffset;
			float swingAccele = cradle.swingAccele;
			float cofficient = cradle.swingCofficient;
			float dt = Time.deltaTime;
			float f = ((!(angle > 0f)) ? swingAccele : (0f - swingAccele));
			if (t < sleepTime && !RequestingAbort())
			{
				if (f * swingSpeed > 0f)
				{
					f *= cofficient;
				}
			}
			else
			{
				if (f * swingSpeed < 0f)
				{
					f *= cofficient;
				}
				if (Mathf.Abs(swingSpeed) < 1f && Mathf.Abs(angle) < 1f)
				{
					break;
				}
			}
			swingSpeed += f * dt;
			angle += swingSpeed * dt;
			angle = Mathf.Clamp(angle, 0f - cradle.maxSwingAngle, cradle.maxSwingAngle);
			swingSpeed = Mathf.Clamp(swingSpeed, 0f - cradle.maxSwingSpeed, cradle.maxSwingSpeed);
			Vector3 offset = eyeRotate * Quaternion.AngleAxis(angle, rotateAxis) * swingOffset - swingOffsetBase;
			offset.z = 0f;
			offset = decoparts.RevisionTurn(offset);
			SetRotate(angle);
			if (decoparts.IsTurned())
			{
				SetPosition(charaOffsetPositionBase + offset);
			}
			else
			{
				SetPosition(charaOffsetPositionBase - offset);
			}
			cradle.SetCradleRotate(angle);
			t += dt;
			yield return null;
		}
		SetPosition(charaOffsetPositionBase);
		SetRotate(charaOffsetRotateBase);
		PlayAnimeAsync(CharaAnime.SleepChairEnd);
		yield return null;
		playing = false;
		SetDirection();
		character.Direction = ((!(fromPosition.x < toPosition.x)) ? Character.DIRECTION.BackRight : Character.DIRECTION.Left);
		PlayJumpMotionAsync(fromPosition);
		yield return null;
	}
}
