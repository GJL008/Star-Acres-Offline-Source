using UnityEngine;

public class UIExpFishingAnimation : MonoBehaviour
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

	private Fish m_targetFish;

	private int m_addExp;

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
			if (m_targetFish != null)
			{
				FishingController.sInstance.AddExpWithUpdateUI(m_targetFish.m_FishInfo.Exp);
			}
			else
			{
				FishingController.sInstance.AddExpWithUpdateUI(m_addExp);
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.ExperienceEnter);
			Transform transform = GameObject.Find("UI").transform.Find("UIFishingFight/FishingExp/FishIcon");
			transform.GetComponent<Animation>().Play("ExpStarShake");
		}
		else if (m_DeltaTime > 2f)
		{
			m_DeltaTime = 0f;
			DestroyThis();
		}
	}

	public void SetFish(Fish fish)
	{
		m_targetFish = fish;
	}

	public void SetAddExp(int exp)
	{
		m_addExp = exp;
	}

	private void DestroyThis()
	{
		Object.Destroy(base.gameObject);
	}
}
