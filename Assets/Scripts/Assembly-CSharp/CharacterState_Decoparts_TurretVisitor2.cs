using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_TurretVisitor2 : CharacterStateBase
{
	private Turret2 turret2;

	public CharacterState_Decoparts_TurretVisitor2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_TurretVisitor2, CharacterStateType.Play)
	{
		RoutineTraits = Character.ROUTINE_TRAITS.DelayMovedState;
	}

	private bool _IsContinued()
	{
		return turret2 != null && turret2.Playing && !RequestingAbort();
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		Turret2.VisitorParam param = (Turret2.VisitorParam)param_;
		turret2 = param.turret2;
		Vector3 basePosition = turret2.transform.localPosition;
		Vector3 entryPosition = basePosition + param.offset;
		Vector3 actionPosition = basePosition + param.actionPoint;
		Vector3 exitPosition = basePosition + param.exitPoint;
		GotoRunning(turret2.GetComponent<ObjectManager>(), param.offset);
		yield return null;
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x > actionPosition.x)) ? 1 : 0) | 2);
		PlayJumpMotionAsync(actionPosition);
		yield return null;
		if (turret2 == null)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
			QuitCurrentState();
			yield return null;
		}
		float playingAnime = 0f;
		bool played = false;
		while (_IsContinued())
		{
			int random = Random.Range(0, 100);
			played = true;
			if (random < 80)
			{
				PlayAnimeAsync(CharaAnime.DrumNoTool);
			}
			else
			{
				PlayAnimeAsync(CharaAnime.GladMute);
			}
			yield return null;
			character.SetFront();
			if (Random.Range(0, 2) == 0)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
		}
		bool abort = RequestingAbort() || !played;
		if (turret2 != null && !abort)
		{
			PlayAnimeAsync(CharaAnime.GladMute, 5);
			yield return null;
			character.Direction = (Character.DIRECTION)(((entryPosition.x > actionPosition.x) ? 1 : 0) | 0);
			PlayJumpMotionAsync(exitPosition);
			yield return null;
			character.LastUseDecopartsTime = GameController.GetNowTime();
		}
		else if (Random.Range(0, 100) < 70)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
			character.Direction = (Character.DIRECTION)(((entryPosition.x > actionPosition.x) ? 1 : 0) | 0);
			PlayJumpMotionAsync(exitPosition);
			yield return null;
		}
		QuitCurrentState();
		yield return null;
	}
}
