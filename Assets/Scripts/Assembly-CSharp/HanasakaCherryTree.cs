using System;
using System.Collections;
using UnityEngine;

public class HanasakaCherryTree : DecopartsManager
{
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
	public int maxActionCount = 2;

	[SerializeField]
	public float m_ActionWaitTime = 2f;

	[SerializeField]
	public float m_RecoverWaitTime = 2f;

	[SerializeField]
	public float minWitherTime = 120f;

	[SerializeField]
	public float maxWitherTime = 600f;

	[SerializeField]
	public GameObject afterGameObject;

	[SerializeField]
	public GameObject afterGameObjectEffect;

	[SerializeField]
	public GameObject beforeGameObject;

	[SerializeField]
	public float callWhenWither = 0.3f;

	[SerializeField]
	public float m_DeltaTime;

	[SerializeField]
	public bool m_IsWither = true;

	[SerializeField]
	public OneShot m_OneShotEffetct;

	[SerializeField]
	public OneShot m_OneShotEffetctTurn;

	[SerializeField]
	public Vector3 m_OneShotPos;

	[SerializeField]
	public float m_OnShotTime;

	[SerializeField]
	public float m_EffectWaitTime;

	private float m_WitherTime;

	private bool m_IsBusy;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return m_IsBusy;
	}

	public override bool IsAllBusy()
	{
		return IsBusy();
	}

	public override bool IsPlayingAnimation()
	{
		if (IsBusy() || !m_IsWither)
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
		m_WitherTime = UnityEngine.Random.Range(minWitherTime, maxWitherTime);
	}

	protected override void Update()
	{
		base.Update();
		if (m_IsWither)
		{
			return;
		}
		m_DeltaTime += Time.deltaTime;
		if (m_DeltaTime > m_WitherTime)
		{
			m_DeltaTime = 0f;
			WitherTree();
			m_WitherTime = UnityEngine.Random.Range(minWitherTime, maxWitherTime);
			if (UnityEngine.Random.value < callWhenWither)
			{
				CatController.GotoFreeCatToDecoparts(objManager, false, 1);
			}
		}
	}

	public void Finish()
	{
		m_IsBusy = false;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = entryPoints[i];
			if (!((vector2 - vector).sqrMagnitude > 0.2f) && !m_IsBusy && m_IsWither)
			{
				m_IsBusy = true;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(vector2);
				routineParam.actionPoint = TransformPoint(actionPoints[i]);
				return CreateParam(CharacterState.Decoparts_HanasakaCherryTree, routineParam);
			}
		}
		return null;
	}

	private void WitherTree()
	{
		beforeGameObject.SetActive(true);
		afterGameObject.SetActive(true);
		afterGameObjectEffect.SetActive(false);
		beforeGameObject.GetComponent<Animation>().Play("HanasakaCherryTreeFadeIn");
		afterGameObject.GetComponent<Animation>().Play("HanasakaCherryTreeFadeOut");
		m_IsWither = true;
	}

	public void RecoverTree()
	{
		beforeGameObject.SetActive(true);
		afterGameObject.SetActive(true);
		afterGameObjectEffect.SetActive(true);
		beforeGameObject.GetComponent<Animation>().Play("HanasakaCherryTreeFadeOut");
		afterGameObject.GetComponent<Animation>().Play("HanasakaCherryTreeFadeIn");
		m_IsWither = false;
	}

	public void RequestEffect()
	{
		StartCoroutine(_RequestEffect());
	}

	public IEnumerator _RequestEffect()
	{
		yield return new WaitForSeconds(m_EffectWaitTime);
		OneShot particle = null;
		if (objManager.TurnFlag)
		{
			particle = UnityEngine.Object.Instantiate(m_OneShotEffetctTurn);
			particle.transform.parent = base.transform;
			particle.transform.localScale = Vector3.one;
			particle.transform.localPosition = new Vector3(m_OneShotPos.x * -1f, m_OneShotPos.y, m_OneShotPos.z);
		}
		else
		{
			particle = UnityEngine.Object.Instantiate(m_OneShotEffetct);
			particle.transform.parent = base.transform;
			particle.transform.localScale = Vector3.one;
			particle.transform.localPosition = new Vector3(m_OneShotPos.x, m_OneShotPos.y, m_OneShotPos.z);
		}
		OneShot oneshot = particle.GetComponent<OneShot>();
		if (oneshot != null)
		{
			oneshot.SetOneShot(m_OnShotTime);
		}
	}

	public override void TapAction()
	{
		if (!m_IsWither)
		{
			WitherTree();
		}
	}
}
