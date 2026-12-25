using System.Collections;

public class CharacterState_Focus : CharacterStateBase
{
	public CharacterState_Focus(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Focus, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		PlayAnimeAsync(CharaAnime.Glad);
		yield return null;
		while (UIController.sInstance.NamePlate.gameObject.activeSelf)
		{
			yield return null;
		}
	}
}
