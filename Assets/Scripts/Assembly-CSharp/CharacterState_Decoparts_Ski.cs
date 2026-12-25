using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_Ski : CharacterState_DecopartsBase
{
	private Ski.RoutineParam routineParam;

	public CharacterState_Decoparts_Ski(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Ski)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			((Ski)decoparts).Finish(routineParam.useFlag);
		}
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (Ski.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		bool abort = false;
		Ski ski = decoparts.GetComponent<Ski>();
		float actionInterval = 0f;
		while (true)
		{
			if (RequestingAbort())
			{
				abort = true;
				break;
			}
			bool success2 = false;
			Vector3 firstPos = ski.WaitPoint(character, ref success2) + basePosition;
			if (success2)
			{
				GotoRunningLinerNoNormalize(firstPos);
				yield return null;
			}
			if (!success2)
			{
				break;
			}
			actionInterval = Random.Range(1f, 10f);
			bool success3 = false;
			while (ski.WaitPointNumber(character) != 0 || ski.waitCharacter != character)
			{
				if (RequestingAbort())
				{
					abort = true;
					break;
				}
				int nownumber = ski.WaitPointNumber(character);
				while (ski.WaitCheck(character))
				{
					if (RequestingAbort())
					{
						abort = true;
						break;
					}
					ski.FreeLiftWaitCharacter(character);
					Vector3 pos = ski.WaitPoint(character, ref success3) + basePosition;
					if (success3)
					{
						GotoRunningLinerNoNormalize(pos);
						yield return null;
						yield return null;
						continue;
					}
					break;
				}
				actionInterval -= Time.deltaTime;
				if (actionInterval <= 0f)
				{
					actionInterval = Random.Range(1f, 10f);
					PlayAnimeAsync(CharaAnime.GladMute2);
					yield return null;
				}
				else
				{
					PlayLoop(CharaAnime.Wait);
					yield return null;
				}
				if (ski.WaitPointNumber(character) == 0 && ski.waitCharacter == null)
				{
					ski.waitCharacter = character;
				}
				yield return null;
			}
			if (RequestingAbort())
			{
				abort = true;
				break;
			}
			ski.FreeLiftWaitCharacter(character);
			GotoRunningLinerNoNormalize(routineParam.subridewaitPoint + basePosition);
			yield return null;
			GotoRunningLinerNoNormalize(routineParam.ridewaitPoint + basePosition);
			yield return null;
			SkiLift nearLift = null;
			while (nearLift == null)
			{
				for (int i = 0; i < ski.skiLift.Length; i++)
				{
					if (ski.skiLift[i].liftPointNum == 10)
					{
						nearLift = ski.skiLift[i];
					}
				}
				PlayLoop(CharaAnime.Wait);
				yield return null;
			}
			while (nearLift.busy)
			{
				PlayLoop(CharaAnime.Wait);
				yield return null;
			}
			bool comeLift = false;
			while (!nearLift.arrive)
			{
				if (!comeLift)
				{
					ski.waitCharacter = null;
					comeLift = true;
				}
				Vector3 charaPos = nearLift.transform.localPosition + basePosition;
				Vector3 offset = ski.sitOffSet;
				if (nearLift.liftPointNum == 10)
				{
					offset.x += 0.5f;
					offset.z -= 0.1f;
					PlayLoop(CharaAnime.SitSide);
					if (ski.IsTurned())
					{
						character.SetLeft();
					}
					else
					{
						character.SetRight();
					}
				}
				if (nearLift.liftPointNum == 11)
				{
					offset.x += 0.5f;
					offset.z -= 0.1f;
					PlayLoop(CharaAnime.SitSide);
					if (ski.IsTurned())
					{
						character.SetLeft();
					}
					else
					{
						character.SetRight();
					}
				}
				if (nearLift.liftPointNum == 12)
				{
					offset.x += 0.4f;
					offset.z += 0.5f;
					PlayLoop(CharaAnime.Sit2);
					if (ski.IsTurned())
					{
						character.SetLeft();
					}
					else
					{
						character.SetRight();
					}
				}
				if (nearLift.liftPointNum == 13)
				{
					offset.x += 0.1f;
					offset.y += 0.2f;
					offset.z += 0.2f;
					PlayLoop(CharaAnime.SitBack);
					if (ski.IsTurned())
					{
						character.SetLeft();
					}
					else
					{
						character.SetRight();
					}
				}
				if (nearLift.liftPointNum == 14)
				{
					offset.x += 0.1f;
					offset.y += 0.2f;
					offset.z += 0.2f;
					PlayLoop(CharaAnime.SitBack);
					if (ski.IsTurned())
					{
						character.SetLeft();
					}
					else
					{
						character.SetRight();
					}
				}
				if (nearLift.liftPointNum == 15)
				{
					offset.x -= 0.2f;
					offset.y += 0.2f;
					offset.z += 1.5f;
					PlayLoop(CharaAnime.Sit2);
					if (ski.IsTurned())
					{
						character.SetRight();
					}
					else
					{
						character.SetLeft();
					}
				}
				if (nearLift.liftPointNum == 16)
				{
					offset.x -= 0.2f;
					offset.y += 0.2f;
					offset.z += 1.5f;
					PlayLoop(CharaAnime.Sit2);
					if (ski.IsTurned())
					{
						character.SetRight();
					}
					else
					{
						character.SetLeft();
					}
				}
				if (nearLift.liftPointNum == 0 || nearLift.liftPointNum == 1)
				{
					offset.x -= 0.2f;
					offset.y += 0.2f;
					offset.z += 0.5f;
					PlayLoop(CharaAnime.Sit2);
					if (ski.IsTurned())
					{
						character.SetRight();
					}
					else
					{
						character.SetLeft();
					}
				}
				if (nearLift.liftPointNum == 2 || nearLift.liftPointNum == 3)
				{
					offset.x -= 0.2f;
					offset.z -= 0.1f;
					PlayLoop(CharaAnime.SitSide);
					if (ski.IsTurned())
					{
						character.SetRight();
					}
					else
					{
						character.SetLeft();
					}
				}
				if (nearLift.liftPointNum == 4)
				{
					offset.y -= 0.2f;
					offset.z -= 0.1f;
					PlayLoop(CharaAnime.Sit);
					if (ski.IsTurned())
					{
						character.SetRight();
					}
					else
					{
						character.SetLeft();
					}
				}
				if (nearLift.liftPointNum == 5 || nearLift.liftPointNum == 6 || nearLift.liftPointNum == 7)
				{
					offset.x += 0.1f;
					offset.z -= 0.1f;
					PlayLoop(CharaAnime.SitFront);
					if (ski.IsTurned())
					{
						character.SetBack();
					}
					else
					{
						character.SetFront();
					}
				}
				charaPos += ski.RevisionTurn(offset);
				SetPosition(charaPos);
				yield return null;
			}
			Vector3 readyPos = nearLift.transform.localPosition + basePosition + ski.sitOffSet;
			readyPos.z -= 5f;
			SetPosition(readyPos);
			List<Ski.ChangeClothInfo> list = new List<Ski.ChangeClothInfo> { ski.changeClothes[0] };
			Ski.ChangeClothInfo clothInfo = null;
			for (int j = 1; j < ski.changeClothes.Length; j++)
			{
				if (list[0].time > ski.changeClothes[j].time)
				{
					list.Clear();
					list.Add(ski.changeClothes[j]);
				}
				else if (list[0].time == ski.changeClothes[j].time)
				{
					list.Add(ski.changeClothes[j]);
				}
			}
			clothInfo = list[Random.Range(0, list.Count)];
			Ski.SpurRouteInfo[] spurPoints = ski.spurRoute01_01;
			int random = Random.Range(0, 10);
			if (clothInfo.Index == 0)
			{
				if (random >= 6 && random <= 9)
				{
					spurPoints = ski.spurRoute01_01;
				}
				if (random == 0)
				{
					spurPoints = ski.spurRoute01_02;
				}
				if (random >= 2 && random <= 5)
				{
					spurPoints = ski.spurRoute01_03;
				}
				if (random == 1)
				{
					spurPoints = ski.spurRoute01_04;
				}
			}
			if (clothInfo.Index == 1)
			{
				if (random >= 6 && random <= 9)
				{
					spurPoints = ski.spurRoute02_01;
				}
				if (random >= 2 && random <= 5)
				{
					spurPoints = ski.spurRoute02_02;
				}
				if (random == 0)
				{
					spurPoints = ski.spurRoute02_03;
				}
				if (random == 1)
				{
					spurPoints = ski.spurRoute02_04;
				}
			}
			if (clothInfo.Index == 2)
			{
				if (random >= 6 && random <= 9)
				{
					spurPoints = ski.spurRoute03_01;
				}
				if (random >= 2 && random <= 5)
				{
					spurPoints = ski.spurRoute03_02;
				}
				if (random == 0)
				{
					spurPoints = ski.spurRoute03_03;
				}
				if (random == 1)
				{
					spurPoints = ski.spurRoute03_04;
				}
			}
			clothInfo.time = 10f;
			Vector3 jumpPosition = ski.RevisionTurn(spurPoints[0].Point) + basePosition;
			jumpPosition.z -= 5f;
			PlayJumpMotionAsync(jumpPosition);
			if (ski.IsTurned())
			{
				character.SetFront();
				character.SetLeft();
			}
			else
			{
				character.SetFront();
				character.SetRight();
			}
			yield return null;
			bool flag = false;
			int spurCount = 1;
			bool angerFlag = false;
			if (spurPoints[0].Anger)
			{
				angerFlag = true;
			}
			PlayAnimeAsync(CharaAnime.Glad, 1);
			yield return null;
			for (; spurCount < spurPoints.Length - 1; spurCount++)
			{
				if (spurPoints[spurCount].AnimeKind == CharaAnime.SkiTurnLeft || spurPoints[spurCount].AnimeKind == CharaAnime.SkiLeft)
				{
					if (ski.IsTurned())
					{
						character.SetRight();
					}
					else
					{
						character.SetLeft();
					}
				}
				if (spurPoints[spurCount].AnimeKind == CharaAnime.SkiTurnRight || spurPoints[spurCount].AnimeKind == CharaAnime.SkiRight)
				{
					if (ski.IsTurned())
					{
						character.SetLeft();
					}
					else
					{
						character.SetRight();
					}
				}
				PlayAnimeAndMoveAsync(spurPoints[spurCount].AnimeKind, ski.RevisionTurn(spurPoints[spurCount].Point) + basePosition, spurPoints[spurCount].TimeLength);
				if (spurPoints[spurCount].AnimeKind == CharaAnime.SkiTurnLeft || spurPoints[spurCount].AnimeKind == CharaAnime.SkiLeft)
				{
					if (ski.IsTurned())
					{
						character.SetRight();
					}
					else
					{
						character.SetLeft();
					}
				}
				if (spurPoints[spurCount].AnimeKind == CharaAnime.SkiTurnRight || spurPoints[spurCount].AnimeKind == CharaAnime.SkiRight)
				{
					if (ski.IsTurned())
					{
						character.SetLeft();
					}
					else
					{
						character.SetRight();
					}
				}
				if (spurPoints[spurCount].Loop)
				{
					PlayLoop(spurPoints[spurCount].AnimeKind);
				}
				yield return null;
			}
			if (!angerFlag)
			{
				PlayAnimeAsync(CharaAnime.Glad, Random.Range(1, 2));
				yield return null;
			}
			else
			{
				PlayAnimeAsync(CharaAnime.Angry, Random.Range(1, 2));
				yield return null;
			}
			if (RequestingAbort())
			{
				abort = true;
				break;
			}
			GotoRunningLinerNoNormalize(ski.RevisionTurn(spurPoints[spurPoints.Length - 1].Point) + basePosition);
			yield return null;
			if (Random.Range(0, 10) >= 7)
			{
				abort = (RequestingAbort() ? true : false);
				break;
			}
			GotoRunningLinerNoNormalize(ski.RevisionTurn(ski.entryPoints[0]) + basePosition);
			yield return null;
		}
		if (!abort)
		{
		}
	}
}
