using System;
using UnityEngine;

public class SnowMan2 : DecopartsManager
{
	[Serializable]
	public class Route
	{
		public Vector3 sitStartPoint;

		public int sitPointIndex;
	}

	[Serializable]
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 actionPoint;
	}

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] actionPoints;

	[SerializeField]
	public int minActionCount = 2;

	[SerializeField]
	public int maxActionCount = 5;

	[SerializeField]
	public int minTermCount = 2;

	[SerializeField]
	public int maxTermCount = 5;

	[SerializeField]
	public float minMeltTime = 120f;

	[SerializeField]
	public float maxMeltTime = 600f;

	[SerializeField]
	public GameObject afterGameObject;

	[SerializeField]
	public GameObject beforeGameObject;

	[SerializeField]
	public float callWhenMelt = 0.3f;

	public float m_DeltaTime;

	private float m_MeltTime;

	public bool m_IsMelt = true;

	private bool busy;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return busy;
	}

	public override bool IsAllBusy()
	{
		return IsBusy();
	}

	public override bool IsPlayingAnimation()
	{
		if (IsBusy() || !m_IsMelt)
		{
			return true;
		}
		return false;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		m_MeltTime = UnityEngine.Random.Range(minMeltTime, maxMeltTime);
	}

	protected override void Update()
	{
		base.Update();
		if (m_IsMelt)
		{
			return;
		}
		m_DeltaTime += Time.deltaTime;
		if (m_DeltaTime > m_MeltTime)
		{
			SnowManMelt();
			m_DeltaTime = 0f;
			m_MeltTime = UnityEngine.Random.Range(minMeltTime, maxMeltTime);
			if (UnityEngine.Random.value < callWhenMelt)
			{
				CatController.GotoFreeCatToDecoparts(objManager, false, 1);
			}
		}
	}

	public void Finish()
	{
		busy = false;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = entryPoints[i];
			if (!((vector2 - vector).sqrMagnitude > 0.2f) && !busy && m_IsMelt)
			{
				busy = true;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(vector2);
				routineParam.actionPoint = TransformPoint(actionPoints[i]);
				return CreateParam(CharacterState.Decoparts_SnowMan2, routineParam);
			}
		}
		return null;
	}

	public void SnowManMelt()
	{
		beforeGameObject.SetActive(true);
		afterGameObject.SetActive(true);
		beforeGameObject.GetComponent<Animation>().Play("SnowMan2FadeOut");
		afterGameObject.GetComponent<Animation>().Play("SnowMan2FadeIn");
		m_IsMelt = true;
	}

	public void SnowManCreate()
	{
		beforeGameObject.SetActive(true);
		afterGameObject.SetActive(true);
		beforeGameObject.GetComponent<Animation>().Play("SnowMan2FadeIn");
		afterGameObject.GetComponent<Animation>().Play("SnowMan2FadeOut");
		m_IsMelt = false;
	}

	public override void TapAction()
	{
		if (!m_IsMelt)
		{
			SnowManMelt();
		}
	}
}
