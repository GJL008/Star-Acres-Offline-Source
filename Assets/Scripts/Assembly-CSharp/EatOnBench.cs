using System;
using System.Collections;
using UnityEngine;

public class EatOnBench : DecopartsManager
{
	[Serializable]
	public class DangoObject
	{
		public GameObject dangoSample;

		public Animation dangoAnime;

		public GameObject[] Dangos;
	}

	public class RoutineParam
	{
		public int useMask;

		public int index;

		public Vector3 entryPoint;

		public Vector3 sitPoint;

		public float sitTime;

		public float sitStartTiming;

		public bool isEatMode;

		public float minSittingTime;

		public float maxSittingTime;
	}

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] sitPoints;

	[SerializeField]
	private int m_EatModePercent = 50;

	[SerializeField]
	private DangoObject[] m_DangoObjects;

	private int sits;

	[SerializeField]
	private float sitTime = 0.8f;

	[SerializeField]
	private float sitStartTimiing = 0.7f;

	[SerializeField]
	private float minSittingTime = 10f;

	[SerializeField]
	private float maxSittingTime = 20f;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return sits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << sitPoints.Length) - 1;
		return (sits & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (sits & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		sits = 0;
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((sits & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.sitStartTiming = sitStartTimiing;
				routineParam.sitTime = sitTime;
				routineParam.sitPoint = RevisionTurn(sitPoints[i]);
				routineParam.useMask = num;
				routineParam.minSittingTime = minSittingTime;
				routineParam.maxSittingTime = maxSittingTime;
				routineParam.index = i;
				routineParam.isEatMode = true;
				sits |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_EatOnBench, routineParam);
			}
		}
		return null;
	}

	public void PlayAnime(int index, int dangoIndex, CharaAnime anime)
	{
		m_DangoObjects[index].dangoSample.gameObject.SetActive(false);
		m_DangoObjects[index].dangoAnime.gameObject.SetActive(true);
		switch (anime)
		{
		case CharaAnime.EatBegin:
			if (objManager.TurnFlag)
			{
				m_DangoObjects[index].dangoAnime.Play("DangoBegin_r");
			}
			else
			{
				m_DangoObjects[index].dangoAnime.Play("DangoBegin");
			}
			StartCoroutine(_VanishDango(index, dangoIndex, 0.25f));
			break;
		case CharaAnime.EatMiddle:
			if (objManager.TurnFlag)
			{
				m_DangoObjects[index].dangoAnime.Play("DangoMiddle_r");
			}
			else
			{
				m_DangoObjects[index].dangoAnime.Play("DangoMiddle");
			}
			StartCoroutine(_VanishDango(index, dangoIndex, 0.25f));
			break;
		case CharaAnime.EatEnd:
			if (objManager.TurnFlag)
			{
				m_DangoObjects[index].dangoAnime.Play("DangoEnd_r");
			}
			else
			{
				m_DangoObjects[index].dangoAnime.Play("DangoEnd");
			}
			break;
		case CharaAnime.EatWait:
			if (objManager.TurnFlag)
			{
				m_DangoObjects[index].dangoAnime.Play("DangoWait_r");
			}
			else
			{
				m_DangoObjects[index].dangoAnime.Play("DangoWait");
			}
			break;
		}
	}

	public void AppearDango(int index)
	{
		StopAllCoroutines();
		m_DangoObjects[index].dangoAnime.Stop();
		m_DangoObjects[index].dangoSample.gameObject.SetActive(true);
		m_DangoObjects[index].dangoAnime.gameObject.SetActive(false);
		GameObject[] dangos = m_DangoObjects[index].Dangos;
		foreach (GameObject gameObject in dangos)
		{
			gameObject.SetActive(true);
		}
	}

	public void VanishDangoAll(int index)
	{
		m_DangoObjects[index].dangoAnime.gameObject.SetActive(false);
		m_DangoObjects[index].dangoSample.gameObject.SetActive(false);
	}

	private IEnumerator _VanishDango(int index, int dangoIndex, float sec)
	{
		yield return new WaitForSeconds(sec);
		m_DangoObjects[index].Dangos[dangoIndex].SetActive(false);
	}
}
