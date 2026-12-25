using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_UIShopCharacter : CharacterStateBase
{
	private class Motion
	{
		public CharaAnime anime;

		public Character.DIRECTION direction;

		public Motion(CharaAnime anime, Character.DIRECTION direction)
		{
			this.anime = anime;
			this.direction = direction;
		}
	}

	private const float ANIMATION_RESET_TIME_SEC = 5f;

	private static Motion[] m_TargetAnimes = new Motion[5]
	{
		new Motion(CharaAnime.Wait, Character.DIRECTION.Left),
		new Motion(CharaAnime.Walk, Character.DIRECTION.Left),
		new Motion(CharaAnime.Walk, Character.DIRECTION.Back),
		new Motion(CharaAnime.Run, Character.DIRECTION.Left),
		new Motion(CharaAnime.Run, Character.DIRECTION.Back)
	};

	private List<SoundManager.SE> m_RandomSounds = new List<SoundManager.SE>
	{
		SoundManager.SE.CatVoice1,
		SoundManager.SE.CatVoice2,
		SoundManager.SE.CatVoice3,
		SoundManager.SE.CatVoice4,
		SoundManager.SE.CatVoice5
	};

	private int m_CachedPushCount = -1;

	[SerializeField]
	private float m_AnimationTimeSec;

	public CharacterState_UIShopCharacter(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.UIShopCharacter, CharacterStateType.Play)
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
