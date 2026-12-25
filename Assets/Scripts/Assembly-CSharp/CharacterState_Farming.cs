using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Farming : CharacterStateBase
{
	private ItemList targetItem;

	private FieldManager currentTargetField;

	private HashSet<FieldManager> fieldSet;

	private static readonly Vector2Int[] moveOffset = new Vector2Int[2]
	{
		new Vector2Int(0, 0),
		new Vector2Int(1, 1)
	};

	public CharacterState_Farming(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Farming, CharacterStateType.Work)
	{
		RegisterInterrupt(_IsCompleted, base.GladAndQuitRoutine);
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		targetItem = (ItemList)(int)param;
		currentTargetField = null;
		fieldSet = FieldManager.GetGrowingField(targetItem);
		List<FieldManager> nonWateredField = new List<FieldManager>(fieldSet);
		if (resumed)
		{
			if (fieldSet.Count > 0)
			{
				FieldManager[] fields = new FieldManager[fieldSet.Count];
				fieldSet.CopyTo(fields);
				Vector3 pos = fields[Random.Range(0, fields.Length)].transform.localPosition;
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
			currentTargetField = null;
			float nearFieldDistance = float.MaxValue;
			Vector3 pos2 = GetPosition();
			int nearFieldIndex = -1;
			for (int j = 0; j < nonWateredField.Count; j++)
			{
				FieldManager field = nonWateredField[j];
				if (field.m_State != FieldManager.FieldState.GROWING)
				{
					nonWateredField.RemoveAt(j--);
					continue;
				}
				float distance = Mathf.Min((pos2 + new Vector3(-2f, 1f) - field.transform.localPosition).sqrMagnitude, (pos2 + new Vector3(2f, 1f) - field.transform.localPosition).sqrMagnitude);
				if (!(nearFieldDistance <= distance))
				{
					nearFieldIndex = j;
					nearFieldDistance = distance;
					currentTargetField = field;
				}
			}
			if (nearFieldIndex >= 0)
			{
				nonWateredField.RemoveAt(nearFieldIndex);
			}
			if (currentTargetField == null)
			{
				if (fieldSet.Count == 0)
				{
					break;
				}
				nonWateredField.Clear();
				nonWateredField.AddRange(fieldSet);
				continue;
			}
			ObjectManager objManager = currentTargetField.GetComponent<ObjectManager>();
			RegisterMoveTarget(objManager);
			if (nearFieldDistance > 100f)
			{
				GotoRunning(objManager, moveOffset);
			}
			else
			{
				GotoWalk(objManager, moveOffset);
			}
			yield return null;
			if (currentTargetField.m_State == FieldManager.FieldState.GROWING)
			{
				RunAsyncAndBlockedResume(Watering(currentTargetField));
				yield return null;
			}
			UnregisterMoveTarget();
			if (currentTargetField.m_State == FieldManager.FieldState.GROWING && fieldSet.Count == 1)
			{
				Vector3 basePosition = currentTargetField.transform.localPosition;
				Vector3 up = basePosition + new Vector3(0f, 2f);
				Vector3 opposite = ((!(basePosition.x < GetPosition().x)) ? new Vector3(2f, 1f) : new Vector3(-2f, 1f));
				GotoWalkLiner(new Vector3[2]
				{
					up,
					basePosition + opposite
				});
				yield return null;
				RunAsyncAndBlockedResume(Watering(currentTargetField));
				yield return null;
				opposite.x = 0f - opposite.x;
				GotoWalkLiner(new Vector3[2]
				{
					up,
					basePosition + opposite
				});
				yield return null;
			}
		}
	}

	private bool _IsCompleted()
	{
		return fieldSet != null && fieldSet.Count <= 0;
	}
}
