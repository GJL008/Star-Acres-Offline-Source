using System.Collections;
using UnityEngine;

public class CharacterState_Glad : CharacterStateBase
{
	public CharacterState_Glad(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Glad, CharacterStateType.Free)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		PlayAnimeAsync(CharaAnime.Glad, Random.Range(2, 3));
		yield return null;
		if (IsNotMovable())
		{
			Vector3 currentPosition = GetPosition();
			int currentGrid = MapController.Position2NearMapId(currentPosition);
			Vector3 currentGridPosition = CharacterStateBase.GetPositionByMapId(currentGrid);
			if ((currentGridPosition - currentPosition).sqrMagnitude > 0.01f)
			{
				GotoWalkLiner(currentGridPosition);
				yield return null;
			}
		}
		ChangeState(CharacterState.Walk);
	}
}
