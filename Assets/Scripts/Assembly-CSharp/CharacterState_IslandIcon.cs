using System.Collections;
using UnityEngine;

public class CharacterState_IslandIcon : CharacterStateBase
{
	public class RoutineParam
	{
		public int BeginPointIndex;

		public Vector3[] MovePoint;
	}

	public CharacterState_IslandIcon(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.IslandIcon, CharacterStateType.Free)
	{
		chara.Mute = true;
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		RoutineParam routineParam = (RoutineParam)param;
		Vector3[] movePoint = routineParam.MovePoint;
		int currentIndex = routineParam.BeginPointIndex;
		SetPosition(movePoint[currentIndex]);
		int moveDirection = 1;
		while (true)
		{
			int random = Random.Range(0, 100);
			if (random < 30)
			{
				Vector3 position = movePoint[currentIndex];
				if (Random.Range(0, 2) == 0)
				{
					GotoWalkLinerNoNormalize(position);
				}
				else
				{
					GotoRunningLinerNoNormalize(position);
				}
				currentIndex = (currentIndex + moveDirection + movePoint.Length) % movePoint.Length;
				yield return null;
				if (random < 5)
				{
					PlayAnimeAsync(CharaAnime.Tumble);
					yield return null;
				}
			}
			else if (random < 50)
			{
				PlayAnimeAsync(CharaAnime.SleepBegin);
				yield return null;
				animeManager.PlayLoop(CharaAnime.Sleeping);
				float sleepTime = Random.Range(1f, 3f);
				while (sleepTime > 0f)
				{
					sleepTime -= Time.deltaTime;
					yield return null;
				}
				PlayAnimeAsync(CharaAnime.SleepEnd);
				yield return null;
			}
			else if (random < 70)
			{
				PlayAnimeAsync(CharaAnime.Wait);
				yield return null;
				moveDirection = -moveDirection;
			}
			else if (random < 90)
			{
				PlayAnimeAsync(CharaAnime.GladMute);
				yield return null;
			}
			else if (random < 90)
			{
				PlayAnimeAsync(CharaAnime.Surprise);
				yield return null;
			}
		}
	}
}
