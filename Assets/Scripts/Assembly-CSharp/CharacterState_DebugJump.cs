using System.Collections;
using UnityEngine;

public class CharacterState_DebugJump : CharacterStateBase
{
	public CharacterState_DebugJump(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.DebugJump, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		Vector3 target = (Vector3)param;
		Jump(target);
		yield return null;
		ChangeState(CharacterState.Walk);
		yield return null;
	}
}
