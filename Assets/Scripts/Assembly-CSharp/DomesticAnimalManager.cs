using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DomesticAnimalManager : MonoBehaviour
{
	public enum AnimalType
	{
		CHICKEN = 0,
		BEE = 1,
		COW = 2,
		PIG = 3
	}

	public AnimalType m_AnimalType;

	public int m_DomesticAnimalId;

	public int m_DomesticAnimalProperId;

	public GameObject m_DomesticAnimal;

	public GameObject m_AnimalsObject;

	public GameObject m_GetItem;

	public int[] m_AnimalMax = new int[4] { 5, 6, 5, 5 };

	public int m_CurrentActiveAnimal;

	private int m_CompletionItemCount;

	[EnumProperty("ItemList")]
	public ItemListProperty m_GrowItem;

	public GameObject[] m_CompletionItem;

	private float m_LuckyExpRate = 0.1f;

	public GameObject[] m_ExpStarList;

	[SerializeField]
	private Vector2[] points;

	private bool[] alreadyPoint;

	public bool HasCompletionItem
	{
		get
		{
			return m_CompletionItemCount > 0;
		}
	}

	public void Awake()
	{
		alreadyPoint = new bool[points.Length];
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public bool CheckAnimalState()
	{
		foreach (Transform item in m_AnimalsObject.transform)
		{
			AnimalManager component = item.GetComponent<AnimalManager>();
			if (component != null && component.gameObject.activeSelf && component.m_State == AnimalManager.AnimalState.NONE)
			{
				return true;
			}
		}
		return false;
	}

	public bool ActiveAnimalAllGrowing()
	{
		int num = 0;
		int num2 = 0;
		foreach (Transform item in m_AnimalsObject.transform)
		{
			AnimalManager component = item.GetComponent<AnimalManager>();
			if (component != null && component.gameObject.activeSelf)
			{
				num++;
			}
			if (component != null && component.gameObject.activeSelf && component.m_State != AnimalManager.AnimalState.NONE)
			{
				num2++;
			}
		}
		if (num == num2)
		{
			return true;
		}
		return false;
	}

	public int GetActiveAnimalCount()
	{
		int num = 0;
		foreach (Transform item in m_AnimalsObject.transform)
		{
			if (item.gameObject.activeSelf)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsActiveAnimalFull()
	{
		return m_AnimalMax[(int)m_AnimalType] == GetActiveAnimalCount();
	}

	public int CheckCurrentNonActiveAnimal()
	{
		int num = 0;
		foreach (Transform item in m_AnimalsObject.transform)
		{
			if (!item.gameObject.activeSelf)
			{
				num++;
			}
		}
		return num;
	}

	public void ActivateAnimal()
	{
		foreach (Transform item in m_AnimalsObject.transform)
		{
			if (!item.gameObject.activeSelf)
			{
				item.gameObject.SetActive(true);
				AnimalManager component = item.GetComponent<AnimalManager>();
				if (component != null)
				{
					component.SetStart();
					component.CreateEffect();
				}
				break;
			}
		}
	}

	public bool AllAnimalStateChack()
	{
		int num = 0;
		foreach (Transform item in m_AnimalsObject.transform)
		{
			if (item.gameObject.activeSelf)
			{
				AnimalManager component = item.GetComponent<AnimalManager>();
				if (component != null && component.m_State == AnimalManager.AnimalState.GROWING)
				{
					num++;
				}
			}
		}
		if (num == 0)
		{
			return true;
		}
		return false;
	}

	public void SetCompletionItem()
	{
		m_CompletionItemCount++;
		SetCompletionItemIcon();
	}

	public void SetCompletionItemIcon()
	{
		for (int i = 0; i < m_CompletionItem.Length; i++)
		{
			m_CompletionItem[i].SetActive(false);
		}
		for (int j = 0; j < m_CompletionItemCount; j++)
		{
			m_CompletionItem[j].gameObject.SetActive(true);
		}
	}

	public void GetCompletionItem()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (!PlayerController.AddItemCount(m_GrowItem, 1))
		{
			return;
		}
		m_CompletionItemCount--;
		SetCompletionItemIcon();
		GameObject gameObject = Object.Instantiate(m_GetItem);
		gameObject.transform.parent = UIController.sInstance.m_ShutterIcon;
		Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(m_CompletionItem[0].transform.position);
		gameObject.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
		gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, 1f);
		gameObject.GetComponent<UIGetItemAnimation>().SetItemSprite(m_GrowItem);
		for (int i = 0; i < m_ExpStarList.Length; i++)
		{
			if (!m_ExpStarList[i].activeSelf)
			{
				m_ExpStarList[i].SetActive(true);
				m_ExpStarList[i].GetComponent<ExperienceStar>().m_GrowItem = m_GrowItem;
				PlayerController.AddExperience(itemList.Param[(int)m_GrowItem].ExperiencePoint);
				break;
			}
		}
		foreach (Transform item in m_AnimalsObject.transform)
		{
			AnimalManager component = item.GetComponent<AnimalManager>();
			if (component != null && component.m_State == AnimalManager.AnimalState.FINISH)
			{
				component.m_State = AnimalManager.AnimalState.NONE;
				component.m_CareTime = 0L;
				break;
			}
		}
		TutorialController.OnCompletionItem(m_GrowItem);
	}

	public int GetCompletionItemCount()
	{
		int num = 0;
		for (int i = 0; i < m_CompletionItem.Length; i++)
		{
			if (m_CompletionItem[i].gameObject.activeSelf)
			{
				num++;
			}
		}
		return num;
	}

	public int GetRemainingTime()
	{
		int result = 0;
		foreach (Transform item in m_AnimalsObject.transform)
		{
			AnimalManager component = item.GetComponent<AnimalManager>();
			if (component != null && component.gameObject.activeSelf)
			{
				result = component.GetRemainingTime();
			}
		}
		return result;
	}

	public void PopUpOpen()
	{
		foreach (Transform item in m_AnimalsObject.transform)
		{
			AnimalManager component = item.GetComponent<AnimalManager>();
			if (component != null && component.m_State == AnimalManager.AnimalState.NONE)
			{
				if (!component.m_PopUp.activeSelf)
				{
					StartCoroutine(PopUpClose());
				}
				component.m_PopUp.SetActive(true);
			}
		}
	}

	public IEnumerator PopUpClose()
	{
		yield return new WaitForSeconds(5f);
		foreach (Transform child in m_AnimalsObject.transform)
		{
			AnimalManager animalChild = child.GetComponent<AnimalManager>();
			if (animalChild != null)
			{
				animalChild.m_PopUp.SetActive(false);
			}
		}
	}

	public void FirstStartSet()
	{
		foreach (Transform item in m_AnimalsObject.transform)
		{
			AnimalManager component = item.GetComponent<AnimalManager>();
			if (component != null)
			{
				if (component.m_ProperId == 0)
				{
					component.gameObject.SetActive(true);
					component.FirstStartSet();
				}
				else if (component.m_ProperId == 1 || component.m_ProperId == 2)
				{
					component.gameObject.SetActive(true);
				}
			}
		}
	}

	public KeyValuePair<Vector3, int> GetMovePoint(int cur)
	{
		int num;
		do
		{
			num = Random.Range(0, points.Length);
		}
		while (alreadyPoint[num]);
		if (cur >= 0)
		{
			alreadyPoint[cur] = false;
		}
		alreadyPoint[num] = true;
		return new KeyValuePair<Vector3, int>(points[num], num);
	}

	public void ResetMovePoint(int i)
	{
		alreadyPoint[i] = false;
	}
}
