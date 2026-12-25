using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CampFireDance : DecopartsManager
{
	public class RoutineParam
	{
		public int characterIndex;

		public Vector3 entryPoint;

		public int useMask;
	}

	[Serializable]
	public class CatSyncParams
	{
		public Vector3[] charaAnimeToPoints;

		public CharaAnime[] charaAnimes;

		public float[] charaAnimeTimes;
	}

	public class CatSynchronizer
	{
		public delegate void OnUpdate(bool isPlaying, CharaAnime anime, Vector3 position);

		private Vector3 TOP = new Vector3(0f, 4f, 2f);

		private Vector3 DOWN = new Vector3(0f, 0f, -2f);

		private Vector3 LEFT = new Vector3(-4f, 2f, 0f);

		private Vector3 RIGHT = new Vector3(4f, 2f, 0f);

		public float nowTime;

		public float endTime;

		public int actionIndex;

		public float ratio;

		public bool isTransacting;

		public DecopartsManager decopartsManager;

		public ObjectManager objectManager;

		public Vector3[] entryPoints;

		public CatSyncParams[] catSyncParams;

		public Dictionary<int, OnUpdate> callbacks;

		public CatSynchronizer(DecopartsManager decopartsManager, Vector3[] entryPoints, CatSyncParams[] catSyncParams)
		{
			this.decopartsManager = decopartsManager;
			objectManager = decopartsManager.gameObject.GetComponent<ObjectManager>();
			this.entryPoints = entryPoints;
			this.catSyncParams = catSyncParams;
			float[] charaAnimeTimes = catSyncParams[0].charaAnimeTimes;
			foreach (float num in charaAnimeTimes)
			{
				endTime += num;
			}
			callbacks = new Dictionary<int, OnUpdate>();
		}

		public void StartSynchronize()
		{
			if (!isTransacting)
			{
				isTransacting = true;
				nowTime = 0f;
				actionIndex = 0;
				ratio = 0f;
				decopartsManager.StopAllCoroutines();
				decopartsManager.StartCoroutine(_Routine());
			}
		}

		public void StopSynchronize()
		{
			isTransacting = false;
			nowTime = 0f;
			actionIndex = 0;
			ratio = 0f;
			decopartsManager.StopAllCoroutines();
		}

		public void RegistCallback(int characterIndex, OnUpdate callback)
		{
			if (!callbacks.ContainsKey(characterIndex))
			{
				callbacks.Add(characterIndex, callback);
			}
		}

		public void UnRegistCallback(int characterIndex)
		{
			if (callbacks.ContainsKey(characterIndex))
			{
				callbacks.Remove(characterIndex);
			}
			if (callbacks.Count == 0)
			{
				StopSynchronize();
			}
		}

		public Vector3[] GetRoute(int characterIndex)
		{
			Vector3 vector = entryPoints[characterIndex];
			if (objectManager.TurnFlag)
			{
				vector = new Vector3(vector.x * -1f, vector.y, vector.z);
			}
			Vector3 vector2 = TOP;
			Vector3 positionFromRatio = GetPositionFromRatio(characterIndex);
			float num = Vector3.Distance(positionFromRatio, TOP);
			if (num > Vector3.Distance(positionFromRatio, DOWN))
			{
				vector2 = DOWN;
				num = Vector3.Distance(positionFromRatio, DOWN);
			}
			if (num > Vector3.Distance(positionFromRatio, LEFT))
			{
				vector2 = LEFT;
				num = Vector3.Distance(positionFromRatio, LEFT);
			}
			if (num > Vector3.Distance(positionFromRatio, RIGHT))
			{
				vector2 = RIGHT;
				num = Vector3.Distance(positionFromRatio, RIGHT);
			}
			List<Vector3> list = new List<Vector3>();
			float num2 = Vector3.Dot(((Vector2)vector + new Vector2(0f, -2f)).normalized, ((Vector2)vector2 + new Vector2(0f, -2f)).normalized);
			if (num2 == -1f)
			{
				if (vector2 == TOP)
				{
					list.Add(LEFT);
				}
				else if (vector2 == DOWN)
				{
					list.Add(RIGHT);
				}
				else if (vector2 == LEFT)
				{
					list.Add(DOWN);
				}
				else if (vector2 == RIGHT)
				{
					list.Add(TOP);
				}
			}
			else if (num2 == 0f || num2 == 1f)
			{
				list.Add(vector2);
			}
			return list.ToArray();
		}

		public Vector3 GetPositionFromRatio(int characterIndex)
		{
			Vector3 zero = Vector3.zero;
			zero = ((actionIndex != catSyncParams[characterIndex].charaAnimeToPoints.Length - 1) ? Vector3.Lerp(catSyncParams[characterIndex].charaAnimeToPoints[actionIndex], catSyncParams[characterIndex].charaAnimeToPoints[actionIndex + 1], ratio) : Vector3.Lerp(catSyncParams[characterIndex].charaAnimeToPoints[actionIndex], catSyncParams[characterIndex].charaAnimeToPoints[actionIndex], ratio));
			if (objectManager.TurnFlag)
			{
				zero = new Vector3(zero.x * -1f, zero.y, zero.z);
			}
			return zero;
		}

		private IEnumerator _Routine()
		{
			while (nowTime < endTime)
			{
				float counter = 0f;
				actionIndex = 0;
				float[] charaAnimeTimes = catSyncParams[0].charaAnimeTimes;
				foreach (float stepTime in charaAnimeTimes)
				{
					counter += stepTime;
					if (nowTime < counter)
					{
						ratio = (nowTime - (counter - stepTime)) / catSyncParams[0].charaAnimeTimes[actionIndex];
						break;
					}
					actionIndex++;
				}
				foreach (int characterIndex in callbacks.Keys)
				{
					CharaAnime anime = catSyncParams[characterIndex].charaAnimes[actionIndex];
					callbacks[characterIndex](true, anime, GetPositionFromRatio(characterIndex));
				}
				nowTime += Time.deltaTime;
				yield return null;
			}
			foreach (int characterIndex2 in callbacks.Keys)
			{
				callbacks[characterIndex2](false, CharaAnime.None, Vector3.zero);
			}
			isTransacting = false;
			actionIndex = 0;
			ratio = 0f;
			yield return null;
		}
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	private int m_PlayingBit;

	[SerializeField]
	private CatSyncParams[] m_DanceParams;

	private CatSynchronizer m_CatSynchronizer;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_PlayingBit != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_EntryPoints.Length) - 1;
		return (m_PlayingBit & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_PlayingBit & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public override bool IsAnimationEnable()
	{
		return !IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		m_PlayingBit = 0;
		attractsWhenCall = 2;
	}

	public void Finish(int useMask)
	{
		m_PlayingBit &= ~useMask;
	}

	public void StartSynchronize()
	{
		if (m_CatSynchronizer == null)
		{
			m_CatSynchronizer = new CatSynchronizer(this, m_EntryPoints, m_DanceParams);
		}
		m_CatSynchronizer.StartSynchronize();
	}

	public void StopSynchronize()
	{
		if (m_CatSynchronizer == null)
		{
			m_CatSynchronizer = new CatSynchronizer(this, m_EntryPoints, m_DanceParams);
		}
		m_CatSynchronizer.StopSynchronize();
	}

	public void RegistSynchronize(int characterIndex, CatSynchronizer.OnUpdate onUpdate)
	{
		if (m_CatSynchronizer == null)
		{
			m_CatSynchronizer = new CatSynchronizer(this, m_EntryPoints, m_DanceParams);
		}
		m_CatSynchronizer.RegistCallback(characterIndex, onUpdate);
	}

	public void UnregistSynchronize(int characterIndex)
	{
		if (m_CatSynchronizer == null)
		{
			m_CatSynchronizer = new CatSynchronizer(this, m_EntryPoints, m_DanceParams);
		}
		m_CatSynchronizer.UnRegistCallback(characterIndex);
	}

	public Vector3[] GetRoute(int characterIndex)
	{
		if (m_CatSynchronizer == null)
		{
			m_CatSynchronizer = new CatSynchronizer(this, m_EntryPoints, m_DanceParams);
		}
		List<Vector3> list = new List<Vector3>();
		Vector3[] route = m_CatSynchronizer.GetRoute(characterIndex);
		foreach (Vector3 vector in route)
		{
			list.Add(base.transform.localPosition + vector);
		}
		return list.ToArray();
	}

	public Vector3 GetPositionFromRatio(int characterIndex)
	{
		if (m_CatSynchronizer == null)
		{
			m_CatSynchronizer = new CatSynchronizer(this, m_EntryPoints, m_DanceParams);
		}
		return base.transform.localPosition + m_CatSynchronizer.GetPositionFromRatio(characterIndex);
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			if (!IsBusyByEntryPoint(i))
			{
				Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					RoutineParam routineParam = new RoutineParam();
					routineParam.characterIndex = i;
					routineParam.entryPoint = vector2;
					routineParam.useMask = 1 << i;
					m_PlayingBit |= routineParam.useMask;
					return CreateParam(CharacterState.Decoparts_CampFireDance, routineParam);
				}
			}
		}
		return null;
	}
}
