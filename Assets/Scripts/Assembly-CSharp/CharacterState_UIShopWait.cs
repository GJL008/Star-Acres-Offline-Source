using System.Collections;

public class CharacterState_UIShopWait : CharacterStateBase
{
	public CharacterState_UIShopWait(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.UIShopWait, CharacterStateType.Play)
	{
		Character.ROUTINE_TRAITS routineTraits = (Character.ROUTINE_TRAITS)7;
		RoutineTraits = routineTraits;
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		PlayLoop(CharaAnime.Wait);
		while (true)
		{
			yield return null;
		}
	}
}
