using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_TreeGrow : CharacterStateBase
{
	private ItemList targetItem;

	private TreeManager currentTargetTree;

	private HashSet<TreeManager> treeSet;

	private static readonly Vector3[] moveOffset = new Vector3[2]
	{
		new Vector3(1.2f, 1f, 1f),
		new Vector3(-1.2f, 1f, 1f)
	};

	public CharacterState_TreeGrow(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.TreeGrow, CharacterStateType.Work)
	{
		RegisterInterrupt(_IsCompleted, base.GladAndQuitRoutine);
	}

	private static bool _IsGrowingState(TreeManager tree)
	{
		TreeManager.TreeState state = tree.m_State;
		return TreeManager.TreeState.Step1 <= state && state <= TreeManager.TreeState.Step3;
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		targetItem = (ItemList)(int)param;
		currentTargetTree = null;
		treeSet = TreeManager.GetGrowingTree(targetItem);
		List<TreeManager> nonWateredTree = new List<TreeManager>(treeSet);
		if (resumed)
		{
			if (treeSet.Count > 0)
			{
				TreeManager[] Trees = new TreeManager[treeSet.Count];
				treeSet.CopyTo(Trees);
				Vector3 pos = Trees[Random.Range(0, Trees.Length)].transform.localPosition;
				float[] x = new float[4] { -1f, 1f, 1f, -1f };
				float[] y = new float[4] { 1.5f, 1.5f, 0.5f, 0.5f };
				int i = Random.Range(0, x.Length);
				SetNormalizePosition(pos + new Vector3(x[i], y[i], 0f));
			}
			else
			{
				SetPosition(CharacterStateBase.GetPositionByMapId(194));
			}
		}
		while (true)
		{
			currentTargetTree = null;
			float nearTreeDistance = float.MaxValue;
			Vector3 pos2 = GetPosition();
			int nearTreeIndex = -1;
			for (int j = 0; j < nonWateredTree.Count; j++)
			{
				TreeManager tree = nonWateredTree[j];
				if (!_IsGrowingState(tree))
				{
					nonWateredTree.RemoveAt(j--);
					continue;
				}
				float distance = Mathf.Min((pos2 + new Vector3(-1.2f, 1f) - tree.transform.localPosition).sqrMagnitude, (pos2 + new Vector3(1.2f, 1f) - tree.transform.localPosition).sqrMagnitude);
				if (!(nearTreeDistance <= distance))
				{
					nearTreeIndex = j;
					nearTreeDistance = distance;
					currentTargetTree = tree;
				}
			}
			if (nearTreeIndex >= 0)
			{
				nonWateredTree.RemoveAt(nearTreeIndex);
			}
			if (currentTargetTree == null)
			{
				if (treeSet.Count == 0)
				{
					break;
				}
				nonWateredTree.Clear();
				nonWateredTree.AddRange(treeSet);
				yield return null;
				continue;
			}
			ObjectManager objManager = currentTargetTree.GetComponent<ObjectManager>();
			RegisterMoveTarget(objManager);
			if (nearTreeDistance > 100f)
			{
				GotoRunning(objManager, moveOffset);
			}
			else
			{
				GotoWalk(objManager, moveOffset);
			}
			yield return null;
			if (_IsGrowingState(currentTargetTree))
			{
				RunAsyncAndBlockedResume(Watering(currentTargetTree));
				yield return null;
			}
			UnregisterMoveTarget();
			if (_IsGrowingState(currentTargetTree) && treeSet.Count == 1)
			{
				Vector3 offset = GetPosition() - currentTargetTree.transform.localPosition;
				offset.x = 0f - offset.x;
				Vector3 treePosition = currentTargetTree.transform.localPosition;
				GotoWalkLiner(new Vector3[2]
				{
					treePosition + new Vector3(0f, 1.6f, 1.6f),
					treePosition + offset
				});
				yield return null;
				RunAsyncAndBlockedResume(Watering(objManager));
				yield return null;
				offset.x = 0f - offset.x;
				GotoWalkLiner(new Vector3[2]
				{
					treePosition + new Vector3(0f, 0.4f, 0.4f),
					treePosition + offset
				});
				yield return null;
			}
		}
	}

	private bool _IsCompleted()
	{
		return treeSet != null && treeSet.Count <= 0;
	}
}
