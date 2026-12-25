using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_HalloweenDeadTree : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	public CharacterState_Decoparts_HalloweenDeadTree(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_HalloweenDeadTree)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(defaultPosition);
		RestoreShadow();
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (decoparts != null)
		{
			((HalloweenDeadTree)decoparts).Finish();
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		HalloweenDeadTree.RoutineParam routineParam = (HalloweenDeadTree.RoutineParam)param_;
		HalloweenDeadTree halloweenDeadTree = (HalloweenDeadTree)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 jumpPosition = decoparts.transform.localPosition + routineParam.jumpPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		Animation leftAnimation = routineParam.LeftAnimation;
		Animation RightAnimation = routineParam.RightAnimation;
		float jumpHeight = routineParam.jumpHeight;
		playing = true;
		UpdateCharacterDivision(true);
		halloweenDeadTree.IvyShakeAnimation();
		yield return null;
		SetDirection(true);
		character.SetBack();
		animeManager.PlayLoop(CharaAnime.Wait);
		float waitTime = Random.Range(1f, 2f);
		float waitDeltaTime = 0f;
		while (waitDeltaTime < waitTime)
		{
			waitDeltaTime += Time.deltaTime;
			yield return null;
		}
		SetDirection(true);
		character.SetBack();
		PlayJumpMotionAsync(jumpPosition, 7.2f, jumpHeight);
		yield return null;
		yield return null;
		playing = false;
		if (decoparts != null)
		{
			((HalloweenDeadTree)decoparts).Finish();
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}

	private void UpdateCharacterDivision(bool IsEnteringRoom)
	{
		if (IsEnteringRoom)
		{
			character.SetBack();
			if (objManager.TurnFlag)
			{
				character.SetRight();
			}
			else
			{
				character.SetLeft();
			}
		}
		else
		{
			character.SetFront();
			if (objManager.TurnFlag)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
		}
	}
}
