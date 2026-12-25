using System.Collections;

public class CharacterState_Purchase : CharacterStateBase
{
	public CharacterState_Purchase(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Purchase, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		UIController.sInstance.ShowClackerParticle();
		PlayAnimeAsync(CharaAnime.Glad, 5);
		yield return null;
		UIController.sInstance.HideClackerParticle();
		ChangeState(CharacterState.Walk);
	}
}
