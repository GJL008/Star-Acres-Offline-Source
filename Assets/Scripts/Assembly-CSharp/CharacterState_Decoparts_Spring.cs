using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Spring : CharacterState_DecopartsBase
{
	private Spring.RoutineParam routineParam;

	private SpringView body;

	public CharacterState_Decoparts_Spring(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Spring)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		_ResetSpring();
		if (decoparts != null)
		{
			((Spring)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		_ResetSpring();
		RestoreShadow();
		return base.OnDecopartsMoving();
	}

	private void _ResetSpring()
	{
		if (body != null)
		{
			SetRotate(0f);
			body.SetSpringBodyRotate(0f);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (Spring.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Spring spring = (Spring)decoparts;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 jumpPosition = basePosition + routineParam.jumpPoint;
		Vector3 exitPosition = basePosition + routineParam.exitPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.actionStartTiming);
		body = decoparts.GetComponent<SpringView>();
		SetDirection();
		character.SetFront();
		PlayJumpMotionAsync(basePosition + routineParam.jumpPoint);
		yield return null;
		if (routineParam.actionType == Spring.ActionType.Sit)
		{
			playing = true;
			SetDirection(true);
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((fromPosition.x < toPosition.x) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			PlayAnimeAndMoveAsync(CharaAnime.Sitdown, basePosition + routineParam.actionPoint, -1f);
			yield return null;
			float t = 0f;
			float time = routineParam.actionTime;
			float sitTime = Random.Range(spring.minSitTime, spring.maxSitTime);
			Quaternion eyeRotate = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, -45f, 0f);
			Vector3 rotateAxis = new Vector3(0f, 0f, 1f);
			Vector3 charaOffsetPositionBase = GetPosition();
			float charaOffsetRotateBase = GetRotate();
			float angle = 0f;
			float swingSpeed = (decoparts.IsTurned() ? (0f - spring.firstSwingSpeed) : spring.firstSwingSpeed);
			while (true)
			{
				Vector3 swingOffset = new Vector3(0f, spring.swingOffset, 0f);
				Vector3 swingOffsetBase = eyeRotate * swingOffset;
				Vector3 swingCharaOffsetPositionBase = spring.springBody.transform.parent.localPosition;
				float swingCharaOffsetRotateBase = spring.springBody.transform.rotation.z;
				float swingAccele = spring.swingAccele;
				float swingCoefficient = spring.swingCoefficient;
				float charaCoefficient = spring.charaCoefficient;
				float dt = Time.deltaTime;
				int partition = 8;
				dt = dt / (float)partition * spring.timeScale;
				float f = ((!(angle > 0f)) ? swingAccele : (0f - swingAccele));
				if (t < time && !RequestingAbort())
				{
					if (f * swingSpeed > 0f)
					{
						f *= swingCoefficient;
					}
				}
				else
				{
					if (f * swingSpeed < 0f)
					{
						f *= swingCoefficient;
					}
					if (Mathf.Abs(swingSpeed) < 2f && Mathf.Abs(angle) < 2f)
					{
						break;
					}
				}
				swingSpeed += f * dt;
				angle += swingSpeed * dt;
				angle = Mathf.Clamp(angle, 0f - spring.maxSwingAngle, spring.maxSwingAngle);
				swingSpeed = Mathf.Clamp(swingSpeed, 0f - spring.maxSwingSpeed, spring.maxSwingSpeed);
				Vector3 offset = Quaternion.AngleAxis(0f - angle, rotateAxis) * swingOffset;
				offset.x = 0f - offset.x;
				body.SetSpringBodyRotate(angle * swingCoefficient);
				SetRotate((charaOffsetRotateBase + angle) * charaCoefficient);
				offset.z = -0.015f;
				SetPosition(swingCharaOffsetPositionBase + offset);
				t += dt;
				yield return null;
			}
			SetRotate(charaOffsetRotateBase);
			SetPosition(charaOffsetPositionBase);
			body.SetSpringBodyRotate(0f);
			yield return null;
		}
		PlayAnimeAndMoveAsync(CharaAnime.Situp, basePosition + routineParam.jumpPoint, -1f);
		yield return null;
		playing = false;
		SetLookDirectionLR(toPosition);
		PlayJumpMotionAsync(exitPosition);
		yield return null;
	}
}
