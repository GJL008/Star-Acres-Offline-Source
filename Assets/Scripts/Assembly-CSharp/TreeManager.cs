using System.Collections.Generic;
using UnityEngine;

public class TreeManager : MonoBehaviour
{
	public enum TreeState
	{
		NONE = -1,
		Step1 = 0,
		Step2 = 1,
		Step3 = 2,
		FINISH = 3,
		WAIT = 4,
		DIE = 5
	}

	private static Color HALF_RIPENESS_COLOR = new Color(0.5f, 0.91f, 0.45f, 1f);

	public TreeState m_State;

	public int m_TreeId;

	public exSprite[] m_Fruits = new exSprite[8];

	private bool m_CountDownStartFlag;

	private float m_DeltaTime;

	public float m_GrowTime;

	public int m_HarvestCount;

	public int m_GrowCount;

	public float m_DivideGrowTime;

	public float m_FixedTime;

	private bool m_GrowFlag;

	[EnumProperty("ItemList")]
	public ItemListProperty m_GrowItem;

	public bool m_FruitTouchFlag;

	private int m_StartTextureIndex;

	public exSprite m_ThisSprite;

	public exSprite m_Root;

	public exSprite m_Shadow;

	public Texture2D m_FruitTexture;

	public Texture2D m_FlowerTexture;

	public Texture2D m_EventFruitTexture;

	public ObjectManager m_ThisObjectManager;

	public string m_Texture1Name;

	public string m_Texture2Name;

	public string m_Texture3Name;

	public string m_RootDieTextureName;

	public LegacyParticleEmitter m_StarEmitter;

	public float m_ParticleRate = 0.5f;

	private float m_CheckAnimationTime;

	private float m_LastAnimatedTime;

	private float m_StarAnimationTime;

	private bool m_EmittionFlag;

	public long m_PlantTime;

	public int[] m_RemainingFruits;

	public int m_EventFruitCount;

	public GameObject m_PearFunassyiPrefab;

	private float[] m_BigTreeShadowScale = new float[5] { 0.03f, 0.05f, 0.04f, 0.03f, 0.03f };

	private float[] m_SmallTreeShadowScale = new float[5] { 0.02f, 0.03f, 0.03f, 0.03f, 0.03f };

	private Vector3[] m_BigTreeShadowPosition = new Vector3[5]
	{
		new Vector3(0f, 0f, 0.02f),
		new Vector3(0f, -0.8f, 0.02f),
		new Vector3(0f, -0.4f, 0.02f),
		new Vector3(0f, 0f, 0.02f),
		new Vector3(0f, 0f, 0.02f)
	};

	private Vector3[] m_SmallTreeShadowPosition = new Vector3[5]
	{
		new Vector3(0f, 0.27f, 0.02f),
		new Vector3(0f, -0.1f, 0.02f),
		new Vector3(0f, 0f, 0.02f),
		new Vector3(0f, 0.27f, 0.02f),
		new Vector3(0f, 0.27f, 0.02f)
	};

	private static Dictionary<ItemList, HashSet<TreeManager>> item2growingTreeSet = new Dictionary<ItemList, HashSet<TreeManager>>();

	private void Start()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (m_PlantTime > 0)
		{
			m_GrowTime = itemList.Param[(int)m_GrowItem].WaitTime;
			if (m_HarvestCount == 0)
			{
				SetTreeLooksSmall();
			}
			else
			{
				SetTreeLooksBig();
			}
			m_GrowCount = 1;
			m_GrowFlag = true;
			return;
		}
		if (m_HarvestCount == 0 && m_PlantTime == 0L)
		{
			SetTreeLooksSmall();
			m_State = TreeState.WAIT;
			return;
		}
		if (m_HarvestCount == 3)
		{
			SetTreeLooksDie();
			m_State = TreeState.DIE;
			return;
		}
		SetTreeLooksBig();
		m_State = TreeState.WAIT;
		for (int i = 0; i < m_RemainingFruits.Length; i++)
		{
			if (m_RemainingFruits[i] == 1)
			{
				m_Fruits[i].gameObject.SetActive(true);
				m_State = TreeState.FINISH;
			}
		}
		SetTreeFruits();
	}

	private void Update()
	{
		if (m_GrowFlag)
		{
			Growth();
		}
		if (m_State == TreeState.FINISH)
		{
			Animate();
		}
		if (m_EmittionFlag)
		{
			EmitterTimer();
		}
	}

	public void Growth()
	{
		m_DeltaTime = GameController.GetDiffTime(m_PlantTime);
		m_FixedTime = GameController.GetDiffTime(m_PlantTime);
		if (m_DeltaTime < 0f)
		{
			m_PlantTime = GameController.GetNowTime();
		}
		if (m_HarvestCount == 0)
		{
			if (m_DeltaTime > m_GrowTime / 3f * (float)m_GrowCount)
			{
				m_GrowCount++;
				switch (m_GrowCount)
				{
				case 1:
					m_State = TreeState.Step1;
					break;
				case 2:
					m_State = TreeState.Step2;
					SetTreeLooksBig();
					break;
				case 3:
					m_State = TreeState.Step3;
					SetTreeFlower();
					break;
				case 4:
					SetTreeFruits();
					SetFinish();
					break;
				}
			}
		}
		else if (m_DeltaTime > m_GrowTime / 2f * (float)m_GrowCount)
		{
			m_GrowCount++;
			switch (m_GrowCount)
			{
			case 1:
				m_State = TreeState.Step2;
				SetTreeLooksBig();
				break;
			case 2:
				m_State = TreeState.Step3;
				SetTreeFlower();
				break;
			case 3:
				SetTreeFruits();
				SetFinish();
				break;
			}
		}
	}

	public void SkipTime()
	{
		if (m_GrowFlag)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			m_PlantTime = GameController.GetNowTime() - (long)itemList.Param[(int)m_GrowItem].WaitTime * 10000000;
			m_GrowTime = 0f;
			m_FixedTime = 0f;
		}
	}

	public void SkipTimeAll()
	{
		foreach (Transform item in GameController.sInstance.m_ValuableTreeBox.transform)
		{
			TreeManager component = item.GetComponent<TreeManager>();
			if (component != null && component.m_GrowItem.ToString() == m_GrowItem.ToString())
			{
				component.SkipTime();
			}
		}
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby)
	{
		int num = 0;
		if (isSkipAll)
		{
			foreach (Transform item in GameController.sInstance.m_ValuableTreeBox.transform)
			{
				TreeManager component = item.GetComponent<TreeManager>();
				if (component != null && m_GrowItem.ToString() == component.m_GrowItem.ToString())
				{
					int remainingTime = component.GetRemainingTime();
					if (remainingTime > 0)
					{
						num++;
					}
				}
			}
		}
		else
		{
			num = 1;
		}
		string itemName = m_GrowItem.ToString();
		string facility = string.Empty;
		switch (m_TreeId)
		{
		case 0:
			facility = ItemList.BANANATREE.ToString();
			break;
		case 1:
			facility = ItemList.APPLETREE.ToString();
			break;
		case 2:
			facility = ItemList.CACAOTREE.ToString();
			break;
		case 3:
			facility = ItemList.COCONUTTREE.ToString();
			break;
		case 4:
			facility = ItemList.PEARTREE.ToString();
			break;
		}
		WebRequest.sInstance.sendSkiptimeActionLog(UseRubyType.skiptime_fruit.ToString(), itemName, facility, num, useRuby);
	}

	public int GetRemainingTime()
	{
		if (m_State != TreeState.NONE && m_State != TreeState.WAIT && m_State != TreeState.DIE && m_State != TreeState.FINISH)
		{
			return (int)(m_GrowTime - m_FixedTime);
		}
		return 0;
	}

	public void SetGrowStart()
	{
		m_State = TreeState.Step1;
		m_GrowFlag = true;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_GrowTime = itemList.Param[(int)m_GrowItem].WaitTime;
		m_PlantTime = GameController.GetNowTime();
		m_RemainingFruits = new int[8];
		if (m_EventFruitTexture != null && EventController.IsFunassyiPearEventEnable())
		{
			Pair<ItemList, int> pair = FunassyiSettings.I.LotPearTreeBearPearFunassyi();
			m_EventFruitCount = pair.Value;
		}
		TutorialController.OnTreeGrowStart(this);
		_OnGrowStart();
	}

	public void SetFinish()
	{
		m_State = TreeState.FINISH;
		m_GrowFlag = false;
		m_FixedTime = 0f;
		m_DeltaTime = 0f;
		UIController.NotifyTimerFinished();
		m_PlantTime = -1L;
		for (int i = 0; i < m_RemainingFruits.Length; i++)
		{
			m_RemainingFruits[i] = 1;
		}
		_OnFinishedGrowth();
		TutorialController.OnGrowth(this);
	}

	public void SetWait()
	{
		m_State = TreeState.WAIT;
	}

	public void CheckFruit()
	{
		int num = 0;
		m_FruitTouchFlag = true;
		for (int i = 0; i < m_Fruits.Length; i++)
		{
			if (m_Fruits[i].gameObject.activeSelf)
			{
				num++;
				m_RemainingFruits[i] = 1;
			}
			else
			{
				m_RemainingFruits[i] = 0;
			}
		}
		if (num != 0)
		{
			return;
		}
		for (int j = 0; j < m_RemainingFruits.Length; j++)
		{
			m_RemainingFruits[j] = 0;
		}
		m_HarvestCount++;
		if (m_HarvestCount == 3)
		{
			SetTreeLooksDie();
			m_State = TreeState.DIE;
			return;
		}
		for (int k = 0; k < m_Fruits.Length; k++)
		{
			m_Fruits[k].gameObject.SetActive(false);
		}
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_GrowTime = itemList.Param[(int)m_GrowItem].WaitTime;
		m_State = TreeState.WAIT;
		m_PlantTime = 0L;
		m_GrowCount = 1;
	}

	public void Animate()
	{
		m_CheckAnimationTime += Time.deltaTime;
		if ((int)m_CheckAnimationTime % 2 == 0 && m_LastAnimatedTime != (float)(int)m_CheckAnimationTime)
		{
			m_LastAnimatedTime = (int)m_CheckAnimationTime;
			float value = Random.value;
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

	private void SetTreeLooksSmall()
	{
		m_Root.gameObject.SetActive(false);
		m_Shadow.scale = new Vector2(m_SmallTreeShadowScale[m_TreeId], m_SmallTreeShadowScale[m_TreeId]);
		m_Shadow.transform.localPosition = m_SmallTreeShadowPosition[m_TreeId];
		m_ThisSprite.SetSprite(m_ThisSprite.atlas, m_ThisSprite.atlas.GetIndexByName(m_Texture1Name));
		for (int i = 0; i < m_Fruits.Length; i++)
		{
			m_Fruits[i].gameObject.SetActive(false);
		}
	}

	private void SetTreeLooksBig()
	{
		m_Root.gameObject.SetActive(true);
		m_Shadow.scale = new Vector2(m_BigTreeShadowScale[m_TreeId], m_BigTreeShadowScale[m_TreeId]);
		m_Shadow.transform.localPosition = m_BigTreeShadowPosition[m_TreeId];
		m_ThisSprite.SetSprite(m_ThisSprite.atlas, m_ThisSprite.atlas.GetIndexByName(m_Texture2Name));
		for (int i = 0; i < m_Fruits.Length; i++)
		{
			m_Fruits[i].gameObject.SetActive(false);
		}
	}

	private void SetTreeLooksDie()
	{
		m_Root.gameObject.SetActive(true);
		m_Root.SetSprite(m_Root.atlas, m_Root.atlas.GetIndexByName(m_RootDieTextureName));
		m_ThisSprite.SetSprite(m_ThisSprite.atlas, m_ThisSprite.atlas.GetIndexByName(m_Texture3Name));
		m_Shadow.gameObject.SetActive(false);
		for (int i = 0; i < m_Fruits.Length; i++)
		{
			m_Fruits[i].gameObject.SetActive(false);
		}
	}

	private void SetTreeFlower()
	{
		for (int i = 0; i < m_Fruits.Length; i++)
		{
			m_Fruits[i].gameObject.SetActive(true);
			BoxCollider component = m_Fruits[i].GetComponent<BoxCollider>();
			if (component != null)
			{
				component.enabled = false;
			}
			if (base.name == ItemList.BANANATREE.ToString() || base.name == ItemList.COCONUTTREE.ToString())
			{
				m_Fruits[i].color = HALF_RIPENESS_COLOR;
				continue;
			}
			m_Fruits[i].color = Color.white;
			SpriteUtility.SetSpriteFromName(m_Fruits[i], m_FlowerTexture.name);
		}
	}

	private void SetTreeFruits()
	{
		int num = 0;
		for (int i = 0; i < m_Fruits.Length; i++)
		{
			BoxCollider component = m_Fruits[i].GetComponent<BoxCollider>();
			if (component != null)
			{
				component.enabled = true;
			}
			if (num < m_EventFruitCount && EventController.IsFunassyiPearEventEnable() && !FriendIslandController.In())
			{
				SpriteUtility.SetSpriteFromName(m_Fruits[i], m_EventFruitTexture.name);
				num++;
			}
			else
			{
				SpriteUtility.SetSpriteFromName(m_Fruits[i], m_FruitTexture.name);
			}
			m_Fruits[i].color = Color.white;
		}
	}

	public static void ResetStaticValues()
	{
		item2growingTreeSet.Clear();
	}

	private void _OnGrowStart()
	{
		_OnGrowStart(this);
	}

	private static void _RegisterTreeManager(TreeManager field)
	{
		ItemList key = field.m_GrowItem;
		HashSet<TreeManager> value;
		if (!item2growingTreeSet.TryGetValue(key, out value))
		{
			value = new HashSet<TreeManager>();
			item2growingTreeSet.Add(key, value);
		}
		value.Add(field);
	}

	private static void _OnGrowStart(TreeManager tree)
	{
		_RegisterTreeManager(tree);
		CatController.TreeGrow(tree.transform.localPosition, tree.m_GrowItem);
	}

	public static void ReloadTreeList()
	{
		HashSet<ItemList> hashSet = new HashSet<ItemList>();
		foreach (Transform item in GameController.sInstance.m_ValuableTreeBox.transform)
		{
			TreeManager component = item.GetComponent<TreeManager>();
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			if ((float)GameController.GetDiffTime(component.m_PlantTime) < itemList.Param[(int)component.m_GrowItem].WaitTime)
			{
				_RegisterTreeManager(component);
				hashSet.Add(component.m_GrowItem);
			}
		}
		foreach (ItemList item2 in hashSet)
		{
			CatController.ResumeTreeGrow(item2);
		}
	}

	private void _OnFinishedGrowth()
	{
		ItemList key = m_GrowItem;
		HashSet<TreeManager> value;
		if (item2growingTreeSet.TryGetValue(key, out value))
		{
			value.Remove(this);
		}
	}

	public static HashSet<TreeManager> GetGrowingTree(ItemList type)
	{
		HashSet<TreeManager> value;
		if (!item2growingTreeSet.TryGetValue(type, out value))
		{
			return null;
		}
		return value;
	}
}
