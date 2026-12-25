using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HydrangeaTemple : DecopartsManager
{
	public enum ActionType
	{
		IN_HOUSE = 0,
		IN_HOUSE_TO_DECK = 1,
		DECK = 2,
		END = 3
	}

	[Serializable]
	public class ActionRoute
	{
		public Vector3 entryPoint;

		public List<Vector3> actionPoint;

		public Vector3 exitPoint;
	}

	public class RoutineParam
	{
		public int entryIndex;

		public Vector3 entryPoint;

		public List<Vector3> actionPoint;

		public Vector3 exitPoint;

		public float runSpeed;
	}

	[SerializeField]
	private List<ActionRoute> actionRoute;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_HydrangeaTemple;

	[SerializeField]
	private GameObject m_RainLine;

	[SerializeField]
	private List<Transform> m_RainLinePoints;

	[SerializeField]
	private GameObject m_RainDrop;

	[SerializeField]
	private List<Transform> m_RainDropPoints;

	[SerializeField]
	private float m_RainDropInterval = 1.5f;

	[SerializeField]
	private float runSpeed = 0.7f;

	public float m_ActionTimeJumpStone = 1f;

	public GameObject m_closeDoor;

	public GameObject m_openDoor;

	public GameObject m_closeDeckDoor;

	public GameObject m_openDeckDoor;

	private List<bool> isEntry = new List<bool>();

	private int enteringCount;

	public override Vector3[] GetEntryPoints()
	{
		List<Vector3> list = new List<Vector3>();
		foreach (ActionRoute item in actionRoute)
		{
			list.Add(item.entryPoint);
		}
		return RevisionTurn(list.ToArray());
	}

	public override bool IsBusy()
	{
		return enteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		return enteringCount >= actionRoute.Count;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return isEntry[entryPointIndex];
	}

	public override bool IsPlayingAnimation()
	{
		return enteringCount >= 2;
	}

	public void Finish()
	{
		enteringCount = 0;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			isEntry[i] = false;
		}
		CloseDoor();
		CloseDeckDoor();
	}

	public void Finish(int index)
	{
		enteringCount--;
		isEntry[index] = false;
	}

	protected override void Awake()
	{
		base.Awake();
		enteringCount = 0;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			isEntry.Add(false);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (IsBusy())
		{
			StartCoroutine(CreateRainDrop());
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			if (isEntry[i])
			{
				continue;
			}
			Vector3 vector2 = GetEntryPoints()[i];
			List<Vector3> actionPoint = actionRoute[i].actionPoint;
			Vector3 exitPoint = actionRoute[i].exitPoint;
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				isEntry[i] = true;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryIndex = i;
				routineParam.entryPoint = vector2;
				List<Vector3> list = new List<Vector3>();
				for (int j = 0; j < actionPoint.Count; j++)
				{
					list.Add(RevisionTurn(actionPoint[j]));
				}
				routineParam.actionPoint = list;
				routineParam.exitPoint = RevisionTurn(exitPoint);
				routineParam.runSpeed = runSpeed;
				enteringCount++;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void OpenDoor()
	{
		m_closeDoor.SetActive(false);
		m_openDoor.SetActive(true);
	}

	public void CloseDoor()
	{
		m_closeDoor.SetActive(true);
		m_openDoor.SetActive(false);
	}

	public void OpenDeckDoor()
	{
		m_closeDeckDoor.SetActive(false);
		m_openDeckDoor.SetActive(true);
	}

	public void CloseDeckDoor()
	{
		m_closeDeckDoor.SetActive(true);
		m_openDeckDoor.SetActive(false);
	}

	public IEnumerator CreateRainDrop()
	{
		yield return new WaitForSeconds(m_RainDropInterval);
		int randomId = UnityEngine.Random.Range(0, m_RainDropPoints.Count);
		GameObject rainline = UnityEngine.Object.Instantiate(m_RainLine);
		rainline.transform.parent = base.transform;
		rainline.transform.localPosition = m_RainLinePoints[randomId].transform.localPosition;
		GameObject raindrop = UnityEngine.Object.Instantiate(m_RainDrop);
		raindrop.transform.parent = base.transform;
		raindrop.transform.localPosition = m_RainDropPoints[randomId].transform.localPosition;
		while (rainline != null)
		{
			yield return null;
		}
	}
}
