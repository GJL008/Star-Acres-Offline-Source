using UnityEngine;

public class TrashBoxManager : MonoBehaviour
{
	private enum OpenState
	{
		NONE = -1,
		OPEN = 0
	}

	public Transform m_TrashFuta;

	public GameObject m_UseItemUISprite;

	private bool m_EnterFlag;

	private OpenState m_OpenState;

	private Vector3 m_FutaDefaultPos = new Vector3(0f, 55f, -1f);

	private Vector3 m_FutaOpenPos = new Vector3(60f, 18f, -1f);

	private Vector3 m_FutaDefaultRotate = Vector3.zero;

	private Vector3 m_FutaOpenRotate = new Vector3(0f, 0f, -120f);

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null)
		{
			ShutterItemHitCheck component = other.GetComponent<ShutterItemHitCheck>();
			if (component != null && component.m_Item != ItemList.NONE)
			{
				OpenUI();
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null)
		{
			ShutterItemHitCheck component = other.GetComponent<ShutterItemHitCheck>();
			if (component != null && component.m_Item != ItemList.NONE)
			{
				CloseUI();
			}
		}
	}

	public void OpenUI()
	{
		m_EnterFlag = true;
		m_TrashFuta.localPosition = m_FutaOpenPos;
		m_TrashFuta.localEulerAngles = m_FutaOpenRotate;
	}

	public void CloseUI()
	{
		m_EnterFlag = false;
		m_TrashFuta.localPosition = m_FutaDefaultPos;
		m_TrashFuta.localEulerAngles = m_FutaDefaultRotate;
	}

	public void DeleteItem(ItemList item, int count = 1)
	{
		if (m_EnterFlag)
		{
			CreateUseItems(base.transform, item);
			PlayerController.AddItemCount(item, -count);
		}
	}

	private void CreateUseItems(Transform hitObj, ItemList itemName)
	{
		GameObject gameObject = Object.Instantiate(m_UseItemUISprite);
		exSprite component = gameObject.GetComponent<exSprite>();
		gameObject.transform.parent = hitObj;
		SpriteUtility.SetItemSprite(component, itemName);
		component.scale = new Vector2(1.5f, 1.5f);
	}
}
