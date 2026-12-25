using System.Collections;
using UnityEngine;

public class CharacterState_ShopCat : CharacterStateBase
{
	public CharacterState_ShopCat(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.ShopCat, CharacterStateType.Free)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		while (true)
		{
			if (Random.Range(0, 100) < 50 && animeManager.CurrentAnime == CharaAnime.Wait)
			{
				character.FlipLR();
			}
			yield return new WaitForSeconds(2f);
		}
	}

	public void GoShopCounter(Vector3 counterPosition)
	{
		character.PushRoutine(_GoCounter(counterPosition), Character.ROUTINE_TRAITS.None, null);
	}

	private IEnumerator _GoCounter(Vector3 counterPosition)
	{
		GotoRunningLiner(CharacterStateBase.GetPositionByMapId(223));
		yield return null;
		GotoRunningLiner(CharacterStateBase.GetPositionByMapId(221));
		yield return null;
		GotoRunningLiner(CharacterStateBase.GetPositionByMapId(191));
		yield return null;
		Vector3[] path = new Vector3[1] { counterPosition + new Vector3(0f, -0.7f, 0f) };
		GotoRunningLiner(path, true, false);
		yield return null;
		OrderShopPositionManager.sInstance.ActiveCat();
		character.Destroy();
	}
}
