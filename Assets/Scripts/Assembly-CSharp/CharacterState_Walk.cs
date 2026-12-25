using System.Collections;
using UnityEngine;

public class CharacterState_Walk : CharacterStateBase
{
	private const int tryUseDecopartsFreq = 3;

	private int random = -1;

	private int beforeDirectionIndex = -1;

	public CharacterState_Walk(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Walk, CharacterStateType.Free)
	{
		CharacterState_Walk characterState_Walk = this;
		DefaultTapReaction = TapReactionContext.CreateImmediate(() =>
		{
			if (AccessoryUtil.IsNamePlateEnable())
			{
				if (!chara.IsNextStateWorking())
				{
					characterState_Walk.ChangeState(CharacterState.Focus);
				}
			}
			else
			{
				characterState_Walk.RunAsyncAndBlockedResume(characterState_Walk.WalkTapReaction());
			}
		});
		RegisterInterrupt(base.IsNotMovableLight, _JumpToSpaceRoutine);
		random = Random.Range(0, 3);
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		while (true)
		{
			character.Escaping = false;
			while (character.ForceTryUseDcopartsFrame > 0)
			{
				yield return null;
			}
			Vector3 currentPosition = GetPosition();
			int currentGrid = MapController.Position2NearMapId(currentPosition);
			Vector3 currentGridPosition = CharacterStateBase.GetPositionByMapId(currentGrid);
			if ((currentGridPosition - currentPosition).sqrMagnitude > 0.01f)
			{
				GotoWalkLiner(currentGridPosition);
				yield return null;
			}
			bool jump;
			int nextGrid = _GetRandomAdjustGrid(currentGrid, out jump);
			if (nextGrid == -1)
			{
				yield return null;
				continue;
			}
			Vector3 position = CharacterStateBase.GetPositionByMapId(nextGrid);
			if (!jump)
			{
				GotoWalkLiner(position);
			}
			else
			{
				Jump(position);
			}
			yield return null;
			int per = Random.Range(0, 100);
			if (per < base.Param.TumbleInWalking)
			{
				if (_DoesPossibleTumble(nextGrid))
				{
					PlayAnimeAsync(CharaAnime.Tumble);
					yield return null;
					PlayAnimeAsync(CharaAnime.Wait);
					yield return null;
				}
			}
			else if (per < base.Param.TumbleInWalking + base.Param.SleepInWalking)
			{
				if (DoesPossiableSleep())
				{
					ChangeState(CharacterState.Sleep);
					yield return null;
				}
			}
			else if (per < base.Param.TumbleInWalking + base.Param.SleepInWalking + base.Param.WaitInWalking)
			{
				PlayAnimeAsync(CharaAnime.Wait, Random.Range(2, 10));
				yield return null;
			}
			else if (per < base.Param.TumbleInWalking + base.Param.SleepInWalking + base.Param.WaitInWalking + base.Param.AccessoryMotionInWalking && DoesPossiableAccessoryPose() && character.m_AccessoryManager.HasSpecialMotion())
			{
				ChangeState(CharacterState.AccessoryPose);
				yield return null;
			}
		}
	}

	private bool _DoesPossibleTumble(int grid)
	{
		float num = ((!Character.IsRight(character.Direction)) ? (-0.5f) : 0.5f);
		float num2 = ((!Character.IsFront(character.Direction)) ? 0.5f : (-0.5f));
		Vector3[] offsets = new Vector3[2]
		{
			new Vector3(num + num - num2, num2 + num, 0f),
			new Vector3(num + num + num2, num2 - num, 0f)
		};
		int[] uniqueGrid = MapController.GetUniqueGrid(GetPosition(), offsets);
		foreach (int num3 in uniqueGrid)
		{
			if (num3 >= 0)
			{
				MapGridController grid2 = MapController.m_MapGrid[num3];
				if (!MapController.IsThroughObject(grid2))
				{
					return false;
				}
			}
		}
		return true;
	}

	private IEnumerator _JumpToSpaceRoutine()
	{
		RunAsyncAndBlockedResume(JumpToSpaceRoutine());
		yield return null;
		beforeDirectionIndex = -1;
	}

	public override void Update()
	{
		if ((character.ForceTryUseDcopartsFrame > 0 || (Time.frameCount + random) % 3 == 0) && (character.ForceTryUseDcopartsFrame > 0 || animeManager.CurrentAnime == CharaAnime.Wait || CharacterAnimeManager.IsWalkAnime(animeManager.CurrentAnime)))
		{
			character.ForceTryUseDcopartsFrame--;
			TryUseDecoparts();
		}
	}

	private int _GetRandomAdjustGrid(int currentGrid, out bool outJump)
	{
		int[] directionGridIdOffset = CharacterStateBase.DirectionGridIdOffset4;
		int[] array = new int[directionGridIdOffset.Length];
		int num = 0;
		bool[] array2 = new bool[directionGridIdOffset.Length];
		for (int i = 0; i < directionGridIdOffset.Length; i++)
		{
			if (beforeDirectionIndex != CharacterStateBase.OppsiteDirectionIndex[i])
			{
				int next = currentGrid + directionGridIdOffset[i];
				bool jump;
				bool higtcost;
				if (MapController.IsMovable(currentGrid, next, out jump, out higtcost) && !higtcost)
				{
					array2[num] = jump;
					array[num] = i;
					num++;
				}
			}
		}
		if (num == 0)
		{
			outJump = false;
			return -1;
		}
		int num2 = Random.Range(0, num);
		beforeDirectionIndex = array[num2];
		outJump = array2[num2];
		return currentGrid + directionGridIdOffset[beforeDirectionIndex];
	}
}
