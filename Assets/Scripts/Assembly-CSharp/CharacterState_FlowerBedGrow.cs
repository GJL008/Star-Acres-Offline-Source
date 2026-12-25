using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_FlowerBedGrow : CharacterStateBase
{
	private ItemList m_TargetItem;

	private FlowerBedManager m_CurrentTargetField;

	private HashSet<FlowerBedManager> m_FieldSet;

	private static readonly Vector2Int[] moveOffset = new Vector2Int[2]
	{
		new Vector2Int(0, 0),
		new Vector2Int(1, 1)
	};

	public CharacterState_FlowerBedGrow(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.FlowerBedGrow, CharacterStateType.Work)
	{
		RegisterInterrupt(_IsCompleted, base.GladAndQuitRoutine);
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		m_TargetItem = (ItemList)(int)param;
		m_CurrentTargetField = null;
		m_FieldSet = FlowerBedManager.GetGrowingField(m_TargetItem);
		List<FlowerBedManager> nonWateredField = new List<FlowerBedManager>(m_FieldSet);
		if (resumed)
		{
			if (m_FieldSet.Count > 0)
			{
				FlowerBedManager[] fields = new FlowerBedManager[m_FieldSet.Count];
				m_FieldSet.CopyTo(fields);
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
			m_CurrentTargetField = null;
			float nearFieldDistance = float.MaxValue;
			Vector3 pos2 = GetPosition();
			int nearFieldIndex = -1;
			for (int j = 0; j < nonWateredField.Count; j++)
			{
				FlowerBedManager field = nonWateredField[j];
				if (field.m_GrowState != FlowerBedManager.GrowState.GROWING)
				{
					nonWateredField.RemoveAt(j--);
					continue;
				}
				float distance = Mathf.Min((pos2 + new Vector3(-2f, 1f) - field.transform.localPosition).sqrMagnitude, (pos2 + new Vector3(2f, 1f) - field.transform.localPosition).sqrMagnitude);
				if (!(nearFieldDistance <= distance))
				{
					nearFieldIndex = j;
					nearFieldDistance = distance;
					m_CurrentTargetField = field;
				}
			}
			if (nearFieldIndex >= 0)
			{
				nonWateredField.RemoveAt(nearFieldIndex);
			}
			if (m_CurrentTargetField == null)
			{
				if (m_FieldSet.Count == 0)
				{
					break;
				}
				nonWateredField.Clear();
				nonWateredField.AddRange(m_FieldSet);
				continue;
			}
			ObjectManager objManager = m_CurrentTargetField.GetComponent<ObjectManager>();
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
			if (m_CurrentTargetField.m_GrowState == FlowerBedManager.GrowState.GROWING)
			{
				RunAsyncAndBlockedResume(Watering(m_CurrentTargetField));
				yield return null;
			}
			UnregisterMoveTarget();
			if (m_CurrentTargetField.m_GrowState == FlowerBedManager.GrowState.GROWING && m_FieldSet.Count == 1)
			{
				Vector3 basePosition = m_CurrentTargetField.transform.localPosition;
				Vector3 up = basePosition + new Vector3(0f, 2f);
				Vector3 opposite = ((!(basePosition.x < GetPosition().x)) ? new Vector3(2f, 1f) : new Vector3(-2f, 1f));
				GotoWalkLiner(new Vector3[2]
				{
					up,
					basePosition + opposite
				});
				yield return null;
				RunAsyncAndBlockedResume(Watering(m_CurrentTargetField));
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
		return m_FieldSet != null && m_FieldSet.Count <= 0;
	}
}
