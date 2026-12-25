using UnityEngine;

public class UIGetCoinAnimation : MonoBehaviour
{
	private float m_DeltaTime;

	private float m_AddTime = 0.001f;

	private float m_AddTimeLimit;

	private Vector3 m_UICoinFirstPos;

	private Vector3 m_UICoinGoalPos;

	private bool m_DisableFlag;

	private float m_RandomX;

	private float m_RandomSpeed;

	public int m_AddMoneyCount;

	private void Start()
	{
		m_UICoinFirstPos = base.transform.localPosition;
		m_RandomX = Random.Range(-0.8f, 0f);
		m_UICoinGoalPos = new Vector3(m_RandomX, -2f, 0f);
		m_RandomSpeed = Random.Range(0.01f, 0.03f);
		m_AddTimeLimit = 0.02f;
	}

	private void Update()
	{
		CoinAnimation();
	}

	public void CoinAnimation()
	{
		if (m_DeltaTime > 0.1f)
		{
			m_AddTime *= 1.3f;
		}
		if (m_AddTime > m_AddTimeLimit)
		{
			m_AddTime = m_AddTimeLimit;
		}
		m_DeltaTime += Time.deltaTime * 1.2f + m_AddTime;
		base.transform.localPosition = Vector3.Slerp(m_UICoinFirstPos, m_UICoinGoalPos, m_DeltaTime);
		if (m_DeltaTime > 1f && !m_DisableFlag)
		{
			m_DisableFlag = true;
			GetComponent<exSprite>().color = Color.clear;
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			Transform transform = UIController.sInstance.m_CoinIcon.transform;
			transform.GetComponent<Animation>().Play("CoinShake");
			GameObject gameObject = transform.parent.Find("AddMoneyCounter").gameObject;
			gameObject.SetActive(true);
			gameObject.GetComponent<ShakeFontAnimation>().StartShakeAnimation(m_AddMoneyCount);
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
