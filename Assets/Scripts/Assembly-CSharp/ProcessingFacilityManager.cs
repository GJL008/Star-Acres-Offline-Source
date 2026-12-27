using System;
using System.Collections;
using System.Collections.Generic;
using DynamicAtlas;
using UnityEngine;

public class ProcessingFacilityManager : MonoBehaviour
{
	private class ItemMenuComparer : Comparer<ItemList>
	{
		public override int Compare(ItemList x, ItemList y)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			if (itemList.Param[(int)x].UnLockLevel == itemList.Param[(int)y].UnLockLevel)
			{
				return itemList.Param[(int)x].ObjectId - itemList.Param[(int)y].ObjectId;
			}
			return itemList.Param[(int)x].UnLockLevel - itemList.Param[(int)y].UnLockLevel;
		}
	}

	public exSprite m_ThisSprite;

	public int m_ProcessingFacilityId;

	public List<ItemList> m_ItemMenuList = new List<ItemList>();

	public List<float> m_WaitTimeList = new List<float>();

	private List<ItemList> m_WaitItemList = new List<ItemList>();

	public float m_DeltaTime;

	public float m_FixedTime;

	public float m_WaitTime;

	public exSprite[] m_CompletionItem = new exSprite[9];

	private const int CompletionCapacity = 9;

	private List<ItemList> m_CompletionItemList = new List<ItemList>();

	public GameObject m_GetItem;

	public string m_SpriteName;

	public List<GameObject> m_WorkObjects;

	public List<GameObject> m_WorkNonActiveObjects;

	public Character m_WaitingChara;

	public GameObject[] m_ExpStarList = new GameObject[9];

	private bool m_BuildingFlag;

	private bool m_BuildingCompletionFlag;

	public float m_BuildingFixedTime;

	public float m_BuildingDeltaTime;

	public float m_BuildingTime;

	public long m_BuildingStartTime;

	public GameObject m_BuildingCover;

	[NonSerialized]
	public BuildingCoverAnimationManager m_BuildingCoverAnimationManager;

	public List<Animation> m_AnimationObjects = new List<Animation>();

	private Vector3[] m_AnimationObjectsDefoultPosition;

	public exSpriteAnimation m_BaseAnimation;

	public exSpriteAnimation m_BaseAnimation2;

	public long m_CookingStartTime;

	public Vector3[] ExtendGoPath;

	public Transform m_RunStartPoint;

	public Transform m_RunFinishPoint;

	public Transform m_WorkPoint;

	private GameObject m_WorkSpriteChara;

	public Vector3 m_NewWorkPoint = Vector3.zero;

	private bool m_GoRunFlag;

	private bool m_GoJumpFlag;

	private bool m_BackRunFlag;

	private bool m_BackJumpFlag;

	private bool m_WalkFalg;

	private Vector3 m_FromPosition;

	private float m_Speed = 4f;

	private Vector3 m_MoveNormalized;

	private float m_Remain;

	private bool m_FrontFlag;

	private exSprite m_BuildingIcon;

	public CharaAnime[] m_workAnimes;

	public bool m_jump;

	public float m_JumpVecter = 1f;

	public Character.DIRECTION m_jumpDirection;

	public Character.DIRECTION m_workingDirection;

	public float m_jumpSpeed = 7.2f;

	public bool m_OpenDoor;

	[SerializeField]
	private GameObject[] activateWhenOpen;

	[SerializeField]
	private List<GameObject> m_CloseDoorObjects;

	[SerializeField]
	private List<GameObject> m_OpenDoorObjects;

	public bool IsBuilding
	{
		get
		{
			return m_BuildingFlag;
		}
	}

	public bool IsBaking
	{
		get
		{
			return m_WaitItemList.Count > 0;
		}
	}

	public bool HasCompletedItem
	{
		get
		{
			return m_CompletionItemList.Count > 0;
		}
	}

	public bool IsOpeningDoor
	{
		get
		{
			return m_OpenDoor;
		}
	}

	public int FacilityItemListId
	{
		get
		{
			GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(m_ProcessingFacilityId);
			return (int)getFacilityInfoInFacilityId.GetItemList();
		}
	}

	public Vector3 GoCatTarget
	{
		get
		{
			return _TurnPosition(m_RunStartPoint);
		}
	}

	private Vector3 _TurnPosition(Transform trans)
	{
		if (trans == null)
		{
			return Vector3.zero;
		}
		Vector3 vector = trans.localPosition;
		if (base.transform.localScale.x < 0f)
		{
			vector = Vector3.Scale(vector, new Vector3(-1f, 1f, 1f));
		}
		return vector;
	}

	private void Start()
	{
		if (m_BuildingCover != null)
		{
			Transform transform = m_BuildingCover.transform.Find("CoverLeft/Panel/BuildingIcon");
			if (transform != null)
			{
				m_BuildingIcon = transform.GetComponent<exSprite>();
			}
			if (m_BuildingCoverAnimationManager == null)
			{
				m_BuildingCoverAnimationManager = m_BuildingCover.GetComponent<BuildingCoverAnimationManager>();
			}
		}
	}

	public void StartSet()
	{
		// An interrupted UI restore used to mark a queued recipe as an unopened building.
		// A facility cannot legitimately accept a recipe before it is open.
		if (IsBaking || HasCompletedItem)
		{
			m_BuildingStartTime = 0L;
			m_BuildingFlag = false;
			m_BuildingCompletionFlag = false;
		}
		if (m_BuildingStartTime != 0L || GetBuildingCompletionFlag())
		{
			PurchaseSet();
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			ItemList itemList2 = ItemList.NONE;
			for (int i = 0; i < itemList.Param.Length; i++)
			{
				if (itemList.Param[i].ObjectName.ToString() == base.name)
				{
					itemList2 = itemList.Param[i].ObjectName;
				}
			}
			m_BuildingTime = itemList.Param[(int)itemList2].WaitTime;
			m_BuildingFlag = true;
			SetBuildingCover(true);
			if (!GetBuildingCompletionFlag())
			{
				CatController.ResumeBuild(base.gameObject);
			}
			return;
		}
		SetCompletionItemIcon();
		if (IsBaking)
		{
			foreach (Transform item in base.transform)
			{
				item.gameObject.SetActive(true);
			}
			m_ThisSprite.SetSprite(m_ThisSprite.atlas, m_ThisSprite.atlas.GetIndexByName(m_SpriteName));
			StopWorking();
			StopWorkingCat();
			RebuildQueue();
			LogCooking("restored", m_WaitItemList[0]);
			SetBuildingCover(false);
			Character waitingChara = CatController.ResumeFacility(base.gameObject);
			m_WaitingChara = waitingChara;
			StopRunAnimation();
			return;
		}
		m_CookingStartTime = 0L;
		foreach (Transform item2 in base.transform)
		{
			item2.gameObject.SetActive(true);
		}
		SpriteUtility.SetSpriteFromName(m_ThisSprite, m_SpriteName);
		StopWorking();
		StopWorkingCat();
		SetBuildingCover(false);
	}

	private void Update()
	{
		// Advance game state even when the popup is hidden, the old atlas
		// loader is idle, or a renderer hasn't been created yet.
		if (FriendIslandController.In()) return;
		if (IsBaking) ItemCountDown();
		if (m_BuildingFlag) BuildingCountDown();
		if (m_BuildingCover != null && m_BuildingCover.activeInHierarchy)
			UpdateDynamicSprite(m_BuildingIcon);
		DisableWorkSpriteChara();
		for (int i = 0; i < m_CompletionItemList.Count && i < m_CompletionItem.Length; ++i)
			UpdateDynamicSprite(m_CompletionItem[i]);
		if (m_GoRunFlag)
		{
			if (m_FrontFlag)
			{
				LoopRunFrontAnimation();
			}
			else
			{
				LoopRunBackAnimation();
			}
			float deltaTime = Time.deltaTime;
			float num = Mathf.Min(m_Remain, m_Speed * deltaTime);
			m_FromPosition += m_MoveNormalized * num;
			if (m_Remain <= 0f)
			{
				if (IsBaking)
				{
					StopRunAnimation();
				}
				else
				{
					FinishWorkingCat();
					m_GoRunFlag = false;
				}
			}
			m_Remain -= num;
		}
		if (!m_BackRunFlag)
		{
			return;
		}
		if (m_FrontFlag)
		{
			LoopWalkAnimation();
		}
		else
		{
			LoopBackWalkAnimation();
		}
		float deltaTime2 = Time.deltaTime;
		float num2 = Mathf.Min(m_Remain, m_Speed * deltaTime2);
		m_FromPosition += m_MoveNormalized * num2;
		if (m_Remain <= 0f)
		{
			if (!IsBaking)
			{
				FinishGoBack();
			}
			else
			{
				PlayWalkAnimation(m_WaitingChara);
				m_BackRunFlag = false;
			}
		}
		m_Remain -= num2;
	}

	public void OnTap()
	{
		if (CheckBuildingCompletionFlag())
		{
			CheckCompletion();
		}
		else if (GetCompletionItemCount() == 0)
		{
			SetFacilityUI();
		}
		else
		{
			GetCompletionItem();
		}
	}

	private void SetFacilityUI()
	{
		SetItemMenu();
		UIController.SetFacility(this);
		if (!PrefsAccessor.GetMovePancakeFinish())
		{
			GetFacilityInfoInItemList getFacilityInfoInItemList = new GetFacilityInfoInItemList(ItemList.PANCAKESHOP);
			if (m_ProcessingFacilityId == getFacilityInfoInItemList.GetFacilityId())
			{
				TutorialController.SpeechCallBack callback = (GameObject obj) =>
				{
					UnityEngine.Object.Destroy(obj);
				};
				TutorialController.sInstance.SetSpeech(TutorialController.sInstance.m_SpeechCat, callback, "SPEECH23", 0f, "PANCAKE", "PANCAKESHOP", string.Empty);
				PrefsAccessor.SetMovePancakeFinish(true);
			}
		}
		if (!PrefsAccessor.GetMoveBreadFinish())
		{
			GetFacilityInfoInItemList getFacilityInfoInItemList2 = new GetFacilityInfoInItemList(ItemList.BREADFACTORY);
			if (m_ProcessingFacilityId == getFacilityInfoInItemList2.GetFacilityId())
			{
				TutorialController.SpeechCallBack callback2 = (GameObject obj) =>
				{
					UnityEngine.Object.Destroy(obj);
				};
				TutorialController.sInstance.SetSpeech(TutorialController.sInstance.m_SpeechCat, callback2, "SPEECH24", 0f, "BREAD", "ANKOBREAD", "BREADFACTORY");
				PrefsAccessor.SetMoveBreadFinish(true);
			}
		}
		if (!PrefsAccessor.GetMovePancakeFinish())
		{
			GetFacilityInfoInItemList getFacilityInfoInItemList3 = new GetFacilityInfoInItemList(ItemList.SANDWICHFACTORY);
			if (m_ProcessingFacilityId == getFacilityInfoInItemList3.GetFacilityId())
			{
				TutorialController.SpeechCallBack callback3 = (GameObject obj) =>
				{
					UnityEngine.Object.Destroy(obj);
				};
				TutorialController.sInstance.SetSpeech(TutorialController.sInstance.m_SpeechCat, callback3, "SPEECH23", 0f, "SANDWICHES", "SANDWICHFACTORY", string.Empty);
				PrefsAccessor.SetMovePancakeFinish(true);
			}
		}
		if (!TutorialController.IsTutorialEnd("FishingLostBait"))
		{
			GetFacilityInfoInItemList getFacilityInfoInItemList4 = new GetFacilityInfoInItemList(ItemList.FISHBAITFACTORY);
			if (m_ProcessingFacilityId == getFacilityInfoInItemList4.GetFacilityId())
			{
				Tutorial_FishingLostBait.OnTapBaitFactory();
			}
		}
		GetFacilityInfoInItemList getFacilityInfoInItemList5 = new GetFacilityInfoInItemList(ItemList.FISHBAITFACTORY);
		if (m_ProcessingFacilityId == getFacilityInfoInItemList5.GetFacilityId())
		{
			Tutorial_FishingCreateBait.OnTapBaitFactory();
		}
		if (!TutorialController.IsTutorialEnd("LetsExplorer") && Tutorial_LetsExplorer.IsOnCloseJewelryStudioUI())
		{
			Tutorial_LetsExplorer.OnTapCreateScoop();
		}
	}

	public bool IsBaitFactory()
	{
		GetFacilityInfoInItemList getFacilityInfoInItemList = new GetFacilityInfoInItemList(ItemList.FISHBAITFACTORY);
		if (m_ProcessingFacilityId == getFacilityInfoInItemList.GetFacilityId())
		{
			return true;
		}
		return false;
	}

	public void SetItemMenu()
	{
		m_ItemMenuList = new List<ItemList>();
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (int value in Enum.GetValues(typeof(ItemList)))
		{
			if (value == -1 || (itemList.Param[value].FacilityId != m_ProcessingFacilityId && itemList.Param[value].NewFacilityId != m_ProcessingFacilityId) || !EL_Singleton<FunctionController>.GetInstance().IsFunctionUnlocked(itemList.Param[value].FunctionType))
			{
				continue;
			}
			m_ItemMenuList.Add((ItemList)value);
			if (itemList.Param[value].NewFacilityId == -1 || itemList.Param[value].NewFacilityId == m_ProcessingFacilityId)
			{
				continue;
			}
			GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(itemList.Param[value].NewFacilityId);
			string text = getFacilityInfoInFacilityId.GetName();
			foreach (Transform facilityTransform in GameController.GetFacilityTransforms())
			{
				if (facilityTransform.name == text)
				{
					ProcessingFacilityManager component = facilityTransform.GetComponent<ProcessingFacilityManager>();
					if (component != null && !component.GetBuildingFlag() && !component.GetBuildingCompletionFlag())
					{
						m_ItemMenuList.Remove((ItemList)value);
					}
				}
			}
		}
		m_ItemMenuList.Sort(new ItemMenuComparer());
	}

	private static void UpdateDynamicSprite(exSprite sprite)
	{
		if (!sprite || !sprite.isActiveAndEnabled || !sprite.IsDynamic || !sprite.IsLoadComplete()) return;
		if (DynamicSpriteManager.NotifyBlitComplete(sprite))
			sprite.GetComponent<Renderer>().enabled = true;
	}

	private float Duration(ItemList item)
	{
		var recipe = GameController.sInstance.m_ItemList.Param[(int)item];
		return recipe.NewFacilityId == m_ProcessingFacilityId && recipe.NewWaitTime > 0f
			? recipe.NewWaitTime : recipe.WaitTime;
	}

	private void RebuildQueue()
	{
		m_WaitTimeList.Clear();
		foreach (ItemList item in m_WaitItemList) m_WaitTimeList.Add(Duration(item));
		m_WaitTime = m_WaitTimeList[0];
		if (m_CookingStartTime <= 0L) m_CookingStartTime = GameController.GetNowTime();
	}

	private void LogCooking(string operation, ItemList item)
	{
		UnityEngine.Debug.Log("Offline cook " + operation + " " + name + " item=" + item
			+ " queued=" + m_WaitItemList.Count + " ready=" + m_CompletionItemList.Count
			+ " stock=" + PlayerController.GetItemCount(item) + " seconds=" + m_WaitTime);
	}

	public bool CanQueueNow()
	{
		return !IsBuilding && !m_BuildingCompletionFlag
			&& m_WaitItemList.Count < GetFacilityReservableCount()
			&& m_WaitItemList.Count + m_CompletionItemList.Count < CompletionCapacity;
	}

	public bool HasAvailableWorker()
	{
		if (CatController.IsAlreadyWorking(gameObject)) return true;
		// The free count can change before the returning cat rejoins the free box.
		return PlayerController.GetFreeCatCount() > 0
			&& CatController.GetNearFreeCat(transform.localPosition, 1).Length != 0;
	}

	public static Dictionary<ItemList, int> RecipeIngredients(ItemList item)
	{
		var recipe = GameController.sInstance.m_ItemList.Param[(int)item];
		if (recipe.AnyThingShopType == ShopType.FLOWER)
			return FlowerBedSettingsUtil.I.LoadLotFloristGoods(item);
		var ingredients = new Dictionary<ItemList, int>();
		AddIngredient(ingredients, recipe.Material_0, recipe.MaterialCount_0);
		AddIngredient(ingredients, recipe.Material_1, recipe.MaterialCount_1);
		AddIngredient(ingredients, recipe.Material_2, recipe.MaterialCount_2);
		AddIngredient(ingredients, recipe.Material_3, recipe.MaterialCount_3);
		return ingredients;
	}

	private static void AddIngredient(Dictionary<ItemList, int> ingredients, ItemList item, int count)
	{
		if (item == ItemList.NONE || count <= 0) return;
		int prev;
		ingredients.TryGetValue(item, out prev);
		ingredients[item] = prev + count;
	}

	public bool SetItem(int itemIndex)
	{
		if (!CanQueueNow() || itemIndex < 0 || itemIndex >= GameController.sInstance.m_ItemList.Param.Length) return false;
		var item = (ItemList)itemIndex;
		var recipe = GameController.sInstance.m_ItemList.Param[itemIndex];
		if (recipe.FacilityId != m_ProcessingFacilityId && recipe.NewFacilityId != m_ProcessingFacilityId)
			return false;
		if (recipe.AnyThingShopType != ShopType.NONE && recipe.AnyThingShopType != ShopType.FLOWER)
			return false;
		var ingredients = RecipeIngredients(item);
		foreach (var ingredient in ingredients)
			if (ingredient.Key != ItemList.NONE && PlayerController.GetItemCount(ingredient.Key) < ingredient.Value)
				return false;
		foreach (var ingredient in ingredients)
			if (ingredient.Key != ItemList.NONE && ingredient.Value > 0)
				PlayerController.AddItemCount(ingredient.Key, -ingredient.Value);

		// Keep both lists and the persisted start tick consistent before any
		// optional popup, sprite, cat animation or inventory refresh runs.
		if (!IsBaking)
		{
			m_CookingStartTime = GameController.GetNowTime();
			m_DeltaTime = m_FixedTime = 0f;
		}
		m_WaitItemList.Add(item);
		m_WaitTimeList.Add(Duration(item));
		m_WaitTime = m_WaitTimeList[0];
		AutoSave.SaveWhenNextFrame();
		LogCooking("queued", item);
		return true;
	}

	public List<ItemList> GetWaitItemList()
	{
		return m_WaitItemList;
	}

	public void AddWaitItemList(int framecount, ItemList item)
	{
		if (item != ItemList.NONE && m_WaitItemList.Count < CompletionCapacity)
		{
			m_WaitItemList.Insert(Mathf.Clamp(framecount, 0, m_WaitItemList.Count), item);
		}
	}

	public void ItemCountDown()
	{
		AdvanceQueue(false, false);
	}

	public void FinishQueueNow(bool all)
	{
		AdvanceQueue(true, all);
	}

	private void AdvanceQueue(bool instant, bool all)
	{
		if (!IsBaking) return;
		if (m_WaitTimeList.Count != m_WaitItemList.Count || m_CookingStartTime <= 0L)
			RebuildQueue();

		long now = GameController.GetNowTime();
		if (m_CookingStartTime > now) m_CookingStartTime = now;
		bool changed = false;
		while (IsBaking)
		{
			m_WaitTime = m_WaitTimeList[0];
			long duration = (long)Math.Round(m_WaitTime * (double)TimeSpan.TicksPerSecond);
			long elapsed = now - m_CookingStartTime;
			m_DeltaTime = m_FixedTime = Mathf.Min(m_WaitTime, elapsed / TimeSpan.TicksPerSecond);
			if ((!instant && elapsed < duration) || m_CompletionItemList.Count >= CompletionCapacity)
				break;
			var item = m_WaitItemList[0];
			m_CompletionItemList.Add(item);
			m_WaitItemList.RemoveAt(0);
			m_WaitTimeList.RemoveAt(0);
			// Natural completion carries elapsed time through the queue. A
			// paid skip must not shorten the next recipe without a second cost.
			m_CookingStartTime = !IsBaking ? 0L : instant ? now : m_CookingStartTime + duration;
			m_WaitTime = IsBaking ? m_WaitTimeList[0] : 0f;
			m_DeltaTime = m_FixedTime = 0f;
			changed = true;
			LogCooking("ready", item);
			if (instant && !all) break;
		}
		if (!changed) return;

		AutoSave.SaveWhenNextFrame();
		if (!IsBaking) FinishWorkingCat();
		SetCompletionItemIcon();
		// Never instantiate a hidden dialog while loading a save.
		if (ProcessingFacilityUI2.isActive() && ProcessingFacilityUI2.sInstance.m_FacilityManager == this)
		{
			UIController.NotifyTimerFinished();
			UIController.CloseMineFacilityUI(this);
		}
	}

	public int GetFacilityReservableCount()
	{
		int count = PlayerController.GetFacilityReservableCount(m_ProcessingFacilityId);
		if (count <= 0 || count > CompletionCapacity)
		{
			// Repair invalid counts from incomplete saves. New islands start with three slots.
			count = count <= 0 ? 3 : CompletionCapacity;
			PlayerController.sInstance.m_FacilityCount[m_ProcessingFacilityId] = count;
		}
		return count;
	}

	public void AddFacilityCount()
	{
		if (GetFacilityReservableCount() < CompletionCapacity)
			PlayerController.AddFacilityCount(m_ProcessingFacilityId);
	}

	public void SetShortTimeFlag()
	{
		FinishQueueNow(false);
	}

	public void SetShortTimeAllFlag()
	{
		FinishQueueNow(true);
	}

	// SaveDataManager loads all completed dishes before calling StartSet().
	// Defer visuals until the whole queue has been restored.
	public void SetCompletionItem(ItemList item)
	{
		if (item != ItemList.NONE && m_CompletionItemList.Count < CompletionCapacity)
			m_CompletionItemList.Add(item);
	}

	public List<ItemList> GetCompletionItemList()
	{
		return m_CompletionItemList;
	}

	public void SetCompletionItemIcon()
	{
		for (int i = 0; i < m_CompletionItem.Length; ++i)
		{
			exSprite icon = m_CompletionItem[i];
			if (!icon) continue;
			bool ready = i < m_CompletionItemList.Count;
			icon.gameObject.SetActive(ready);
			if (!ready) continue;
			icon.CancelLoad();
			SpriteUtility.SetItemSprite(icon, m_CompletionItemList[i]);
			if (icon.IsDynamic)
				icon.LoadDynamicSprite();
			else
			{
				var renderer = icon.GetComponent<Renderer>();
				if (renderer != null) renderer.enabled = true;
			}
		}
	}

	private void GetCompletionItem()
	{
		ItemList itemName = m_CompletionItemList[0];
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)m_CompletionItemList[0]];
		int num = ((innerClass.FacilityItemCount <= 1) ? 1 : innerClass.FacilityItemCount);
		if (!PlayerController.AddItemCount(m_CompletionItemList[0], num))
		{
			return;
		}
		m_CompletionItemList.RemoveAt(0);
		AutoSave.SaveWhenNextFrame();
		LogCooking("collected", itemName);
		SetCompletionItemIcon();
		AchievementController.sInstance.CountUpFacility(base.gameObject.name, num);
		StartCoroutine(CreateGetItem(itemName, num));
		if (innerClass.ShopType == ShopType.FISHINGBAIT)
		{
			return;
		}
		for (int i = 0; i < m_ExpStarList.Length; i++)
		{
			var star = m_ExpStarList[i];
			if (star == null || star.activeSelf) continue;
			var effect = star.GetComponent<ExperienceStar>();
			if (effect == null) continue;
			effect.m_GrowItem = innerClass.ObjectName;
			star.SetActive(true);
			PlayerController.AddExperience(innerClass.ExperiencePoint);
			return;
		}
		// Rapid collections can occupy all visual star slots.
		PlayerController.AddExperience(innerClass.ExperiencePoint);
		PlayerController.AddDummyExperience(innerClass.ExperiencePoint);
	}

	private IEnumerator CreateGetItem(ItemList itemName, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject item = UnityEngine.Object.Instantiate(m_GetItem);
			item.transform.parent = UIController.sInstance.m_ShutterIcon;
			Vector3 screenPos = GameController.sInstance.m_MainCamera.WorldToScreenPoint(m_CompletionItem[0].transform.position);
			item.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
			item.transform.localPosition = new Vector3(item.transform.localPosition.x, item.transform.localPosition.y, 1f);
			item.GetComponent<UIGetItemAnimation>().SetItemSprite(itemName);
			yield return new WaitForSeconds(0.1f);
		}
	}

	public int GetCompletionItemCount()
	{
		return m_CompletionItemList.Count;
	}

	public void SetBuilding()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ItemList itemList2 = ItemList.NONE;
		for (int i = 0; i < itemList.Param.Length; i++)
		{
			if (itemList.Param[i].ObjectName.ToString() == base.name)
			{
				itemList2 = itemList.Param[i].ObjectName;
			}
		}
		m_BuildingStartTime = GameController.GetNowTime();
		m_BuildingTime = itemList.Param[(int)itemList2].WaitTime;
		m_BuildingFlag = true;
	}

	private void BuildingCountDown()
	{
		m_BuildingDeltaTime = GameController.GetDiffTime(m_BuildingStartTime);
		m_BuildingFixedTime = GameController.GetDiffTime(m_BuildingStartTime);
		if (m_BuildingDeltaTime < 0f)
		{
			m_BuildingStartTime = GameController.GetNowTime();
		}
		if (m_BuildingDeltaTime >= m_BuildingTime)
		{
			BuildingCompletion();
		}
	}

	public int GetBuildingRemainingTime()
	{
		int result = 0;
		if (m_BuildingFlag)
		{
			result = (int)(m_BuildingTime - m_BuildingFixedTime);
		}
		return result;
	}

	public int GetRemainingTime()
	{
		float seconds = -m_DeltaTime;
		foreach (float duration in m_WaitTimeList) seconds += duration;
		return Mathf.Max(0, Mathf.CeilToInt(seconds));
	}

	public void SkipTime()
	{
		if (m_BuildingFlag)
		{
			m_BuildingStartTime = GameController.GetNowTime() - (long)m_BuildingTime * 10000000;
		}
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby, UseRubyType useRubyType)
	{
		if (!m_BuildingFlag)
		{
			if (isSkipAll)
			{
				List<ItemList> list = new List<ItemList>();
				List<int> list2 = new List<int>();
				List<int> list3 = new List<int>();
				for (int i = 0; i < m_WaitItemList.Count; i++)
				{
					ItemList itemList = m_WaitItemList[i];
					if (itemList == ItemList.NONE)
					{
						continue;
					}
					float num = m_WaitTimeList[i];
					if ((int)num <= 0)
					{
						continue;
					}
					bool flag = false;
					for (int j = 0; j < list.Count; j++)
					{
						ItemList itemList2 = list[j];
						if (itemList2 == itemList)
						{
							list2[j]++;
							int num2 = list3[j];
							int shortageRubyCount = GameController.getShortageRubyCount((long)num);
							list3[j] = num2 + shortageRubyCount;
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list.Add(itemList);
						list2.Add(1);
						int shortageRubyCount = GameController.getShortageRubyCount((long)num);
						list3.Add(shortageRubyCount);
					}
				}
				for (int k = 0; k < list.Count; k++)
				{
					SendLog(list[k], list3[k].ToString(), list2[k], useRubyType);
				}
			}
			else
			{
				if (!IsBaking) return;
				ItemList itemList3 = m_WaitItemList[0];
				if (itemList3 != ItemList.NONE)
				{
					SendLog(itemList3, useRuby, 1, useRubyType);
				}
			}
		}
		else
		{
			SendLog(ItemList.NONE, useRuby, 1, useRubyType);
		}
	}

	private void SendLog(ItemList itemList, string useRuby, int count, UseRubyType useRubyType)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (itemList != ItemList.NONE)
		{
			empty = itemList.ToString();
			GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(m_ProcessingFacilityId);
			empty2 = getFacilityInfoInFacilityId.GetName();
		}
		else
		{
			empty = base.name;
		}
		WebRequest.sInstance.sendSkiptimeActionLog(useRubyType.ToString(), empty, empty2, count, useRuby);
	}

	public void SendAddFacilityCountActionLog(string useRuby)
	{
		GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(m_ProcessingFacilityId);
		string facility = getFacilityInfoInFacilityId.GetName();
		int facilityCount = PlayerController.sInstance.m_FacilityCount[m_ProcessingFacilityId] + 1;
		WebRequest.sInstance.sendAddFacillityCountActionLog(facility, facilityCount, useRuby);
	}

	private void BuildingCompletion()
	{
		m_BuildingDeltaTime = 0f;
		m_BuildingFixedTime = 0f;
		m_BuildingFlag = false;
		m_BuildingCompletionFlag = true;
		SetBuildingCover(true, true);
		TutorialController.OnBuildCompletion(Tutorial.BuildingType.FACILITY);
	}

	public bool CheckBuildingCompletionFlag()
	{
		return m_BuildingCompletionFlag;
	}

	private void CheckCompletion()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ItemList itemList2 = (ItemList)(int)Enum.Parse(typeof(ItemList), base.name);
		PlayerController.AddExperience(itemList.Param[(int)itemList2].ExperiencePoint * 10);
		m_BuildingCompletionFlag = false;
		m_BuildingStartTime = 0L;
		StartCoroutine(OpenFacility());
	}

	private IEnumerator OpenFacility()
	{
		TutorialController.OnStartEffect();
		TouchController.m_TouchableFlag = false;
		TutorialController.sInstance.SetMoveCamera(base.transform.position + new Vector3(0f, 3.5f, 0f), 8f);
		UIController.sInstance.ShowClackerParticle();
		base.transform.localPosition += new Vector3(0f, 0f, -300f);
		GameObject effect = UnityEngine.Object.Instantiate(GameController.sInstance.m_OpenEffectsPrefab);
		effect.transform.parent = base.transform;
		effect.transform.position = base.transform.position + new Vector3(0f, 3f, 3f);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.DRUMROLL);
		float _zValue = base.transform.localPosition.z;
		yield return new WaitForSeconds(5f);
		Vector3 pos = base.transform.localPosition;
		base.transform.localPosition = new Vector3(pos.x, pos.y, _zValue);
		SetBuildingCover(false);
		m_ThisSprite.SetSprite(m_ThisSprite.atlas, m_ThisSprite.atlas.GetIndexByName(m_SpriteName));
		ChildObjectAllActive();
		for (int i = 0; i < m_CompletionItem.Length; i++)
		{
			m_CompletionItem[i].gameObject.SetActive(false);
		}
		StopWorking();
		StopWorkingCat();
		base.transform.localPosition += new Vector3(0f, 0f, 300f);
		UIController.InstantiateParticle(UIController.sInstance.m_ColorfulStarParticle, base.transform, new Vector3(0f, 0f, 5f), 1.5f);
		foreach (Transform child in effect.transform)
		{
			if (child.name == "Bg")
			{
				child.gameObject.SetActive(false);
				break;
			}
		}
		yield return new WaitForSeconds(2f);
		UIController.sInstance.HideClackerParticle();
		TouchController.m_TouchableFlag = true;
		UnityEngine.Object.Destroy(effect);
		TutorialController.OnStopEffect();
	}

	public void StartWorking()
	{
		SetWorkingCat();
		SetWorking();
		SetWorkingAnimation();
	}

	private void SetWorking()
	{
		for (int i = 0; i < m_WorkObjects.Count; i++)
		{
			m_WorkObjects[i].SetActive(true);
		}
		for (int j = 0; j < m_WorkNonActiveObjects.Count; j++)
		{
			m_WorkNonActiveObjects[j].SetActive(false);
		}
	}

	private void StopWorking()
	{
		for (int i = 0; i < m_WorkObjects.Count; i++)
		{
			m_WorkObjects[i].SetActive(false);
		}
		for (int j = 0; j < m_WorkNonActiveObjects.Count; j++)
		{
			m_WorkNonActiveObjects[j].SetActive(true);
		}
	}

	private void SetWorkingCat()
	{
		Debug.Log("m_ProcessingFacilityId:" + m_ProcessingFacilityId);
		if (m_BaseAnimation != null)
		{
			m_BaseAnimation.PlayDefault();
		}
		if (m_BaseAnimation2 != null)
		{
			m_BaseAnimation2.PlayDefault();
		}
	}

	private void StopWorkingCat()
	{
	}

	private string _GetAnimePostfix()
	{
		return (!GetComponent<ObjectManager>().TurnFlag) ? "_animation" : "_animation___turn";
	}

	private void SetWorkingAnimation()
	{
		string text = _GetAnimePostfix();
		foreach (Animation animationObject in m_AnimationObjects)
		{
			_PlayAndReset(animationObject, animationObject.name + text);
		}
	}

	private void StopWorkingAnimation()
	{
		foreach (Animation animationObject in m_AnimationObjects)
		{
			animationObject.Stop();
		}
		string text = ((!GetComponent<ObjectManager>().TurnFlag) ? "_animation___stop" : "_animation___stop___turn");
		foreach (Animation animationObject2 in m_AnimationObjects)
		{
			_PlayAndReset(animationObject2, animationObject2.name + text);
		}
	}

	private void _PlayAndReset(Animation anime, string clipName)
	{
		AnimationClip clip = anime.GetClip(clipName);
		if (!(clip == null))
		{
			anime.clip = clip;
			ReStartAnimation component = anime.GetComponent<ReStartAnimation>();
			if (component == null)
			{
				anime[clipName].time = 0f;
			}
			else
			{
				component.PreStart(clipName);
			}
			anime.Play(clipName);
			anime.Sample();
		}
	}

	public void ObjectTurn()
	{
		string text = _GetAnimePostfix();
		if (!IsBuilding)
		{
			foreach (Animation animationObject in m_AnimationObjects)
			{
				if (animationObject.isPlaying)
				{
					_PlayAndReset(animationObject, animationObject.name + text);
				}
			}
		}
		bool turnFlag = GetComponent<ObjectManager>().TurnFlag;
		Animation[] componentsInChildren = GetComponentsInChildren<Animation>(true);
		foreach (Animation animation in componentsInChildren)
		{
			AnimationClip clip = animation.clip;
			if (clip == null)
			{
				continue;
			}
			string clipName = ((!turnFlag) ? clip.name.Replace("___turn", string.Empty) : (clip.name + "___turn"));
			if (animation.isPlaying)
			{
				_PlayAndReset(animation, clipName);
				continue;
			}
			clip = animation.GetClip(clipName);
			if (clip != null)
			{
				animation.clip = clip;
				animation.Sample();
			}
		}
	}

	public void SetAnimationObjectsDefoultPosition()
	{
		m_AnimationObjectsDefoultPosition = new Vector3[m_AnimationObjects.Count];
		for (int i = 0; i < m_AnimationObjects.Count; i++)
		{
			m_AnimationObjectsDefoultPosition[i] = m_AnimationObjects[i].transform.localPosition;
		}
	}

	private void ChildObjectAllActive()
	{
		ObjectManager component = GetComponent<ObjectManager>();
		if (component != null)
		{
			for (int i = 0; i < component.m_ObjectAllSprite.Count; i++)
			{
				if (component.m_ObjectAllSprite[i] != null)
				{
					component.m_ObjectAllSprite[i].gameObject.SetActive(true);
				}
			}
		}
		GameObject[] array = activateWhenOpen;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(true);
		}
		CloseDoor();
	}

	public void OpenDoor()
	{
		m_CloseDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(false);
		});
		m_OpenDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(true);
		});
	}

	public void CloseDoor()
	{
		m_CloseDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(true);
		});
		m_OpenDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(false);
		});
	}

	public bool GetBuildingFlag()
	{
		return m_BuildingFlag;
	}

	public void SetBuildingFlag(bool flag)
	{
		m_BuildingFlag = flag;
	}

	public bool GetBuildingCompletionFlag()
	{
		return m_BuildingCompletionFlag;
	}

	public void SetBuildingCompletionFlag(bool flag)
	{
		m_BuildingCompletionFlag = flag;
	}

	public void PurchaseSet()
	{
		SetBuildingCover(true);
		foreach (Transform item in base.transform)
		{
			if (item.name != "CompletionItems" && item.name != "BuildingCover")
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	private Character GetWaitingChara()
	{
		return m_WaitingChara;
	}

	public void PlayWalkAnimation(Character chara)
	{
		m_WaitingChara = chara;
		m_MoveNormalized = m_RunFinishPoint.transform.localPosition - m_RunStartPoint.transform.localPosition;
		if (m_MoveNormalized.x >= 0f)
		{
			RFlip();
		}
		else
		{
			LFlip();
		}
		if (m_MoveNormalized.y >= 0f)
		{
			m_FrontFlag = false;
			if (m_ProcessingFacilityId == 11 || m_ProcessingFacilityId == 15 || m_ProcessingFacilityId == 19)
			{
				StartCoroutine(JumpFrontAnimation());
				return;
			}
			LoopRunBackAnimation();
			m_Remain = m_MoveNormalized.magnitude;
			m_MoveNormalized /= m_Remain;
			m_GoRunFlag = true;
		}
		else
		{
			m_FrontFlag = true;
			if (m_ProcessingFacilityId == 11 || m_ProcessingFacilityId == 15 || m_ProcessingFacilityId == 19)
			{
				StartCoroutine(JumpFrontAnimation());
				return;
			}
			LoopRunFrontAnimation();
			m_Remain = m_MoveNormalized.magnitude;
			m_MoveNormalized /= m_Remain;
			m_GoRunFlag = true;
		}
	}

	public void StopRunAnimation()
	{
		m_GoRunFlag = false;
		StartWorking();
	}

	public void FinishWorkingCat()
	{
		if (IsBaking) return;
		StopWorking();
		StopWorkingAnimation();
		if (m_BaseAnimation != null)
		{
			m_BaseAnimation.Stop();
			m_BaseAnimation.SetDefaultSprite();
		}
		if (m_BaseAnimation2 != null)
		{
			m_BaseAnimation2.Stop();
			m_BaseAnimation2.SetDefaultSprite();
		}
		m_CookingStartTime = 0L;
		m_MoveNormalized = m_RunStartPoint.transform.localPosition - m_RunFinishPoint.transform.localPosition;
		if (m_MoveNormalized.x >= 0f)
		{
			RFlip();
		}
		else
		{
			LFlip();
		}
		if (m_MoveNormalized.y >= 0f)
		{
			m_FrontFlag = false;
			if (m_ProcessingFacilityId == 11 || m_ProcessingFacilityId == 15 || m_ProcessingFacilityId == 19)
			{
				StartCoroutine(JumpFrontStandUpToBackJumpAnimation());
			}
		}
		else
		{
			m_FrontFlag = true;
			if (m_ProcessingFacilityId == 11 || m_ProcessingFacilityId == 15 || m_ProcessingFacilityId == 19)
			{
				StartCoroutine(JumpFrontStandUpToBackJumpAnimation());
			}
		}
		if (m_ProcessingFacilityId != 11 && m_ProcessingFacilityId != 15 && m_ProcessingFacilityId != 19)
		{
			m_Remain = m_MoveNormalized.magnitude;
			m_MoveNormalized /= m_Remain;
			m_BackRunFlag = true;
		}
	}

	private void FinishGoBack()
	{
		m_BackRunFlag = false;
		StopWorkingCat();
		// The worker may have started another batch during its return animation.
		if (!IsBaking && GetWaitingChara() != null
			&& CatController.IsAlreadyWorking(gameObject, out Character worker)
			&& worker == GetWaitingChara())
			worker.EndFacilityWorking();
		m_WaitingChara = null;
	}

	private void LoopRunBackAnimation()
	{
	}

	private void LoopRunFrontAnimation()
	{
	}

	private IEnumerator JumpFrontAnimation()
	{
		Bezier2 bezier = new Bezier2(m_RunStartPoint.transform.localPosition, (m_RunStartPoint.transform.localPosition + m_RunFinishPoint.transform.localPosition) * 0.5f + Character.JumpVector * m_JumpVecter, m_RunFinishPoint.transform.localPosition);
		string animName = ((!(m_RunStartPoint.transform.localPosition.y - m_RunFinishPoint.transform.localPosition.y >= 0f)) ? "jumpback" : "jumpfront");
		int processingFacilityId = m_ProcessingFacilityId;
		if (processingFacilityId == 11 || processingFacilityId == 15)
		{
			animName = "jumpfront";
		}
		yield return null;
		StartWorking();
	}

	private IEnumerator JumpFrontStandUpToBackJumpAnimation()
	{
		Vector3 newWorkPoint = m_WorkPoint.transform.localPosition + m_NewWorkPoint;
		Bezier2 bezier = new Bezier2(newWorkPoint, (newWorkPoint + m_RunFinishPoint.transform.localPosition) * 0.5f + Character.JumpVector * m_JumpVecter, m_RunStartPoint.transform.localPosition);
		string animName = ((!(m_RunStartPoint.transform.localPosition.y - m_RunFinishPoint.transform.localPosition.y >= 0f)) ? "jumpfront" : "jumpback");
		int processingFacilityId = m_ProcessingFacilityId;
		if (processingFacilityId == 11 || processingFacilityId == 15)
		{
			animName = "jumpback";
		}
		yield return null;
		FinishGoBack();
	}

	private void LoopWalkAnimation()
	{
	}

	private void LoopBackWalkAnimation()
	{
	}

	private void RFlip()
	{
		_SetFlip(1f);
	}

	private void LFlip()
	{
		_SetFlip(-1f);
	}

	private void _SetFlip(float xScale)
	{
	}

	private void StopAnimation()
	{
	}

	private float _GetXScale()
	{
		ObjectManager component = GetComponent<ObjectManager>();
		return (!component.TurnFlag) ? 1f : (-1f);
	}

	public void SetBuildingCover(bool visibility, bool isPresent = false)
	{
		if (m_BuildingCover != null)
		{
			m_BuildingCover.SetActive(visibility);
			m_BuildingCover.transform.Find("CoverLeft/Panel/BuildingIcon").GetComponent<Renderer>().enabled = visibility;
			m_BuildingCover.transform.Find("isPresent").gameObject.SetActive(isPresent);
			m_BuildingCover.transform.Find("isBuilding").gameObject.SetActive(!isPresent);
		}
		float num = _GetXScale();
		if (visibility)
		{
			m_ThisSprite.scale = new Vector2(0.18f * num, 0.18f);
			SpriteUtility.SetSpriteFromName(m_ThisSprite, "BuildingCoverCollider");
			return;
		}
		if (m_ProcessingFacilityId == 16)
		{
			m_ThisSprite.scale = new Vector2(0.025f * num, 0.025f);
		}
		else if (m_ProcessingFacilityId == 24)
		{
			m_ThisSprite.scale = new Vector2(0.026f * num, 0.026f);
		}
		else
		{
			m_ThisSprite.scale = new Vector2(0.0315f * num, 0.0315f);
		}
		SpriteUtility.SetSpriteFromName(m_ThisSprite, m_SpriteName);
	}

	private void DisableWorkSpriteChara()
	{
		if (m_WorkSpriteChara == null)
		{
			Transform transform = base.transform.Find("SpriteChara");
			if (transform != null)
			{
				m_WorkSpriteChara = transform.gameObject;
			}
		}
		if (m_WorkSpriteChara != null && m_WorkSpriteChara.activeSelf)
		{
			m_WorkSpriteChara.SetActive(false);
		}
	}
}
