using UnityEngine;

public class OrderItemAddAnimation : MonoBehaviour
{
	public ItemList m_GrowItem;

	private float m_DeltaTime;

	private float m_AddTime;

	private float m_AddTimeLimit;

	private Vector3 m_UIItemFirstPos;

	public Vector3 m_UICropGoalPos;

	private bool m_DisableFlag;

	private float m_RandomY;

	private bool m_WaitAnimationFlag;

	private float m_AddTime_W;

	public static OrderItemAddAnimation Instantiate(OrderItemAddAnimation prefab, ItemList item)
	{
		OrderItemAddAnimation orderItemAddAnimation = Object.Instantiate(prefab);
		orderItemAddAnimation.GetComponent<ItemIconSprite>().SetSprite(item);
		return orderItemAddAnimation;
	}

	private void Start()
	{
		GetComponent<exSprite>().scale = new Vector2(2f, 2f);
		m_UIItemFirstPos = base.transform.localPosition;
		m_RandomY = Random.Range(100f, 200f);
		m_UICropGoalPos = new Vector3(0f, m_RandomY, 0f);
		m_AddTime = 0.001f;
		m_AddTimeLimit = 0.02f;
		m_WaitAnimationFlag = false;
		m_AddTime_W = 0.05f;
	}

	private void Update()
	{
		if (m_WaitAnimationFlag)
		{
			WaitAnimation();
		}
		else
		{
			ItemAnimation();
		}
	}

	public void WaitAnimation()
	{
		m_DeltaTime += m_AddTime_W;
		base.transform.localPosition = Vector3.Slerp(m_UIItemFirstPos, new Vector3(m_UIItemFirstPos.x - 20f, m_UIItemFirstPos.y - 5f, m_UIItemFirstPos.z), m_DeltaTime);
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
			m_WaitAnimationFlag = false;
			m_UIItemFirstPos = base.transform.localPosition;
		}
	}

	public void ItemAnimation()
	{
		if (m_DeltaTime > 0.1f)
		{
			m_AddTime *= 1.3f;
		}
		if (m_AddTime > m_AddTimeLimit)
		{
			m_AddTime = m_AddTimeLimit;
		}
		m_DeltaTime += Time.deltaTime + m_AddTime;
		base.transform.localPosition = Vector3.Slerp(new Vector3(m_UIItemFirstPos.x, m_UIItemFirstPos.y, m_UICropGoalPos.z), m_UICropGoalPos, m_DeltaTime);
		if (m_DeltaTime > 1f && !m_DisableFlag)
		{
			m_DisableFlag = true;
			GetComponent<exSprite>().color = Color.clear;
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BasketTap);
			m_DeltaTime = 0f;
			DestroyThis();
		}
	}

	private void DestroyThis()
	{
		Object.Destroy(base.gameObject);
	}
}
