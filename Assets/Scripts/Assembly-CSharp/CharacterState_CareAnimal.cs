using System.Collections;
using UnityEngine;

public class CharacterState_CareAnimal : CharacterStateBase
{
	private DomesticAnimalManager domestic;

	private ObjectManager objManager;

	public CharacterState_CareAnimal(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.CareAnimal, CharacterStateType.Work)
	{
		RegisterInterrupt(_IsCompleted, base.GladAndQuitRoutine);
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		GameObject obj = (GameObject)param;
		domestic = obj.GetComponent<DomesticAnimalManager>();
		objManager = obj.GetComponent<ObjectManager>();
		RegisterMoveTarget(objManager);
		int size = objManager.EdgeLength();
		while (true)
		{
			ResetObjectMoved();
			Vector3[] movePositions = new Vector3[size + size + size + size + (((ItemList)domestic.m_GrowItem == ItemList.HONEY) ? 1 : 5)];
			float bx = (float)(-size - size) + 2f;
			float ex = 0f - bx;
			float ty = size + size;
			for (int ix = 0; ix < movePositions.Length; ix++)
			{
				float t = (float)ix / (float)(movePositions.Length - 1);
				float x = Mathf.Lerp(bx, ex, t);
				float y = ty + ((!(t < 0.5f)) ? (x * -0.5f) : (x * 0.5f));
				movePositions[ix] = CharacterStateBase.NormalizePosition(x, y);
			}
			if (!resumed)
			{
				Vector3 p = movePositions[movePositions.Length - 1];
				GotoRunning(objManager, new Vector3[2]
				{
					p,
					Vector3.Scale(new Vector3(-1f, 1f, 1f), p)
				});
				yield return null;
			}
			Vector3 basePosition = CharacterStateBase.NormalizePosition(objManager.transform.localPosition);
			while (!IsObjectMoved())
			{
				if (!resumed)
				{
					Feed();
					yield return null;
				}
				Vector3 moveScale = ((!(GetPosition().x < objManager.transform.localPosition.x)) ? new Vector3(-1f, 1f, 1f) : new Vector3(1f, 1f, 1f));
				int moveOffsetIndex = 1;
				if (resumed)
				{
					moveOffsetIndex = Random.Range(1, movePositions.Length);
				}
				for (; moveOffsetIndex < movePositions.Length; moveOffsetIndex++)
				{
					Vector3 offset = Vector3.Scale(movePositions[moveOffsetIndex], moveScale);
					if (resumed)
					{
						SetPosition(basePosition + offset);
						resumed = false;
					}
					else
					{
						GotoWalkLiner(basePosition + offset);
						yield return null;
					}
					if (IsObjectMoved())
					{
						goto end_IL_05be;
					}
					if (Mathf.Abs(moveOffsetIndex - movePositions.Length / 2) <= 1)
					{
						continue;
					}
					float d = (float)(size + size) / (float)(size - 1);
					float r = 0.5f;
					if ((ItemList)domestic.m_GrowItem == ItemList.HONEY || !((Mathf.Abs(offset.x) + r) % d < r + r))
					{
						int per = Random.Range(0, 100);
						int count = ((per < base.Param.Feed1) ? 1 : ((per < base.Param.Feed1 + base.Param.Feed2) ? 2 : 0));
						for (int i = 0; i < count; i++)
						{
							Feed();
							yield return null;
						}
						if (Random.Range(0, 100) < base.Param.WipeAfterFeed)
						{
							PlayAnimeAsync(CharaAnime.FarmCare);
							yield return null;
						}
					}
				}
				continue;
				end_IL_05be:
				break;
			}
		}
	}

	private void Feed()
	{
		SetLookDirectionLR(objManager);
		if ((ItemList)domestic.m_GrowItem == ItemList.HONEY)
		{
			PlayAnimeAsync(CharaAnime.Watering);
		}
		else
		{
			PlayAnimeAsync(CharaAnime.Food);
		}
	}

	private bool _IsCompleted()
	{
		return domestic != null && domestic.AllAnimalStateChack();
	}
}
