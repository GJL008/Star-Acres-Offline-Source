using UnityEngine;

public class OrderChildHitCheck : MonoBehaviour
{
	private enum ObjState
	{
		NONE = -1,
		NOITEM = 0
	}

	public ShopOrderDialog m_Dialog;

	public int m_OrderId;

	public ItemList m_Item;

	public bool m_IsTen;

	public GameObject m_UseItemUISprite;

	public bool m_IsClear;

	public float m_AnimationTimer;

	public Transform m_Kago;

	private float m_RandomValue;

	private ObjState m_ObjState;

	private exSprite m_ThisSprite;

	private Vector3 m_DefaultPosition;

	private Vector3 m_DefaultLocalPosition;

	private void Awake()
	{
		m_DefaultLocalPosition = base.transform.localPosition;
	}

	private void Start()
	{
		m_ThisSprite = GetComponent<exSprite>();
		m_RandomValue = Random.Range(0.5f, 1f);
		m_DefaultPosition = base.transform.position;
	}

	private void Update()
	{
		if (m_IsClear)
		{
			ClearAnimation();
		}
	}

	public void SetDefaultParam()
	{
		base.transform.localPosition = m_DefaultLocalPosition;
		m_IsClear = false;
	}

	private void ClearAnimation()
	{
		m_AnimationTimer += Time.deltaTime * m_RandomValue;
		base.transform.position = Vector3.Lerp(m_DefaultPosition, new Vector3(m_Kago.position.x, m_Kago.position.y + 40f, m_Kago.position.z + 3f), m_AnimationTimer);
		if (m_AnimationTimer >= 1f)
		{
			m_IsClear = false;
			m_AnimationTimer = 0f;
			base.transform.position = m_DefaultPosition;
			base.gameObject.SetActive(false);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.tag == "UIObject")
		{
			OrderUserItem component = other.GetComponent<OrderUserItem>();
			ItemList item = component.m_Item;
			if (item == m_Item && m_ThisSprite.color != Color.white && other.GetComponent<OrderUserItem>().DecrementCount((!m_IsTen) ? 1 : 10))
			{
				m_ThisSprite.color = Color.white;
				ShopOrderManager.sInstance.AddItem(m_OrderId, m_Item, (!m_IsTen) ? 1 : 10);
				CreateUseItems();
			}
		}
	}

	private void CreateUseItems()
	{
		GameObject gameObject = Object.Instantiate(m_UseItemUISprite);
		exSprite component = gameObject.GetComponent<exSprite>();
		gameObject.transform.parent = base.transform;
		SpriteUtility.SetItemSprite(component, m_Item);
		component.scale = new Vector2(1f, 1f);
		m_Dialog.m_UseItemObjList.Add(gameObject);
	}
}
