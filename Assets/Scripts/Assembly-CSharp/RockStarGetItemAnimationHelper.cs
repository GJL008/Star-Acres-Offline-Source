using UnityEngine;

public class RockStarGetItemAnimationHelper : MonoBehaviour
{
	private RockManager m_RockStar;

	private void Start()
	{
		m_RockStar = base.transform.parent.GetComponent<RockManager>();
	}

	private void Update()
	{
	}

	private void NormalAnimation()
	{
		GetComponent<Animation>().Play("RockStar" + base.name);
	}

	private void AddItemEffect()
	{
		if (m_RockStar != null)
		{
			Transform transform = null;
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			transform = ((itemList.Param[(int)m_RockStar.m_RockStarItem].ShopType != ShopType.DECORATION && itemList.Param[(int)m_RockStar.m_RockStarItem].ShopType != ShopType.NONSEASON && itemList.Param[(int)m_RockStar.m_RockStarItem].ShopType != ShopType.SEASON) ? UIController.sInstance.m_ShutterIcon : UIController.sInstance.m_ShopIcon.transform);
			GameObject gameObject = Object.Instantiate(m_RockStar.m_GetUIItem);
			gameObject.transform.parent = transform;
			Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(m_RockStar.m_LocalItem.transform.position);
			gameObject.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
			gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, 1f);
			gameObject.GetComponent<UIGetItemAnimation>().SetItemSprite(m_RockStar.m_RockStarItem);
			m_RockStar.m_LocalItem.gameObject.SetActive(false);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}
}
