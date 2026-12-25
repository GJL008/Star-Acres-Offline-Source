using System.Collections;

public class CharacterState_ShopStop : CharacterStateBase
{
	public CharacterState_ShopStop(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.UIShopStop, CharacterStateType.Play)
	{
		Character.ROUTINE_TRAITS routineTraits = (Character.ROUTINE_TRAITS)7;
		RoutineTraits = routineTraits;
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		PlayLoop(CharaAnime.ShopStop);
		while (true)
		{
			yield return null;
		}
	}
}
