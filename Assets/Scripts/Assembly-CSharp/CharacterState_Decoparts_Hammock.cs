using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Hammock : CharacterState_DecopartsBase
{
	private HammockView hammock;

	public CharacterState_Decoparts_Hammock(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Hammock)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		_ResetHammock();
		((BeachChair)decoparts).Finish();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		_ResetHammock();
		return base.OnDecopartsMoving();
	}

	private void _ResetHammock()
	{
		if (hammock != null)
		{
			hammock.SetHammockNetPositoin(Vector3.zero);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		BeachChair.RoutineParam routineParam = (BeachChair.RoutineParam)param_;
		BeachChair chair = (BeachChair)decoparts;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.sitPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, chair.sitStartTiming);
		hammock = decoparts.GetComponent<HammockView>();
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		SetDirection();
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown, toPosition, chair.sitTime);
		yield return null;
		playing = true;
		SetDirection(true);
		SetPosition(basePosition + routineParam.sleepPoint);
		PlayAnimeAsync(CharaAnime.SleepChairBegin);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sleeping);
		float sleepTime = Random.Range(chair.minSleepTime, chair.maxSleepTime);
		Quaternion eyeRotate = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, -45f, 0f);
		Vector3 rotateAxis = new Vector3(1f, 0f, 0f);
		Vector3 charaOffsetBase = GetPosition();
		float t = 0f;
		float angle = 0f;
		float swingSpeed = chair.firstSwingSpeed;
		while (true)
		{
			Vector3 swingOffset = new Vector3(0f, 0f - chair.swingOffset, 0f);
			Vector3 swingOffsetBase = eyeRotate * swingOffset;
			float swingAccele = chair.swingAccele;
			float cofficient = chair.swingCofficient;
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
			angle = Mathf.Clamp(angle, 0f - chair.maxSwingAngle, chair.maxSwingAngle);
			swingSpeed = Mathf.Clamp(swingSpeed, 0f - chair.maxSwingSpeed, chair.maxSwingSpeed);
			Vector3 offset = eyeRotate * Quaternion.AngleAxis(angle, rotateAxis) * swingOffset - swingOffsetBase;
			offset.z = 0f;
			offset = decoparts.RevisionTurn(offset);
			SetPosition(charaOffsetBase + offset);
			hammock.SetHammockNetPositoin(offset);
			t += dt;
			yield return null;
		}
		SetPosition(charaOffsetBase);
		hammock.SetHammockNetPositoin(Vector3.zero);
		PlayAnimeAsync(CharaAnime.SleepChairEnd);
		yield return null;
		playing = false;
		SetDirection();
		PlayAnimeAndMoveAsync(CharaAnime.Situp, middlePosition, chair.sitTime);
		yield return null;
		GotoWalkLiner(fromPosition);
		yield return null;
	}
}
