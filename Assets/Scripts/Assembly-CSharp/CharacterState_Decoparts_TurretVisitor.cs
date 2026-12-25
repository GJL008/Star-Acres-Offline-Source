using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_TurretVisitor : CharacterStateBase
{
	private Turret turret;

	public CharacterState_Decoparts_TurretVisitor(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_TurretVisitor, CharacterStateType.Play)
	{
		RoutineTraits = Character.ROUTINE_TRAITS.DelayMovedState;
	}

	private bool _IsContinued()
	{
		return turret != null && turret.Playing && !RequestingAbort();
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		Turret.VisitorParam param = (Turret.VisitorParam)param_;
		turret = param.turret;
		GotoRunning(turret.GetComponent<ObjectManager>(), param.offset);
		yield return null;
		if (turret == null)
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
		if (turret != null && !abort)
		{
			PlayAnimeAsync(CharaAnime.GladMute, 5);
			yield return null;
			character.LastUseDecopartsTime = GameController.GetNowTime();
		}
		else if (Random.Range(0, 100) < 70)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
		}
		QuitCurrentState();
		yield return null;
	}
}
