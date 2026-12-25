using UnityEngine;

public class UIExpStarAnimation : MonoBehaviour
{
	private float m_DeltaTime;

	private float m_AddTime = 0.001f;

	private float m_AddTimeLimit;

	private Vector3 m_UIStarFirstPos;

	private Vector3 m_UIStarGoalPos;

	private bool m_DisableFlag;

	private float m_RandomX;

	public int m_AddExpPoint;

	public ItemList m_AddExpItem;

	public bool m_OrderFlag;

	public int m_OrderId;

	public string m_AddExpItemSpecial;

	public LegacyParticleEmitter m_Spark1;

	private void Start()
	{
		m_UIStarFirstPos = base.transform.localPosition;
		m_RandomX = Random.Range(-0.8f, 0f);
		m_UIStarGoalPos = new Vector3(m_RandomX, -2f, -5f);
		m_AddTimeLimit = 0.02f;
		if (m_Spark1 != null && PrefsAccessor.GetEasyDraw())
		{
			m_Spark1.emit = false;
		}
	}

	private void Update()
	{
		StarAnimation();
	}

	public void StarAnimation()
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
		base.transform.localPosition = Vector3.Slerp(m_UIStarFirstPos, m_UIStarGoalPos, m_DeltaTime);
		if (m_DeltaTime > 1f && !m_DisableFlag)
		{
			m_DisableFlag = true;
			GetComponent<exSprite>().color = Color.clear;
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			PlayerController.AddDummyExperience(m_AddExpPoint);
			UIController.SetExperience();
			Transform transform = UIController.sInstance.m_ExperienceGauge.transform.Find("Experience");
			transform.GetComponent<Animation>().Play("ExpStarShake");
		}
		else if (m_DeltaTime > 2f)
		{
			m_DeltaTime = 0f;
			DestroyThis();
		}
	}

	private void DestroyThis()
	{
		Object.Destroy(base.gameObject);
	}
}
