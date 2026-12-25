using System.Collections;

public class CharacterState_Decoparts_Slope : CharacterState_DecopartsBase
{
	public CharacterState_Decoparts_Slope(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Rafflesia)
	{
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		Slope.RoutineParam param = (Slope.RoutineParam)param_;
		GotoWalkLiner(param.point);
		yield return null;
	}
}
