using System.Collections;
using System.Linq;
using UnityEngine;

public class CharacterState_UIShopRecommend : CharacterStateBase
{
	private CharaAnime[] m_Anime = new CharaAnime[3]
	{
		CharaAnime.Wait,
		CharaAnime.GladMute,
		CharaAnime.FarmCare
	};

	public CharacterState_UIShopRecommend(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.UIShopRecommend, CharacterStateType.Play)
	{
		Character.ROUTINE_TRAITS routineTraits = (Character.ROUTINE_TRAITS)7;
		RoutineTraits = routineTraits;
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		PlayLoop(CharaAnime.Wait);
		float now = 0f;
		float limit = 2f;
		while (now < limit)
		{
			now += Time.deltaTime;
			yield return null;
		}
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		animeManager.PlayLoop(CharaAnime.SigPose);
		yield return null;
		float now2 = 0f;
		float limit2 = 2f;
		while (now2 < limit2)
		{
			now2 += Time.deltaTime;
			yield return null;
		}
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		PlayLoop(CharaAnime.Wait);
		float now3 = 0f;
		float limit3 = 2f;
		while (now3 < limit3)
		{
			now3 += Time.deltaTime;
			yield return null;
		}
		while (true)
		{
			PlayAnimeAsync(m_Anime[Random.Range(0, m_Anime.Count())]);
			yield return null;
			float now4 = 0f;
			float limit4 = Random.Range(5, 10);
			PlayLoop(CharaAnime.Wait);
			while (now4 < limit4)
			{
				now4 += Time.deltaTime;
				yield return null;
			}
		}
	}
}
