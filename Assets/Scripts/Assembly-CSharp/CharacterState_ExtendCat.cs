using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_ExtendCat : CharacterStateBase
{
	public new class Param
	{
		public ExtendFieldManager extendFieldManager;

		public List<int> walkPointList;

		public Vector3? turnPoint;

		public int extendCharacterId;

		public int signboardId;

		public int fieldId;
	}

	private Param param;

	private bool setPosition;

	public CharacterState_ExtendCat(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.ExtendCat, CharacterStateType.Free)
	{
		RegisterInterrupt(_IsQuit, _GoBack);
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		param = (Param)param_;
		SetPosition(CharacterStateBase.NormalizePosition(GetPosition()));
		int signboardId = param.signboardId;
		int fieldId = param.fieldId;
		Vector3[] path = new Vector3[0];
		if (signboardId == 0 || signboardId == 1)
		{
			path = new Vector3[2]
			{
				param.turnPoint.Value,
				MapController.GetPositionByMapID(param.walkPointList[param.walkPointList.Count - 1 - param.extendCharacterId * 2]) - new Vector3(2f, 1f, 0f)
			};
		}
		else if (signboardId == 2 || signboardId == 3)
		{
			path = new Vector3[4]
			{
				CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
				CharacterStateBase.GetPositionByMapId(465) + new Vector3(-0.5f, -0.25f, -0.25f),
				param.turnPoint.Value,
				MapController.GetPositionByMapID(param.walkPointList[param.walkPointList.Count - 1 - param.extendCharacterId * 2])
			};
		}
		else if (signboardId == 5 || signboardId == 6)
		{
			path = new Vector3[5]
			{
				CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
				CharacterStateBase.GetPositionByMapId(885),
				CharacterStateBase.GetPositionByMapId(974),
				param.turnPoint.Value,
				MapController.GetPositionByMapID(param.walkPointList[param.walkPointList.Count - 1 - param.extendCharacterId * 2])
			};
		}
		else if (signboardId == 4 && fieldId == 20)
		{
			switch (param.extendCharacterId)
			{
			case 0:
				path = new Vector3[3]
				{
					CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
					CharacterStateBase.GetPositionByMapId(375),
					CharacterStateBase.GetPositionByMapId(375) + new Vector3(0.8f, -0.2f, -0.5f)
				};
				break;
			case 1:
				path = new Vector3[3]
				{
					CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
					CharacterStateBase.GetPositionByMapId(375),
					CharacterStateBase.GetPositionByMapId(375) + new Vector3(-0.1f, 0.5f, 0.5f)
				};
				break;
			case 2:
				path = new Vector3[2]
				{
					CharacterStateBase.GetPositionByMapId(449) + new Vector3(1f, 0.5f, -0.5f),
					CharacterStateBase.GetPositionByMapId(465) + new Vector3(-1f, 0.5f, 0.5f)
				};
				break;
			case 3:
				path = new Vector3[2]
				{
					CharacterStateBase.GetPositionByMapId(449) + new Vector3(1f, 0.5f, -0.5f),
					CharacterStateBase.GetPositionByMapId(465) + new Vector3(1f, -0.5f, -0.5f)
				};
				break;
			}
		}
		else if (signboardId == 4 && fieldId == 21)
		{
			switch (param.extendCharacterId)
			{
			case 0:
				path = new Vector3[3]
				{
					CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
					CharacterStateBase.GetPositionByMapId(885),
					CharacterStateBase.GetPositionByMapId(885) + new Vector3(0.8f, -0.2f, -1f)
				};
				break;
			case 1:
				path = new Vector3[3]
				{
					CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
					CharacterStateBase.GetPositionByMapId(885),
					CharacterStateBase.GetPositionByMapId(885) + new Vector3(-0.5f, 1f, 1f)
				};
				break;
			case 2:
				path = new Vector3[3]
				{
					CharacterStateBase.GetPositionByMapId(959) + new Vector3(1f, 0.5f, -0.5f),
					CharacterStateBase.GetPositionByMapId(975),
					CharacterStateBase.GetPositionByMapId(945) + new Vector3(0.75f, 1f, -0.5f)
				};
				break;
			case 3:
				path = new Vector3[3]
				{
					CharacterStateBase.GetPositionByMapId(959) + new Vector3(1f, 0.5f, -0.5f),
					CharacterStateBase.GetPositionByMapId(975),
					CharacterStateBase.GetPositionByMapId(945) + new Vector3(-0.5f, 1.5f, -0.5f)
				};
				break;
			}
		}
		for (int i = 0; i < path.Length; i++)
		{
			path[i] = CharacterStateBase.NormalizePosition(path[i]);
		}
		if (!resumed)
		{
			GotoRunningLiner(path, false, false);
			yield return null;
		}
		else
		{
			SetPosition(path[path.Length - 1]);
			WaitAsync(Random.value);
			yield return null;
		}
		setPosition = true;
		while (true)
		{
			if (signboardId == 4 && fieldId == 20)
			{
				PlayAnimeAsync(CharaAnime.Hammer, Random.Range(5, 10));
				yield return null;
			}
			else if (signboardId == 4 && fieldId == 21)
			{
				Transform brokenStaircase = GameObject.Find("BackGround").transform.Find("BrokenStaircaseBase/BrokenStaircaseSprite");
				SetLookDirection(brokenStaircase.position);
				PlayAnimeAsync(CharaAnime.PickaxeNoSE, Random.Range(5, 15));
				yield return null;
			}
			else
			{
				PlayAnimeAsync(CharaAnime.Kuwa, Random.Range(5, 15));
				yield return null;
			}
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
		}
	}

	private bool _IsQuit()
	{
		if (param == null || param.extendFieldManager == null)
		{
			return false;
		}
		return setPosition && param.extendFieldManager.HasExtended(param.fieldId);
	}

	private IEnumerator _GoBack()
	{
		Vector3[] path = new Vector3[0];
		int signboardId = param.signboardId;
		int fieldId = param.fieldId;
		PlayAnimeAsync(CharaAnime.GladMute, 3);
		yield return null;
		switch (signboardId)
		{
		case 4:
			switch (fieldId)
			{
			case 20:
				switch (param.extendCharacterId)
				{
				case 0:
					path = new Vector3[3]
					{
						CharacterStateBase.GetPositionByMapId(375) + new Vector3(-1f, -0.5f, -0.5f),
						CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
						ExtendFieldManager.m_ExtendCharaCreatePoint
					};
					break;
				case 1:
					path = new Vector3[3]
					{
						CharacterStateBase.GetPositionByMapId(375) + new Vector3(1f, 0.5f, 0.5f),
						CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
						ExtendFieldManager.m_ExtendCharaCreatePoint
					};
					break;
				case 2:
					path = new Vector3[3]
					{
						CharacterStateBase.GetPositionByMapId(465) + new Vector3(0.5f, 0.25f, 0.25f),
						CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
						ExtendFieldManager.m_ExtendCharaCreatePoint
					};
					break;
				case 3:
					path = new Vector3[3]
					{
						CharacterStateBase.GetPositionByMapId(465) + new Vector3(-0.5f, -0.25f, -0.25f),
						CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
						ExtendFieldManager.m_ExtendCharaCreatePoint
					};
					break;
				}
				break;
			case 21:
				switch (param.extendCharacterId)
				{
				case 0:
					path = new Vector3[3]
					{
						CharacterStateBase.GetPositionByMapId(885),
						CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
						ExtendFieldManager.m_ExtendCharaCreatePoint
					};
					break;
				case 1:
					path = new Vector3[3]
					{
						CharacterStateBase.GetPositionByMapId(885),
						CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
						ExtendFieldManager.m_ExtendCharaCreatePoint
					};
					break;
				case 2:
					path = new Vector3[4]
					{
						CharacterStateBase.GetPositionByMapId(974),
						CharacterStateBase.GetPositionByMapId(885),
						CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
						ExtendFieldManager.m_ExtendCharaCreatePoint
					};
					break;
				case 3:
					path = new Vector3[4]
					{
						CharacterStateBase.GetPositionByMapId(974),
						CharacterStateBase.GetPositionByMapId(885),
						CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
						ExtendFieldManager.m_ExtendCharaCreatePoint
					};
					break;
				}
				break;
			}
			break;
		case 0:
		case 1:
			path = new Vector3[2]
			{
				param.turnPoint.Value,
				ExtendFieldManager.m_ExtendCharaCreatePoint
			};
			break;
		case 2:
		case 3:
			path = new Vector3[4]
			{
				param.turnPoint.Value,
				CharacterStateBase.GetPositionByMapId(465),
				CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
				ExtendFieldManager.m_ExtendCharaCreatePoint
			};
			break;
		case 5:
		case 6:
			path = new Vector3[5]
			{
				param.turnPoint.Value,
				CharacterStateBase.GetPositionByMapId(974),
				CharacterStateBase.GetPositionByMapId(885),
				CharacterStateBase.GetPositionByMapId(15) + new Vector3(-4f, -2f, -2f),
				ExtendFieldManager.m_ExtendCharaCreatePoint
			};
			break;
		}
		for (int i = 0; i < path.Length; i++)
		{
			path[i] = CharacterStateBase.NormalizePosition(path[i]);
		}
		GotoRunningLiner(path, false, false);
		yield return null;
		character.Destroy();
	}
}
