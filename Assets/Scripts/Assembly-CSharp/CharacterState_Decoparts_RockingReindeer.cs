using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_RockingReindeer : CharacterState_DecopartsBase
{
	private RockingReindeer.RoutineParam routineParam;

	private RockingReindeer rockingReindeer;

	public bool Landing { get; private set; }

	public new bool Exit { get; private set; }

	public CharacterState_Decoparts_RockingReindeer(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_RockingReindeer)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		SetRotate(0f);
		Landing = false;
		Exit = false;
		if (decoparts != null)
		{
			rockingReindeer.GetOff(routineParam);
			rockingReindeer.Finish(routineParam);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		SetRotate(0f);
		Exit = false;
		Landing = false;
		OnFinished();
		return base.OnDecopartsMoving();
	}

	private RockingReindeerManager.CharaTransform _GetTransform()
	{
		return rockingReindeer.GetCatTransform(routineParam);
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (RockingReindeer.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		rockingReindeer = decoparts.GetComponent<RockingReindeer>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 jumpPosition = basePosition + routineParam.jumpPoint;
		Vector3 exitPosition = basePosition + routineParam.exitPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		if (rockingReindeer.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(fromPosition.x > jumpPosition.x)) ? 1 : 0) | ((fromPosition.x > jumpPosition.x) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(fromPosition.x > jumpPosition.x)) ? 1 : 0) | ((!(fromPosition.x > jumpPosition.x)) ? 2 : 0));
		}
		animeManager.SetActiveShadow(false);
		PlayJumpMotionAsync(jumpPosition);
		yield return null;
		if (routineParam.actionType == RockingReindeer.ActionType.Sit)
		{
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			animeManager.Play(CharaAnime.Ride);
			yield return null;
			SetPosition(toPosition);
			rockingReindeer.GetOn(this, routineParam);
			Landing = true;
			float t = 0f;
			float sitTime = Random.Range(routineParam.minSitTime, routineParam.maxSitTime);
			while (t < sitTime && !RequestingAbort())
			{
				PlayLoop(CharaAnime.Ride);
				RockingReindeerManager.CharaTransform trans = _GetTransform();
				SetPosition(trans.position);
				SetRotate(trans.rotate);
				t += Time.deltaTime;
				yield return null;
			}
		}
		Exit = true;
		SetPosition(toPosition);
		SetRotate(0f);
		if (rockingReindeer.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((fromPosition.x > jumpPosition.x) ? 1 : 0) | ((!(fromPosition.x > jumpPosition.x)) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((fromPosition.x > jumpPosition.x) ? 1 : 0) | ((fromPosition.x > jumpPosition.x) ? 2 : 0));
		}
		PlayJumpMotionAsync(exitPosition);
		yield return null;
		if (Random.Range(0, 100) < 60)
		{
			PlayAnimeAsync(CharaAnime.GladMute, 3);
			yield return null;
		}
		else
		{
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
		}
	}
}
