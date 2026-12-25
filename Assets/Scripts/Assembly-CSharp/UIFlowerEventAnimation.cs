using System;
using UnityEngine;

public class UIFlowerEventAnimation : MonoBehaviour
{
	[SerializeField]
	private LegacyParticleEmitter m_Spark1;

	[SerializeField]
	private LegacyParticleEmitter m_Spark2;

	[SerializeField]
	private Vector2 m_GoalScale = new Vector2(2f, 2f);

	private exSprite m_ThisSprite;

	private float m_DeltaTime;

	private float m_AddTime;

	private float m_AddTimeLimit;

	private Vector3 m_StartPos;

	private bool m_DisableFlag;

	private float m_RandomY;

	private Vector3 m_GoalPos;

	private Vector2 m_DefaultScale;

	private bool m_WaitAnimationFlag;

	private float m_AddTime_W;

	private ItemList m_Item;

	private Action<ItemList> m_OnFinish;

	public void RegisterCallback(ItemList item, Action<ItemList> onFinish)
	{
		m_Item = item;
		m_OnFinish = onFinish;
	}

	private void Start()
	{
		m_ThisSprite = GetComponent<exSprite>();
		m_StartPos = base.transform.localPosition;
		m_RandomY = UnityEngine.Random.Range(-0.1f, 0.1f);
		m_GoalPos = new Vector3(-1f, m_RandomY, 0f);
		m_AddTime = 0.001f;
		m_AddTimeLimit = 0.02f;
		m_WaitAnimationFlag = true;
		m_AddTime_W = 0.05f;
		if (m_Spark1 != null && PrefsAccessor.GetEasyDraw())
		{
			m_Spark1.emit = false;
			m_Spark2.emit = false;
		}
	}

	private void Update()
	{
		InAnimation();
	}

	private void WaitAnimation()
	{
		m_DeltaTime += m_AddTime_W;
		base.transform.localPosition = Vector3.Slerp(m_StartPos, new Vector3(m_StartPos.x - 20f, m_StartPos.y - 5f, m_StartPos.z), m_DeltaTime);
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
			m_WaitAnimationFlag = false;
			m_StartPos = base.transform.localPosition;
		}
	}

	private void InAnimation()
	{
		if (m_DeltaTime > 0.1f)
		{
			m_AddTime *= 1.3f;
		}
		if (m_AddTime > m_AddTimeLimit)
		{
			m_AddTime = m_AddTimeLimit;
		}
		m_DeltaTime += Time.deltaTime * 0.8f + m_AddTime;
		base.transform.localPosition = Vector3.Slerp(m_StartPos, m_GoalPos, m_DeltaTime);
		m_ThisSprite.scale = Vector2.Lerp(m_DefaultScale, m_GoalScale, m_DeltaTime);
		if (m_DeltaTime > 1f && !m_DisableFlag)
		{
			m_DisableFlag = true;
			GetComponent<exSprite>().color = Color.clear;
			string animation = "StrageIconShake";
			AnimationState animationState = base.transform.parent.GetComponent<Animation>()[animation];
			if (animationState != null)
			{
				base.transform.parent.GetComponent<Animation>().Play(animation);
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter);
		}
		else if (m_DeltaTime > 2f)
		{
			m_DeltaTime = 0f;
			if (m_OnFinish != null)
			{
				m_OnFinish(m_Item);
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
