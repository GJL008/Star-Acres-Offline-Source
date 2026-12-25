using System.Collections;
using UnityEngine;

public class FruitManager : MonoBehaviour
{
	[EnumProperty("ItemList")]
	public ItemListProperty m_GrowItem;

	public GameObject m_GetItem;

	public PearFunassyi m_PearFunassyiPrefab;

	private TreeManager tree;

	private void Start()
	{
		tree = base.transform.parent.GetComponent<TreeManager>();
	}

	private void Update()
	{
	}

	public void FruitCut()
	{
		if (PlayerController.AddItemCount(m_GrowItem, 1))
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			GameObject gameObject = Object.Instantiate(m_GetItem);
			gameObject.transform.parent = UIController.sInstance.m_ShutterIcon;
			Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(base.transform.position);
			gameObject.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
			gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, 1f);
			gameObject.GetComponent<UIGetItemAnimation>().SetItemSprite(m_GrowItem);
			Transform transform = base.transform.Find("ExpStar_0");
			if (transform != null)
			{
				transform.GetComponent<ExperienceStar>().m_GrowItem = m_GrowItem;
				transform.GetComponent<ExperienceStar>().SetUIStar();
				PlayerController.AddExperience(itemList.Param[(int)m_GrowItem].ExperiencePoint);
			}
			if (base.transform.GetComponent<exSprite>().textureName == "pear_fruit_hunassyi")
			{
				Pair<ItemList, int> pair = new Pair<ItemList, int>(ItemList.PEARFUNASSYI, 1);
				PlayerController.AddItemCount(pair.Key, pair.Value);
				PlayerController.AddItemCount(ItemList.PEARFUNASSYITOTAL, pair.Value);
				WebRequest.sInstance.sendGetEventCurrencyActionLog(EventController.FUNASSYI_PEAR_EVENT.eventId, pair.Value, EventCurrencyType.TREE);
				StartCoroutine(_AutoGetPearAnimation(pair));
				tree.m_EventFruitCount--;
			}
			GetComponent<BoxCollider>().enabled = false;
			base.gameObject.SetActive(false);
			TutorialController.OnFruitCut(m_GrowItem);
		}
	}

	private IEnumerator _AutoGetPearAnimation(Pair<ItemList, int> pear)
	{
		for (int index = 0; index < pear.Value; index++)
		{
			PearFunassyi obj = Object.Instantiate(m_PearFunassyiPrefab);
			if (Random.value > 0.9f)
			{
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi01);
			}
			else
			{
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi09);
			}
			obj.transform.parent = GameController.sInstance.m_DropEventItemBox.transform;
			obj.transform.position = base.transform.position;
			obj.transform.localScale = Vector3.one;
			obj.gameObject.SetActive(true);
			obj.SetItem(pear.Key, pear.Value);
			obj.StartToShutterAnimation(pear);
			yield return new WaitForSeconds(0.2f);
		}
		yield return null;
	}
}
