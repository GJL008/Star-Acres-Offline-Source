using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AccessoryShopDialog : AccessoryDialogBase
{
	protected static readonly string RECOMMEND_NAME_TOP = "RECOMMEND_";

	protected override void StartOpen()
	{
		base.StartOpen();
		m_CharacterName.text = m_GameCharacter.m_NName;
		m_UICharacterAccessory.SetAccessories(m_GameCharacterAccessory.GetAccessoryPrefabList(), false);
		m_UICharacterAnime.SyncAccessoryAnime(true);
		foreach (Accessory accessory in m_GameCharacterAccessory.GetAccessoryList())
		{
			WearAccessoryInfo wearAccessoryInfo = AccessoryUtil.GetWearAccessoryInfo(accessory);
			if (wearAccessoryInfo != null && !m_CachedWearingWear.ContainsKey(wearAccessoryInfo.name))
			{
				m_CachedWearingWear.Add(wearAccessoryInfo.name, wearAccessoryInfo);
			}
		}
		m_OKButtonText.SetTextByKeyString("WEAR_UI_CHANGE", true, string.Empty);
		foreach (AccessoryMannequin value in m_RecommendMannequins.Values)
		{
			value.EnableParticle();
		}
		SetActiveWebButton(AccessoryNetworkHelper.m_IsShowAccessoryNews);
	}

	protected override void FinishOpen()
	{
		if (!TutorialController.IsTutorialEnd("BuyAccessoryShop") && Tutorial_BuyAccessoryShop.m_IsAutoScrollRequest)
		{
			GameObject mannequinForTutorial = GetMannequinForTutorial(Tutorial_BuyAccessoryShop.TARGET_ITEM);
			StartAutoScroll(mannequinForTutorial.transform.position, 0f, () =>
			{
			});
		}
	}

	protected override void StartClose()
	{
		base.StartClose();
		foreach (AccessoryMannequin value in m_RecommendMannequins.Values)
		{
			value.DisableParticle();
		}
	}

	protected override void ReloadAssortment()
	{
		m_RegisteredRecommendParts.Clear();
		foreach (AccessoryMannequin value in m_RecommendMannequins.Values)
		{
			Object.Destroy(value.gameObject);
		}
		m_RecommendMannequins.Clear();
		m_Badges.Recommend.transform.parent = m_ScrollObj.transform;
		foreach (GameObject value2 in m_RecommendShelfs.Values)
		{
			Object.Destroy(value2.gameObject);
		}
		m_RecommendShelfs.Clear();
		m_RegisteredHeadParts.Clear();
		foreach (AccessoryMannequin value3 in m_HeadMannequins.Values)
		{
			Object.Destroy(value3.gameObject);
		}
		m_HeadMannequins.Clear();
		m_Badges.Head.transform.parent = m_ScrollObj.transform;
		foreach (GameObject value4 in m_HeadShelfs.Values)
		{
			Object.Destroy(value4.gameObject);
		}
		m_HeadShelfs.Clear();
		m_RegisteredFaceParts.Clear();
		foreach (AccessoryMannequin value5 in m_FaceMannequins.Values)
		{
			Object.Destroy(value5.gameObject);
		}
		m_FaceMannequins.Clear();
		m_Badges.Face.transform.parent = m_ScrollObj.transform;
		foreach (GameObject value6 in m_FaceShelfs.Values)
		{
			Object.Destroy(value6.gameObject);
		}
		m_FaceShelfs.Clear();
		m_RegisteredBodyParts.Clear();
		foreach (AccessoryMannequin value7 in m_BodyMannequins.Values)
		{
			Object.Destroy(value7.gameObject);
		}
		m_BodyMannequins.Clear();
		m_Badges.Body.transform.parent = m_ScrollObj.transform;
		foreach (GameObject value8 in m_BodyShelfs.Values)
		{
			Object.Destroy(value8.gameObject);
		}
		m_BodyShelfs.Clear();
	}

	protected override void LoadRegisteredWearAccessoryInfo()
	{
		foreach (AccessoryRecommendShelfModel item in AccessoryNetworkHelper.GetRecommendSpace())
		{
			foreach (int item2 in item.items)
			{
				ItemList itemList = (ItemList)item2;
				if (!m_RegisteredRecommendParts.ContainsKey(itemList))
				{
					WearAccessoryInfo wearAccessoryInfo = EL_Singleton<AccessoryManager>.GetInstance().GetWearAccessoryInfo(itemList);
					if (wearAccessoryInfo != null)
					{
						m_RegisteredRecommendParts.Add(itemList, wearAccessoryInfo);
					}
				}
			}
		}
		foreach (AccessoryHeadShelfModel item3 in AccessoryNetworkHelper.GetHeadSpace())
		{
			foreach (int item4 in item3.items)
			{
				ItemList itemList2 = (ItemList)item4;
				if (!m_RegisteredHeadParts.ContainsKey(itemList2))
				{
					WearAccessoryInfo wearAccessoryInfo2 = EL_Singleton<AccessoryManager>.GetInstance().GetWearAccessoryInfo(itemList2);
					if (wearAccessoryInfo2 != null)
					{
						m_RegisteredHeadParts.Add(itemList2, wearAccessoryInfo2);
					}
				}
			}
		}
		foreach (AccessoryBodyShelfModel item5 in AccessoryNetworkHelper.GetBodySpace())
		{
			foreach (int item6 in item5.items)
			{
				ItemList itemList3 = (ItemList)item6;
				if (!m_RegisteredBodyParts.ContainsKey(itemList3))
				{
					WearAccessoryInfo wearAccessoryInfo3 = EL_Singleton<AccessoryManager>.GetInstance().GetWearAccessoryInfo(itemList3);
					if (wearAccessoryInfo3 != null)
					{
						m_RegisteredBodyParts.Add(itemList3, wearAccessoryInfo3);
					}
				}
			}
		}
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		base.ButtonReleased(iButton);
		if (iButton.name == "PositiveButton")
		{
			List<WearAccessoryInfo> buyTargets = GetNotHavingWearAccessoryInfo(m_CachedWearingWear.Values.ToList());
			List<WearAccessoryInfo> haveTargets = GetHavingWearAccessoryInfo(m_CachedWearingWear.Values.ToList());
			UpdateBuyButton(buyTargets);
			if (buyTargets.Count == 0)
			{
				m_GameCharacterAccessory.UnSetAccessoryAll();
				if (m_CachedWearingWear.Count != 0)
				{
					foreach (WearAccessoryInfo value in m_CachedWearingWear.Values)
					{
						m_GameCharacterAccessory.SetAccessories(value.AccessoryList);
					}
				}
				UIController.CloseDialog(base.name);
				return;
			}
			PrintLogCached();
			UIController.sInstance.OpenDialogAccessorySpeech(buyTargets, (WearAccessoryInfo wearAccessoryInfo) =>
			{
				m_GameCharacterAccessory.UnSetSamePart(wearAccessoryInfo);
				m_GameCharacterAccessory.SetAccessories(wearAccessoryInfo.AccessoryList);
				SetWearMannequinPrice(wearAccessoryInfo.gameObject.name);
			}, EmptyCallback, () =>
			{
				m_GameCharacterAccessory.UnSetAccessoryAll();
				foreach (WearAccessoryInfo item in haveTargets)
				{
					m_GameCharacterAccessory.UnSetSamePart(item);
					m_GameCharacterAccessory.SetAccessories(item.AccessoryList);
				}
				foreach (WearAccessoryInfo item2 in buyTargets)
				{
					m_GameCharacterAccessory.UnSetSamePart(item2);
					m_GameCharacterAccessory.SetAccessories(item2.AccessoryList);
				}
			});
		}
		else if (iButton.name.IndexOf(RECOMMEND_NAME_TOP) == 0)
		{
			OnTapRecommendMannequin(iButton.name.Replace(RECOMMEND_NAME_TOP, string.Empty));
			UpdateBuyButton(GetNotHavingWearAccessoryInfo(m_CachedWearingWear.Values.ToList()));
			List<WearAccessoryInfo> notHavingWearAccessoryInfo = GetNotHavingWearAccessoryInfo(m_CachedWearingWear.Values.ToList());
			List<WearAccessoryInfo> havingWearAccessoryInfo = GetHavingWearAccessoryInfo(m_CachedWearingWear.Values.ToList());
			UpdateBuyButton(notHavingWearAccessoryInfo);
		}
		else if (iButton.name == "CopyButton")
		{
			UIController.sInstance.OpenDialogAccessoryCopy(this);
			TouchController.m_TouchableFlag = true;
			base.gameObject.SetActive(false);
		}
		else if (iButton.name == "AnchorButton_Closet")
		{
			m_CachedWearingWear.Clear();
			UIController.CloseDialog(base.name);
			UIController.OpenDialogAccessoryCloset(m_GameCharacter);
		}
		else if (iButton.name == "AnchorButton_Web")
		{
			UIController.sInstance.OpenNewsDialog("/accessory/show");
		}
		else
		{
			List<WearAccessoryInfo> notHavingWearAccessoryInfo2 = GetNotHavingWearAccessoryInfo(m_CachedWearingWear.Values.ToList());
			List<WearAccessoryInfo> havingWearAccessoryInfo2 = GetHavingWearAccessoryInfo(m_CachedWearingWear.Values.ToList());
			UpdateBuyButton(notHavingWearAccessoryInfo2);
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	public override bool IsBackgroundEnable()
	{
		return false;
	}

	protected override void GenerateRecommendShelfs()
	{
		List<AccessoryRecommendShelfModel> enableRecommendShelfItems = GetEnableRecommendShelfItems(AccessoryNetworkHelper.GetRecommendSpace());
		int num = Mathf.Max(1, enableRecommendShelfItems.Count);
		for (int i = 0; i < num; i++)
		{
			if (m_RecommendShelfs.ContainsKey(i))
			{
				Debug.Log("An element with the same key already exists.");
				continue;
			}
			GameObject gameObject = Object.Instantiate(m_Prefabs.RecommendShelf);
			Transform transform = gameObject.transform;
			transform.name = transform.name.Replace("(Clone)", string.Empty);
			transform.parent = m_ScrollObj.transform;
			Vector3 sHELF_POSITION_COEFFICIENT = AccessoryDialogBase.SHELF_POSITION_COEFFICIENT;
			float x = sHELF_POSITION_COEFFICIENT.x;
			Vector3 sHELF_POSITION_COEFFICIENT2 = AccessoryDialogBase.SHELF_POSITION_COEFFICIENT;
			float y = sHELF_POSITION_COEFFICIENT2.y * (float)i;
			Vector3 sHELF_POSITION_COEFFICIENT3 = AccessoryDialogBase.SHELF_POSITION_COEFFICIENT;
			transform.localPosition = new Vector3(x, y, sHELF_POSITION_COEFFICIENT3.z);
			transform.localScale = Vector3.one;
			m_RecommendShelfs.Add(i, gameObject);
		}
	}

	protected override void RepositRecommendBadge()
	{
		if (m_RecommendShelfs.Count == 0)
		{
			m_Badges.Recommend.SetActive(false);
			return;
		}
		m_Badges.Recommend.SetActive(true);
		Transform transform = m_Badges.Recommend.transform;
		transform.parent = m_RecommendShelfs[0].transform;
		transform.localPosition = AccessoryDialogBase.BADGE_POSITION_OFFSET;
		transform.localScale = Vector3.one;
	}

	protected override void GenerateRecommendMannequin()
	{
		List<AccessoryRecommendShelfModel> enableRecommendShelfItems = GetEnableRecommendShelfItems(AccessoryNetworkHelper.GetRecommendSpace());
		for (int i = 0; i < enableRecommendShelfItems.Count; i++)
		{
			AccessoryRecommendShelfModel accessoryRecommendShelfModel = enableRecommendShelfItems[i];
			for (int j = 0; j < accessoryRecommendShelfModel.items.Count; j++)
			{
				WearAccessoryInfo wearAccessoryInfo = m_RegisteredRecommendParts[(ItemList)accessoryRecommendShelfModel.items[j]];
				if (m_RecommendMannequins.ContainsKey(wearAccessoryInfo.name))
				{
					SetWearMannequinPrice(wearAccessoryInfo.name, m_RecommendMannequins[wearAccessoryInfo.name]);
					continue;
				}
				GameObject gameObject = Object.Instantiate(m_Prefabs.AccessoryMannequin);
				Transform transform = gameObject.transform;
				transform.name = RECOMMEND_NAME_TOP + wearAccessoryInfo.name;
				transform.parent = m_RecommendShelfs[i].transform;
				transform.localScale = Vector3.one;
				transform.localPosition = GetDisplayPosition(j, accessoryRecommendShelfModel.items.Count);
				AccessoryMannequin m = gameObject.GetComponent<AccessoryMannequin>();
				m.NormalCharacterButton.gameObject.SetActive(true);
				m.NormalCharacterButton.gameObject.name = transform.name;
				wearAccessoryInfo.AccessoryList.ForEach((Accessory obj) =>
				{
					m.NormalCharacterAccessoryManager.SetAccessory(obj, false);
					m.SyncAccessoryAnime();
				});
				m.NormalCharacter.SetLeft();
				m.NormalCharacterButton.CallBackClass = base.gameObject;
				m.NormalCharacterButton.SetDefaultScale(new Vector3(100f, 100f, 1f));
				SetWearMannequinPrice(wearAccessoryInfo.name, m);
				SetWearMannequinRecommend(m);
				SetWearMannequinSpecialPose(wearAccessoryInfo, m);
				m.NormalCharacterAnimeManager.SyncAccessoryAnime(true);
				m_RecommendMannequins.Add(wearAccessoryInfo.name, m);
			}
		}
	}

	private List<AccessoryRecommendShelfModel> GetEnableRecommendShelfItems(List<AccessoryRecommendShelfModel> baseSpace)
	{
		List<AccessoryRecommendShelfModel> list = new List<AccessoryRecommendShelfModel>();
		foreach (AccessoryRecommendShelfModel item in baseSpace)
		{
			AccessoryRecommendShelfModel accessoryRecommendShelfModel = new AccessoryRecommendShelfModel();
			accessoryRecommendShelfModel.items = new List<int>();
			foreach (int item2 in item.items)
			{
				ItemList itemList = (ItemList)item2;
				WearAccessoryInfo wearAccessoryInfo = EL_Singleton<AccessoryManager>.GetInstance().GetWearAccessoryInfo(itemList);
				if (!(wearAccessoryInfo != null))
				{
					continue;
				}
				ItemListParam.InnerClass itemParam = GameController.GetItemParam(itemList);
				if (itemParam != null)
				{
					if (itemParam.ShopType == ShopType.ACCESSORIES_BUYABLE)
					{
						accessoryRecommendShelfModel.items.Add(item2);
					}
					else if (itemParam.ShopType == ShopType.ACCESSORIES_NONBUYABLE && 0 < PlayerController.GetItemCount(itemList))
					{
						accessoryRecommendShelfModel.items.Add(item2);
					}
				}
			}
			if (0 < accessoryRecommendShelfModel.items.Count)
			{
				list.Add(accessoryRecommendShelfModel);
			}
		}
		return list;
	}

	protected void SetWearMannequinPrice(string name)
	{
		if (m_RecommendMannequins.ContainsKey(name))
		{
			SetWearMannequinPrice(name, m_RecommendMannequins[name]);
		}
		else if (m_HeadMannequins.ContainsKey(name))
		{
			SetWearMannequinPrice(name, m_HeadMannequins[name]);
		}
		else if (m_BodyMannequins.ContainsKey(name))
		{
			SetWearMannequinPrice(name, m_BodyMannequins[name]);
		}
	}

	protected override void SetWearMannequinPrice(string name, AccessoryMannequin mannequin)
	{
		ItemList itemNameByName = GameController.GetItemNameByName(name);
		if (PlayerController.GetItemCount(itemNameByName) == 0)
		{
			mannequin.ToInStock();
			ItemListParam.PriceParam price = GameController.sInstance.m_ItemList.GetPrice(itemNameByName);
			if (price.isRuby)
			{
				mannequin.SetRubyPrice(price.count);
			}
			else
			{
				mannequin.SetCoinPrice(price.count);
			}
		}
		else
		{
			mannequin.ToSoldOut();
		}
	}

	protected void SetWearMannequinRecommend(AccessoryMannequin mannequin)
	{
		mannequin.EnableRecommend();
	}

	protected void OnTapRecommendMannequin(string wearName)
	{
		if (EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DHead.ContainsKey(wearName))
		{
			OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DHead[wearName]);
		}
		else if (EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DEye.ContainsKey(wearName))
		{
			OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DEye[wearName]);
		}
		else if (EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DMouth.ContainsKey(wearName))
		{
			OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DMouth[wearName]);
		}
		else if (EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DBodyUp.ContainsKey(wearName))
		{
			OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DBodyUp[wearName]);
		}
		else if (EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DBodyDown.ContainsKey(wearName))
		{
			OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DBodyDown[wearName]);
		}
	}

	private void SetActiveWebButton(bool value)
	{
		Transform transform = base.transform.Find("Header/AnchorButton_Web");
		if (transform != null)
		{
			transform.gameObject.SetActive(value);
		}
	}
}
