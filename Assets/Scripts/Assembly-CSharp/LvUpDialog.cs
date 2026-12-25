using System.Collections.Generic;
using System.Linq;
using DynamicAtlas;
using UnityEngine;

public class LvUpDialog : DialogBase
{
	public TextMeshHelper m_LevelFont;

	public Transform m_Crackers;

	public BackLightAnimation m_LevelBackLight;

	public Transform[] m_UnlockItemList;

	public Transform m_AnimalBox;

	public TextMeshHelper m_LevelUpText;

	public Animation m_AnimalSubItem0;

	public Animation m_AnimalSubItem1;

	public Transform m_CloseButton;

	private int m_CoinCounter;

	private List<int> m_NewItemNum = new List<int>();

	private bool m_AnimalGetFlag;

	private float m_DeltaTime;

	private exSprite m_Animal1;

	private exSprite m_Animal2;

	private exSprite m_Animal3;

	protected override void StartOpen()
	{
		PlayerController.SetLvUpFlag(false);
		int dummyLevel = PlayerController.GetDummyLevel();
		int dummyLevel2 = FishingController.sInstance.m_DummyLevel;
		int num = 0;
		int coinCounter = 0;
		m_LevelFont.SetText(dummyLevel.ToString());
		m_LevelBackLight.SetSpeedRate(0.1f);
		m_CloseButton.GetComponent<ButtonManager>().SetDisableCollider();
		LevelController levelController = GameController.sInstance.m_LevelController;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		List<ItemList> list = new List<ItemList>();
		if (levelController.Param[dummyLevel].LevelUnLockItem_0 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_0].FunctionType))
		{
			list.Add(levelController.Param[dummyLevel].LevelUnLockItem_0);
			if (levelController.Param[dummyLevel].LevelUnLockItem_0 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_0].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_0].ShopType != ShopType.CROP)
				{
					num++;
				}
				else if (levelController.Param[dummyLevel].LevelUnLockItem_0 == ItemList.COIN)
				{
					coinCounter = levelController.Param[dummyLevel].LevelUnLockItemCount_0;
				}
			}
		}
		else
		{
			list.Add(ItemList.NONE);
		}
		if (levelController.Param[dummyLevel].LevelUnLockItem_1 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_1].FunctionType))
		{
			list.Add(levelController.Param[dummyLevel].LevelUnLockItem_1);
			if (levelController.Param[dummyLevel].LevelUnLockItem_1 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_1].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_1].ShopType != ShopType.CROP)
				{
					num++;
				}
				else if (levelController.Param[dummyLevel].LevelUnLockItem_1 == ItemList.COIN)
				{
					coinCounter = levelController.Param[dummyLevel].LevelUnLockItemCount_1;
				}
			}
		}
		else
		{
			list.Add(ItemList.NONE);
		}
		if (levelController.Param[dummyLevel].LevelUnLockItem_2 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_2].FunctionType))
		{
			list.Add(levelController.Param[dummyLevel].LevelUnLockItem_2);
			if (levelController.Param[dummyLevel].LevelUnLockItem_2 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_2].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_2].ShopType != ShopType.CROP)
				{
					num++;
				}
				else if (levelController.Param[dummyLevel].LevelUnLockItem_2 == ItemList.COIN)
				{
					coinCounter = levelController.Param[dummyLevel].LevelUnLockItemCount_2;
				}
			}
		}
		else
		{
			list.Add(ItemList.NONE);
		}
		if (levelController.Param[dummyLevel].LevelUnLockItem_3 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_3].FunctionType))
		{
			list.Add(levelController.Param[dummyLevel].LevelUnLockItem_3);
			if (levelController.Param[dummyLevel].LevelUnLockItem_3 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_3].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_3].ShopType != ShopType.CROP)
				{
					num++;
					if (levelController.Param[dummyLevel].LevelUnLockItem_3 == ItemList.CHICKENCOOP)
					{
						PlayerController.RemoveNewShopItemList(levelController.Param[dummyLevel].LevelUnLockItem_3);
					}
				}
				else if (levelController.Param[dummyLevel].LevelUnLockItem_3 == ItemList.COIN)
				{
					coinCounter = levelController.Param[dummyLevel].LevelUnLockItemCount_3;
				}
			}
		}
		else
		{
			list.Add(ItemList.NONE);
		}
		if (levelController.Param[dummyLevel].LevelUnLockItem_4 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_4].FunctionType))
		{
			list.Add(levelController.Param[dummyLevel].LevelUnLockItem_4);
			if (levelController.Param[dummyLevel].LevelUnLockItem_4 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_4].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_4].ShopType != ShopType.CROP)
				{
					num++;
				}
				else if (levelController.Param[dummyLevel].LevelUnLockItem_4 == ItemList.COIN)
				{
					coinCounter = levelController.Param[dummyLevel].LevelUnLockItemCount_4;
				}
			}
		}
		else
		{
			list.Add(ItemList.NONE);
		}
		if (levelController.Param[dummyLevel].LevelUnLockItem_5 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_5].FunctionType))
		{
			list.Add(levelController.Param[dummyLevel].LevelUnLockItem_5);
			if (levelController.Param[dummyLevel].LevelUnLockItem_5 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_5].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[dummyLevel].LevelUnLockItem_5].ShopType != ShopType.CROP)
				{
					num++;
				}
				else if (levelController.Param[dummyLevel].LevelUnLockItem_5 == ItemList.COIN)
				{
					coinCounter = levelController.Param[dummyLevel].LevelUnLockItemCount_5;
				}
			}
		}
		else
		{
			list.Add(ItemList.NONE);
		}
		if (list.Any((ItemList c) => c == ItemList.CHICKENCOOP))
		{
			list.Remove(ItemList.CHICKENCOOP);
			list.Add(ItemList.NONE);
		}
		foreach (ItemListParam.InnerClass item in GameController.sInstance.m_ItemList.GetItemsRequiredFishingLv())
		{
			if (item.UnLockLevel != dummyLevel || item.UnLockFishingLevel > FishingController.GetLevel() || !FunctionController.I.IsFunctionUnlocked(item.FunctionType) || list.Contains(item.ObjectName))
			{
				continue;
			}
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				if (list[num2] == ItemList.NONE)
				{
					list[num2] = item.ObjectName;
					break;
				}
			}
		}
		if (num > 0)
		{
			if (dummyLevel == 4)
			{
				num--;
			}
			UIController.ShopBadgeOn(num);
		}
		if (!FriendIslandController.In() && 10 <= PlayerController.GetLevel() && EventController.IS_ACTIVE_SNOOPY_DECOPARTS && !PrefsAccessor.HasSnoopyBadgeShown())
		{
			PrefsAccessor.EnableSnoopyBadgeShown();
			UIController.ShopSnoopyBadgeOn();
		}
		if (!FriendIslandController.In() && 10 <= PlayerController.GetLevel() && EventController.IS_ACTIVE_FUNASSYI_DECOPARTS && !PrefsAccessor.HasFunassyiBadgeShown())
		{
			PrefsAccessor.EnableFunassyiBadgeShown();
			UIController.ShopFunassyiBadgeOn();
		}
		if (!FriendIslandController.In() && 10 <= PlayerController.GetLevel() && EventController.IS_ACTIVE_CAMPAIGN_DECOPARTS && !PrefsAccessor.HasCampaingBadgeShown(EventController.CAMPAIGN_DECOPARTS_NAME) && EventController.CAMPAIGN_DECOPARTS_NAME == PKidsSettings.EVENT_NAME)
		{
			PrefsAccessor.EnableCampaignBadgeShown(EventController.CAMPAIGN_DECOPARTS_NAME);
			UIController.ShopPKidsBadgeOn();
		}
		m_CoinCounter = coinCounter;
		ItemListParam itemList2 = GameController.sInstance.m_ItemList;
		int num3 = 0;
		m_AnimalGetFlag = false;
		exAtlas atlas = m_AnimalBox.Find("MainItem").GetComponent<exSprite>().atlas;
		for (int num4 = 0; num4 < m_UnlockItemList.Length; num4++)
		{
			if (list[num4] == ItemList.NONE)
			{
				m_UnlockItemList[num4].gameObject.SetActive(false);
				continue;
			}
			if (list[num4] == ItemList.EXTENDSHOP)
			{
				m_UnlockItemList[num4].gameObject.SetActive(false);
				continue;
			}
			if (m_AnimalGetFlag || list[num4] == ItemList.CHICKENCOOP || list[num4] == ItemList.COWPASTURE || list[num4] == ItemList.APIARY || list[num4] == ItemList.PIGPEN)
			{
				if (num4 == 0)
				{
					foreach (Transform item2 in m_AnimalBox)
					{
						exSprite component = item2.GetComponent<exSprite>();
						switch (item2.name)
						{
						case "MainItem":
							m_Animal1 = component;
							component.dynamicAtlasAutoLoad = false;
							component.loadAsync = true;
							component.CancelLoad();
							SpriteUtility.SetItemSprite(component, list[0]);
							component.LoadDynamicSprite();
							break;
						case "SubItem_0":
							m_Animal2 = component;
							component.dynamicAtlasAutoLoad = false;
							component.loadAsync = true;
							component.CancelLoad();
							SpriteUtility.SetItemSprite(component, list[2]);
							component.LoadDynamicSprite();
							component.scale = GetSpriteAutoScale(component);
							break;
						case "SubItem_1":
							m_Animal3 = component;
							component.dynamicAtlasAutoLoad = false;
							component.loadAsync = true;
							component.CancelLoad();
							SpriteUtility.SetItemSprite(component, list[2]);
							component.LoadDynamicSprite();
							component.scale = GetSpriteAutoScale(component);
							break;
						case "New":
						case "BackLight":
							item2.gameObject.SetActive(true);
							break;
						case "Name":
						{
							string text = GameString.GetString(list[2].ToString());
							item2.GetComponent<TextMesh>().characterSize = GetCharacterSize(text.Length, Property.LanguageIndex);
							item2.GetComponent<TextMeshHelper>().SetText(text);
							break;
						}
						}
					}
					m_UnlockItemList[0].gameObject.SetActive(false);
					m_UnlockItemList[1].gameObject.SetActive(false);
					m_UnlockItemList[2].gameObject.SetActive(false);
					m_AnimalBox.gameObject.SetActive(true);
					m_AnimalGetFlag = true;
					num4 += 2;
					num3 += 3;
					continue;
				}
				foreach (Transform item3 in m_UnlockItemList[num4])
				{
					switch (item3.name)
					{
					case "Item":
						item3.GetComponent<ItemIconSprite>().SetSprite(list[num4]);
						break;
					case "New":
					case "BackLight":
					{
						ItemListParam.InnerClass innerClass = itemList2.Param[(int)list[num4]];
						if (innerClass.UnLockLevel == dummyLevel && innerClass.UnLockFishingLevel <= dummyLevel2)
						{
							item3.gameObject.SetActive(true);
						}
						else
						{
							item3.gameObject.SetActive(false);
						}
						break;
					}
					case "Name":
					{
						string text2 = GameString.GetString(list[num4].ToString());
						item3.GetComponent<TextMesh>().characterSize = GetCharacterSize(text2.Length, Property.LanguageIndex);
						item3.GetComponent<TextMeshHelper>().SetText(text2);
						break;
					}
					}
				}
				m_UnlockItemList[num4].gameObject.SetActive(true);
				num3++;
				continue;
			}
			foreach (Transform item4 in m_UnlockItemList[num4])
			{
				switch (item4.name)
				{
				case "Item":
					item4.GetComponent<exSprite>().color = Color.white;
					item4.GetComponent<ItemIconSprite>().SetSprite(list[num4]);
					break;
				case "New":
				case "BackLight":
				{
					ItemListParam.InnerClass innerClass2 = itemList2.Param[(int)list[num4]];
					if (innerClass2.UnLockLevel == dummyLevel && innerClass2.UnLockFishingLevel <= dummyLevel2)
					{
						item4.gameObject.SetActive(true);
					}
					else
					{
						item4.gameObject.SetActive(false);
					}
					break;
				}
				case "Name":
				{
					string text3 = GameString.GetString(list[num4].ToString());
					item4.GetComponent<TextMesh>().characterSize = GetCharacterSize(text3.Length, Property.LanguageIndex);
					if (list[num4] == ItemList.COIN)
					{
						item4.GetComponent<TextMeshHelper>().SetText(m_CoinCounter + " " + text3);
					}
					else
					{
						item4.GetComponent<TextMeshHelper>().SetText(text3);
					}
					break;
				}
				}
			}
			m_UnlockItemList[num4].gameObject.SetActive(true);
			m_AnimalBox.gameObject.SetActive(false);
			num3++;
		}
		m_LevelUpText.SetText(GetLevelUpText(levelController, dummyLevel, list));
		SetIconPos(num3);
		UIAnimation("start", num3);
		AutoSave.SaveWhenNextFrame();
	}

	private int GetCharacterSize(int charCount, Property.LANGUAGES languageIndex)
	{
		if (languageIndex != Property.LANGUAGES.EN)
		{
			if (10 < charCount)
			{
				return 5;
			}
			if (7 < charCount)
			{
				return 6;
			}
			return 8;
		}
		if (14 < charCount)
		{
			return 6;
		}
		return 8;
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
	}

	protected override void Opened()
	{
		CheckTouch();
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		TutorialController.OnLevelUp();
		QuizController.OnLevelUp();
		if (m_CoinCounter > 0)
		{
			PlayerController.AddDummyMoney(m_CoinCounter);
		}
		if (UIController.sInstance != null)
		{
			UIController.sInstance.OnLevelUp();
		}
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			HideClackerParticle();
			break;
		}
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			HideClackerParticle();
			return;
		}
		Transform transform = base.transform.Find("ItemIconBox");
		if (!(transform != null))
		{
			return;
		}
		foreach (Transform item in transform)
		{
			if (item.name == iButton.name)
			{
				item.GetComponent<Animation>().Stop();
				item.GetComponent<Animation>().Play("TapLevelUpIcon");
			}
		}
	}

	private void SetIconPos(int count)
	{
		count = ((!m_AnimalGetFlag) ? count : (count - 2));
		GetComponent<exSpriteBorder>().width = ((count >= 3) ? 750f : 630f);
		foreach (Transform item in base.transform)
		{
			switch (item.name)
			{
			case "Bg":
				item.GetComponent<exSpriteBorder>().width = ((count >= 3) ? 350f : 290f);
				break;
			case "CloseButton":
				item.localPosition = ((count >= 3) ? new Vector3(540f, 300f, -75f) : new Vector3(430f, 300f, -75f));
				break;
			case "Star":
				if (m_AnimalGetFlag)
				{
					item.localPosition = ((count >= 4) ? new Vector3(-440f, 200f, -3f) : new Vector3(0f, 190f, -3f));
				}
				else
				{
					item.localPosition = ((count >= 5) ? new Vector3(-440f, 200f, -3f) : new Vector3(0f, 190f, -3f));
				}
				break;
			case "LevelUpText":
				if (m_AnimalGetFlag)
				{
					item.localPosition = ((count >= 4) ? new Vector3(0f, 175f, -5f) : new Vector3(0f, 60f, -5f));
				}
				else
				{
					item.localPosition = ((count >= 5) ? new Vector3(0f, 175f, -5f) : new Vector3(0f, 60f, -5f));
				}
				break;
			}
		}
		for (int i = 0; i < m_UnlockItemList.Length; i++)
		{
			float num = 0f;
			float num2 = 0f;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			Vector3 zero4 = Vector3.zero;
			if (count < 2)
			{
				num = 220f;
				num2 = 220f;
				zero = new Vector3(0f, 125f, -3f);
				zero2 = new Vector3(0f, -90f, -5f);
				zero3 = new Vector3(0f, -120f, -5f);
				zero4 = new Vector3(0f, -2f, -2f);
			}
			else if (count < 5 && !m_AnimalGetFlag)
			{
				num = 170f;
				num2 = 220f;
				zero = new Vector3(0f, 125f, -3f);
				zero2 = new Vector3(0f, -90f, -5f);
				zero3 = new Vector3(0f, -120f, -5f);
				zero4 = new Vector3(0f, -2f, -2f);
			}
			else
			{
				num = 160f;
				num2 = 150f;
				zero = new Vector3(0f, 85f, -3f);
				zero2 = new Vector3(0f, -80f, -5f);
				zero4 = new Vector3(0f, 5f, -2f);
			}
			Transform transform2 = ((i == 0) ? m_UnlockItemList[i].parent.transform : m_UnlockItemList[i]);
			exSpriteBorder component = transform2.GetComponent<exSpriteBorder>();
			if (m_AnimalGetFlag)
			{
				num2 = ((count >= 4) ? 150f : 220f);
				zero = ((count >= 4) ? new Vector3(0f, 85f, -3f) : new Vector3(0f, 140f, -3f));
				zero2 = ((count >= 4) ? new Vector3(0f, -80f, -5f) : new Vector3(0f, -130f, -5f));
				zero4 = ((count >= 4) ? new Vector3(0f, 5f, -2f) : new Vector3(0f, -2f, -2f));
				component.height = num2;
				if (i == 0)
				{
					component.width = 320f;
					m_AnimalBox.Find("New").transform.localPosition = zero;
					m_AnimalBox.Find("Name").transform.localPosition = zero2;
					m_AnimalBox.Find("MainItem").transform.localPosition = zero4;
					m_AnimalBox.Find("MainItem").GetComponent<exSprite>().scale = ((count >= 4) ? new Vector2(1.5f, 1.5f) : new Vector2(2f, 2f));
				}
				else
				{
					component.width = num;
					m_UnlockItemList[i].Find("New").transform.localPosition = zero;
					m_UnlockItemList[i].Find("Name").transform.localPosition = zero2;
					m_UnlockItemList[i].Find("Item").transform.localPosition = zero4;
				}
			}
			else
			{
				component.width = num;
				component.height = num2;
				m_UnlockItemList[i].Find("New").transform.localPosition = zero;
				m_UnlockItemList[i].Find("Name").transform.localPosition = zero2;
				m_UnlockItemList[i].Find("Item").transform.localPosition = zero4;
			}
		}
		if (m_AnimalGetFlag)
		{
			switch (count)
			{
			case 2:
				m_UnlockItemList[0].parent.localPosition = new Vector3(-140f, -170f, 1f);
				m_UnlockItemList[3].localPosition = new Vector3(250f, -170f, 1f);
				break;
			case 3:
				m_UnlockItemList[0].parent.localPosition = new Vector3(-250f, -170f, 1f);
				m_UnlockItemList[3].localPosition = new Vector3(125f, -170f, 1f);
				m_UnlockItemList[4].localPosition = new Vector3(375f, -170f, 1f);
				break;
			case 4:
				m_UnlockItemList[0].parent.localPosition = new Vector3(-120f, 0f, 0f);
				m_UnlockItemList[3].localPosition = new Vector3(250f, 0f, 0f);
				m_UnlockItemList[4].localPosition = new Vector3(-125f, -235f, 0f);
				m_UnlockItemList[5].localPosition = new Vector3(125f, -235f, 0f);
				break;
			}
			return;
		}
		switch (count)
		{
		case 1:
			m_UnlockItemList[0].parent.localPosition = new Vector3(0f, -170f, 1f);
			break;
		case 2:
			m_UnlockItemList[0].parent.localPosition = new Vector3(-125f, -170f, 1f);
			m_UnlockItemList[1].localPosition = new Vector3(125f, -170f, 1f);
			break;
		case 3:
			m_UnlockItemList[0].parent.localPosition = new Vector3(-250f, -170f, 1f);
			m_UnlockItemList[1].localPosition = new Vector3(0f, -170f, 1f);
			m_UnlockItemList[2].localPosition = new Vector3(250f, -170f, 1f);
			break;
		case 4:
			m_UnlockItemList[0].parent.localPosition = new Vector3(-375f, -170f, 1f);
			m_UnlockItemList[1].localPosition = new Vector3(-125f, -170f, 1f);
			m_UnlockItemList[2].localPosition = new Vector3(125f, -170f, 1f);
			m_UnlockItemList[3].localPosition = new Vector3(375f, -170f, 1f);
			break;
		case 5:
			m_UnlockItemList[0].parent.localPosition = new Vector3(-250f, 0f, 0f);
			m_UnlockItemList[1].localPosition = new Vector3(0f, 0f, 0f);
			m_UnlockItemList[2].localPosition = new Vector3(250f, 0f, 0f);
			m_UnlockItemList[3].localPosition = new Vector3(-125f, -235f, 0f);
			m_UnlockItemList[4].localPosition = new Vector3(125f, -235f, 0f);
			break;
		case 6:
			m_UnlockItemList[0].parent.localPosition = new Vector3(-250f, 0f, 0f);
			m_UnlockItemList[1].localPosition = new Vector3(0f, 0f, 0f);
			m_UnlockItemList[2].localPosition = new Vector3(250f, 0f, 0f);
			m_UnlockItemList[3].localPosition = new Vector3(-250f, -235f, 0f);
			m_UnlockItemList[4].localPosition = new Vector3(0f, -235f, 0f);
			m_UnlockItemList[5].localPosition = new Vector3(250f, -235f, 0f);
			break;
		}
	}

	private void UIAnimation(string type, int itemCount = 0)
	{
		if (m_AnimalGetFlag)
		{
			itemCount--;
			m_AnimalSubItem0.Play("SubItem0Animation");
			m_AnimalSubItem1.Play("SubItem1Animation");
		}
		m_CloseButton.GetComponent<Animation>().Play("CloseButtonAnimation");
		if (itemCount > 4)
		{
			foreach (Transform item in base.transform)
			{
				string animation = item.name + "_" + type + "2Animation";
				if (item.GetComponent<Animation>() != null)
				{
					if (item.GetComponent<Animation>()[animation] != null)
					{
						item.GetComponent<Animation>().Play(animation);
					}
					else
					{
						animation = item.name + "_" + type + "Animation";
						if (item.GetComponent<Animation>()[animation] != null)
						{
							item.GetComponent<Animation>().Play(animation);
						}
					}
				}
				if (item.name == "ItemIconBox")
				{
					foreach (Transform item2 in item)
					{
						animation = item2.name + "_" + type + "Animation";
						if (item2.GetComponent<Animation>() != null && item2.gameObject.activeSelf && item2.GetComponent<Animation>()[animation] != null)
						{
							item2.GetComponent<Animation>().Play(animation);
						}
					}
				}
			}
			return;
		}
		foreach (Transform item3 in base.transform)
		{
			string animation2 = item3.name + "_" + type + "Animation";
			if (item3.GetComponent<Animation>() != null && item3.GetComponent<Animation>()[animation2] != null)
			{
				item3.GetComponent<Animation>().Play(animation2);
			}
			if (!(item3.name == "ItemIconBox"))
			{
				continue;
			}
			foreach (Transform item4 in item3)
			{
				animation2 = item4.name + "_" + type + "Animation";
				if (item4.GetComponent<Animation>() != null && item4.gameObject.activeSelf && item4.GetComponent<Animation>()[animation2] != null)
				{
					item4.GetComponent<Animation>().Play(animation2);
				}
			}
		}
	}

	private string GetLevelUpText(LevelController param, int level, List<ItemList> unlockItems)
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		string text = string.Empty;
		string commentType = param.Param[level].CommentType;
		if (commentType != "COMMENT0" && commentType != "COMMENT24")
		{
			text = GameString.GetString(commentType);
		}
		else if (commentType == "COMMENT0")
		{
			int num = ((unlockItems.Count((ItemList c) => c != ItemList.NONE) > 4) ? 1 : 2);
			int num2 = 0;
			foreach (ItemList unlockItem in unlockItems)
			{
				if (unlockItem != ItemList.NONE && (itemList.Param[(int)unlockItem].IsBarnItem || itemList.Param[(int)unlockItem].IsSiloItem || itemList.Param[(int)unlockItem].ShopType == ShopType.BUILDING))
				{
					if (text == string.Empty)
					{
						text = ((Property.LanguageIndex == Property.LANGUAGES.EN) ? (text + " " + GameString.GetStringInSentence(unlockItem.ToString())) : (text + GameString.GetStringInSentence(unlockItem.ToString())));
					}
					else if (Property.LanguageIndex != Property.LANGUAGES.EN)
					{
						string text2 = text;
						text = text2 + " " + GameString.GetString("CONNECTION0") + " " + GameString.GetStringInSentence(unlockItem.ToString());
					}
					else
					{
						text = text + GameString.GetString("CONNECTION0") + " " + GameString.GetStringInSentence(unlockItem.ToString());
					}
					num2++;
				}
				if (num2 >= num)
				{
					break;
				}
			}
			text = ((Property.LanguageIndex == Property.LANGUAGES.EN) ? (GameString.GetString("COMMENT0") + text) : (text + GameString.GetString("COMMENT0")));
		}
		else if (commentType == "COMMENT24")
		{
			int num3 = ((unlockItems.Count((ItemList c) => c != ItemList.NONE) > 4) ? 1 : 2);
			int num4 = 0;
			foreach (ItemList unlockItem2 in unlockItems)
			{
				if (unlockItem2 != ItemList.NONE && itemList.Param[(int)unlockItem2].ShopType == ShopType.DECORATION)
				{
					if (text == string.Empty)
					{
						text = ((Property.LanguageIndex == Property.LANGUAGES.EN) ? (text + " " + GameString.GetStringInSentence(unlockItem2.ToString())) : (text + GameString.GetStringInSentence(unlockItem2.ToString())));
					}
					else if (Property.LanguageIndex != Property.LANGUAGES.EN)
					{
						string text2 = text;
						text = text2 + " " + GameString.GetString("CONNECTION0") + " " + GameString.GetStringInSentence(unlockItem2.ToString());
					}
					else
					{
						text = text + GameString.GetString("CONNECTION0") + " " + GameString.GetStringInSentence(unlockItem2.ToString());
					}
					num4++;
				}
				if (num4 >= num3)
				{
					break;
				}
			}
			text = ((Property.LanguageIndex == Property.LANGUAGES.EN) ? (GameString.GetString("COMMENT24") + text) : (text + GameString.GetString("COMMENT24")));
		}
		return text;
	}

	private void ShowClackerParticle()
	{
		foreach (Transform cracker in m_Crackers)
		{
			LegacyParticleEmitter component = cracker.GetComponent<LegacyParticleEmitter>();
			if (component != null)
			{
				component.emit = true;
			}
		}
	}

	private void HideClackerParticle()
	{
		foreach (Transform cracker in m_Crackers)
		{
			LegacyParticleEmitter component = cracker.GetComponent<LegacyParticleEmitter>();
			if (component != null)
			{
				component.emit = false;
			}
		}
	}

	private Vector2 GetSpriteAutoScale(exSprite sprite, float rate = 150f)
	{
		float num = 0f;
		float num2 = 0f;
		num = ((!(sprite.width - sprite.height < 0f)) ? sprite.width : sprite.height);
		num2 = rate / num;
		return new Vector2(num2, num2);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	private void FixedUpdate()
	{
		if (m_Animal1 != null && m_Animal1.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_Animal1);
		}
		if (m_Animal2 != null && m_Animal2.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_Animal2);
		}
		if (m_Animal3 != null && m_Animal3.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_Animal3);
		}
	}
}
