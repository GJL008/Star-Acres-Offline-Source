using System;
using UnityEngine;

public class AnimalManager : MonoBehaviour
{
	public enum AnimalType
	{
		CHICKEN = 0,
		BEE = 1,
		COW = 2,
		PIG = 3
	}

	public enum AnimalState
	{
		NONE = -1,
		GROWING = 0,
		FINISH = 1
	}

	private const float MOVE_SPEED_MAX = 0.012f;

	private const float MOVE_SPEED_MIN = 0.005f;

	public AnimalState m_State;

	public AnimalType m_AnimalType;

	private int m_SpriteIndex;

	private bool m_GrowFlag;

	public Transform m_Parent;

	private float m_DeltaTime;

	public float m_FixedTime;

	private int m_GrowCount;

	private float m_CheckAnimationTime;

	private int m_LastAnimatedTime;

	private float m_StarAnimationTime;

	[EnumProperty("ItemList")]
	public ItemListProperty m_GrowItem;

	public LegacyParticleEmitter m_StarEmitter;

	private bool m_Outside;

	private GameObject m_GetItem;

	private int m_AnimalHitCount;

	private float m_LuckyExpRate = 0.1f;

	public GameObject[] m_ExpStarList;

	public float m_ParticleRate = 0.5f;

	public GameObject m_ReserveEffect;

	public BoxCollider m_ChildBoxCollider;

	private bool m_EmittionFlag;

	public GameObject m_PopUp;

	public int m_ProperId;

	private bool m_FirstActiveFlag;

	public long m_CareTime;

	private AnimalAction m_animalAction;

	public float GrowTime
	{
		get
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			return itemList.Param[(int)m_GrowItem].WaitTime;
		}
	}

	private void Awake()
	{
		m_animalAction = GetComponent<AnimalAction>();
	}

	private void Start()
	{
		if (m_FirstActiveFlag)
		{
			return;
		}
		DomesticAnimalManager component = m_Parent.GetComponent<DomesticAnimalManager>();
		if (!(component == null))
		{
			if (m_CareTime != 0L)
			{
				ItemListParam itemList = GameController.sInstance.m_ItemList;
				m_State = AnimalState.GROWING;
				m_GrowFlag = true;
			}
			else
			{
				m_State = AnimalState.NONE;
				m_GetItem = m_Parent.GetComponent<DomesticAnimalManager>().m_GetItem;
				SetStart();
			}
			m_animalAction.SetStart();
		}
	}

	private void Update()
	{
		if (!FriendIslandController.In() && m_GrowFlag)
		{
			Growth();
		}
		if (m_AnimalType != AnimalType.BEE && m_EmittionFlag)
		{
			EmitterTimer();
		}
	}

	public bool CheckType(string name)
	{
		switch (name)
		{
		default:
			if (m_State == AnimalState.NONE)
			{
				string text = "NONE";
				switch (name)
				{
				case "WHEAT":
					text = "EGG";
					if (m_AnimalType != AnimalType.CHICKEN)
					{
						return false;
					}
					break;
				case "ASTRAGALUS":
					text = "HONEY";
					if (m_AnimalType != AnimalType.BEE)
					{
						return false;
					}
					break;
				case "CORN":
					text = "MILK";
					if (m_AnimalType != AnimalType.COW)
					{
						return false;
					}
					break;
				case "CARROT":
					text = "PORK";
					if (m_AnimalType != AnimalType.PIG)
					{
						return false;
					}
					break;
				default:
					return true;
				}
				if (text == "NONE")
				{
					return false;
				}
				m_animalAction.Jump();
				ItemListParam itemList = GameController.sInstance.m_ItemList;
				m_State = AnimalState.GROWING;
				m_PopUp.SetActive(false);
				ItemList itemList2 = (ItemList)(int)Enum.Parse(typeof(ItemList), name);
				PlayerController.AddItemCount(itemList2, -1);
				UIController.SetAnimalItemCount(itemList2);
				m_CareTime = GameController.GetNowTime();
				m_GrowFlag = true;
				TutorialController.OnFeed(this);
			}
			return true;
		}
	}

	public bool CheckAnimal(string name)
	{
		string text = "NONE";
		switch (name)
		{
		case "WHEAT":
			text = "EGG";
			if (m_AnimalType != AnimalType.CHICKEN)
			{
				return false;
			}
			break;
		case "ASTRAGALUS":
			text = "HONEY";
			if (m_AnimalType != AnimalType.BEE)
			{
				return false;
			}
			break;
		case "CORN":
			text = "MILK";
			if (m_AnimalType != AnimalType.COW)
			{
				return false;
			}
			break;
		case "CARROT":
			text = "PORK";
			if (m_AnimalType != AnimalType.PIG)
			{
				return false;
			}
			break;
		}
		if (text == "NONE")
		{
			return false;
		}
		return true;
	}

	public void Growth()
	{
		m_DeltaTime = GameController.GetDiffTime(m_CareTime);
		m_FixedTime = GameController.GetDiffTime(m_CareTime);
		if (m_DeltaTime < 0f)
		{
			m_CareTime = GameController.GetNowTime();
		}
		if (m_DeltaTime > GrowTime)
		{
			m_DeltaTime = 0f;
			m_GrowFlag = false;
			m_State = AnimalState.FINISH;
			DomesticAnimalManager component = m_Parent != null ? m_Parent.GetComponent<DomesticAnimalManager>() : null;
			if (component != null)
			{
				component.SetCompletionItem();
			}
			UIController.NotifyTimerFinished();
			m_FixedTime = 0f;
			TutorialController.OnGrowth(this);
		}
	}

	public int GetRemainingTime()
	{
		int result = 0;
		if (m_State == AnimalState.GROWING)
		{
			result = (int)(GrowTime - m_FixedTime);
		}
		return result;
	}

	public void SkipTime()
	{
		if (m_GrowFlag)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			m_CareTime = GameController.GetNowTime() - (long)itemList.Param[(int)m_GrowItem].WaitTime * 10000000;
		}
	}

	public void SkipTimeAll()
	{
		Transform transform = null;
		switch (m_AnimalType)
		{
		case AnimalType.CHICKEN:
			transform = GameController.sInstance.m_ChickenCoopBox.transform;
			break;
		case AnimalType.BEE:
			transform = GameController.sInstance.m_ApiaryBox.transform;
			break;
		case AnimalType.COW:
			transform = GameController.sInstance.m_CowPastureBox.transform;
			break;
		case AnimalType.PIG:
			transform = GameController.sInstance.m_PigPenBox.transform;
			break;
		}
		foreach (Transform item in transform)
		{
			Transform transform3 = item.Find("GameObject");
			if (!(transform3 != null))
			{
				continue;
			}
			foreach (Transform item2 in transform3)
			{
				AnimalManager component = item2.GetComponent<AnimalManager>();
				if (component != null && component.m_AnimalType == m_AnimalType)
				{
					component.SkipTime();
				}
			}
		}
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby)
	{
		string facility = string.Empty;
		Transform transform = null;
		switch (m_AnimalType)
		{
		case AnimalType.CHICKEN:
			transform = GameController.sInstance.m_ChickenCoopBox.transform;
			facility = ItemList.CHICKENCOOP.ToString();
			break;
		case AnimalType.BEE:
			transform = GameController.sInstance.m_ApiaryBox.transform;
			facility = ItemList.APIARY.ToString();
			break;
		case AnimalType.COW:
			transform = GameController.sInstance.m_CowPastureBox.transform;
			facility = ItemList.COWPASTURE.ToString();
			break;
		case AnimalType.PIG:
			transform = GameController.sInstance.m_PigPenBox.transform;
			facility = ItemList.PIGPEN.ToString();
			break;
		}
		int num = 0;
		if (isSkipAll)
		{
			foreach (Transform item in transform)
			{
				Transform transform3 = item.Find("GameObject");
				if (!(transform3 != null))
				{
					continue;
				}
				foreach (Transform item2 in transform3)
				{
					AnimalManager component = item2.GetComponent<AnimalManager>();
					if (component != null && component.m_AnimalType == m_AnimalType)
					{
						int remainingTime = component.GetRemainingTime();
						if (remainingTime > 0)
						{
							num++;
						}
					}
				}
			}
		}
		else
		{
			num = 1;
		}
		string itemName = m_GrowItem.ToString();
		WebRequest.sInstance.sendSkiptimeActionLog(UseRubyType.skiptime_animal.ToString(), itemName, facility, num, useRuby);
	}

	public void ParticleAnimation()
	{
		m_CheckAnimationTime += Time.deltaTime;
		if ((int)m_CheckAnimationTime % 2 == 0 && m_LastAnimatedTime != (int)m_CheckAnimationTime)
		{
			m_LastAnimatedTime = (int)m_CheckAnimationTime;
			float value = UnityEngine.Random.value;
			if (value < m_ParticleRate)
			{
				m_EmittionFlag = true;
				m_StarEmitter.emit = true;
				m_StarEmitter.gameObject.SetActive(true);
			}
		}
	}

	public void EmitterTimer()
	{
		m_StarAnimationTime += Time.deltaTime;
		if (m_StarAnimationTime >= 3f && m_StarEmitter.emit)
		{
			m_StarEmitter.emit = false;
		}
		else if (m_StarAnimationTime >= 5f)
		{
			m_EmittionFlag = false;
			m_StarAnimationTime = 0f;
			m_StarEmitter.gameObject.SetActive(false);
		}
	}

	public void SetStart()
	{
	}

	public void CreateEffect()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_ReserveEffect);
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = new Vector3(0f, 1f, -5f);
	}

	public void FirstStartSet()
	{
		string value = "EGG";
		m_State = AnimalState.GROWING;
		m_GrowItem = (ItemList)(int)Enum.Parse(typeof(ItemList), value);
		m_CareTime = GameController.GetNowTime() - 600000000;
		m_GrowFlag = true;
		m_FirstActiveFlag = true;
	}
}
