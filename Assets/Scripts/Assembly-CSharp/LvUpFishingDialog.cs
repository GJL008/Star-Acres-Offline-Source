using System;
using System.Collections.Generic;
using UnityEngine;

public class LvUpFishingDialog : DialogBase
{
	public const int m_SushiShopUnlockLevel = 7;

	public TextMeshHelper m_LevelFont;

	public Transform m_Crackers;

	public BackLightAnimation m_LevelBackLight;

	public Transform[] m_UnlockItemList;

	public Transform m_AnimalBox;

	public TextMeshHelper m_LevelUpText;

	public Animation m_AnimalSubItem0;

	public Animation m_AnimalSubItem1;

	public Transform m_CloseButton;

	public Transform m_LankText;

	private List<int> m_NewItemNum = new List<int>();

	private float m_DeltaTime;

	private Action m_Callback;

	protected override void StartOpen()
	{
		FishingController.SetLvUpFlag(false);
		int level = FishingController.GetLevel();
		int level2 = PlayerController.GetLevel();
		m_LevelFont.SetText(level.ToString());
		m_LevelBackLight.SetSpeedRate(0.1f);
		m_CloseButton.GetComponent<ButtonManager>().SetDisableCollider();
		List<ItemList> list = new List<ItemList>();
		for (int i = 0; i < FishingController.sInstance.fishRodParam.Params.Length; i++)
		{
			if (FishingController.sInstance.fishRodParam.Params[i].UnlockFishingLevel == level)
			{
				ItemList item = FishingController.sInstance.fishRodParam.Params[i].Name;
				list.Add(item);
				PlayerController.AddNewShopItemList(item);
			}
		}
		if (FisheryController.sInstance.m_HasExtended)
		{
			List<FisheryBoatParam.Param> fISHERY_BOAT_PARAMS = FisherySettings.FISHERY_BOAT_PARAMS;
			foreach (FisheryBoatParam.Param item2 in fISHERY_BOAT_PARAMS)
			{
				if (item2.Name != ItemList.FISHERYBOAT1 && item2.UnlockFishingLevel == level && FisheryController.sInstance.HasBoughtBoatBeforeRank(item2.Name))
				{
					list.Add(item2.Name);
				}
			}
		}
		if (list.Count > 0)
		{
			UIController.ShopBadgeOn(list.Count.ToString(), UIController.BadgeType.FISHING);
		}
		for (int j = 0; j < FishingController.sInstance.fishBaitParam.Params.Length; j++)
		{
			if (FishingController.sInstance.fishBaitParam.Params[j].UnlockLevel == level)
			{
				ItemList itemList = FishingController.sInstance.fishBaitParam.GetItemList(FishingController.sInstance.fishBaitParam.Params[j].Name);
				list.Add(itemList);
			}
		}
		foreach (ItemListParam.InnerClass item3 in GameController.sInstance.m_ItemList.GetItemsRequiredFishingLv())
		{
			if (item3.UnLockFishingLevel == level && item3.UnLockLevel <= level2 && EL_Singleton<FunctionController>.GetInstance().IsFunctionUnlocked(item3.FunctionType))
			{
				list.Add(item3.ObjectName);
				if (item3.ShopType == ShopType.BUILDING)
				{
					PlayerController.AddShopLineItemList(item3.ObjectName);
					PlayerController.AddNewShopItemList(item3.ObjectName);
				}
			}
		}
		Dictionary<ItemList, int> dictionary = new Dictionary<ItemList, int>();
		FishingLevelParam.Param fishingLevelParam = FishingController.GetFishingLevelParam(level);
		for (int k = 0; k < fishingLevelParam.Present.Length && k < fishingLevelParam.PresentCount.Length; k++)
		{
			ItemList itemList2 = fishingLevelParam.Present[k];
			if (itemList2 != ItemList.NONE)
			{
				int num = fishingLevelParam.PresentCount[k];
				if (!list.Contains(itemList2))
				{
					dictionary.Add(itemList2, num);
					list.Add(itemList2);
				}
				PlayerController.AddItemCount(itemList2, num);
			}
		}
		if (level == 7 && !list.Contains(ItemList.SUSHISHOP))
		{
			list.Insert(0, ItemList.SUSHISHOP);
			PlayerController.AddNewShopItemList(ItemList.SUSHISHOP);
			PlayerController.AddShopLineItemList(ItemList.SUSHISHOP);
		}
		int num2 = m_UnlockItemList.Length - list.Count;
		for (int l = 0; l < num2; l++)
		{
			list.Add(ItemList.NONE);
		}
		ItemListParam itemList3 = GameController.sInstance.m_ItemList;
		int num3 = 0;
		exAtlas atlas = m_AnimalBox.Find("MainItem").GetComponent<exSprite>().atlas;
		for (int m = 0; m < m_UnlockItemList.Length; m++)
		{
			if (list[m] == ItemList.NONE)
			{
				m_UnlockItemList[m].gameObject.SetActive(false);
				continue;
			}
			foreach (Transform item4 in m_UnlockItemList[m])
			{
				switch (item4.name)
				{
				case "Item":
					if (dictionary.ContainsKey(list[m]))
					{
						item4.gameObject.SetActive(false);
						break;
					}
					item4.GetComponent<exSprite>().color = Color.white;
					item4.GetComponent<ItemIconSprite>().SetSprite(list[m]);
					item4.gameObject.SetActive(true);
					break;
				case "Present":
					if (dictionary.ContainsKey(list[m]))
					{
						item4.Find("Item").GetComponent<exSprite>().color = Color.white;
						item4.Find("Item").GetComponent<ItemIconSprite>().SetSprite(list[m]);
						item4.gameObject.SetActive(true);
					}
					else
					{
						item4.gameObject.SetActive(false);
					}
					break;
				case "New":
					item4.gameObject.SetActive(!dictionary.ContainsKey(list[m]));
					break;
				case "BackLight":
					item4.gameObject.SetActive(!dictionary.ContainsKey(list[m]));
					break;
				case "Name":
				{
					string text = GameString.GetString(list[m].ToString() + "_r");
					if (text != null)
					{
						int num4 = 0;
						if (Property.LanguageIndex == Property.LANGUAGES.JP)
						{
							num4 = text.IndexOf("(");
							if (num4 >= 0)
							{
								text = text.Insert(num4, "<size='24'>\n") + "</size>";
							}
						}
						else
						{
							num4 = text.Length;
						}
						item4.GetComponent<TextMesh>().characterSize = GetCharacterSize(num4, Property.LanguageIndex);
					}
					else
					{
						text = GameString.GetString(list[m].ToString());
						item4.GetComponent<TextMesh>().characterSize = GetCharacterSize(text.Length, Property.LanguageIndex);
						if (!dictionary.ContainsKey(list[m]))
						{
						}
					}
					item4.GetComponent<TextMeshHelper>().SetText(text);
					break;
				}
				case "ItemCount":
					if (dictionary.ContainsKey(list[m]))
					{
						item4.gameObject.SetActive(true);
						int value = 1;
						dictionary.TryGetValue(list[m], out value);
						item4.GetComponent<TextMeshHelper>().SetText(string.Format(GameString.GetString("SHOP_HOLD_TEXT"), value.ToString()));
					}
					else
					{
						item4.gameObject.SetActive(false);
					}
					break;
				}
			}
			m_UnlockItemList[m].gameObject.SetActive(true);
			m_AnimalBox.gameObject.SetActive(false);
			num3++;
		}
		m_LevelUpText.SetText(GetRankUpText(level));
		m_LankText.GetComponent<Animation>().Stop();
		m_LankText.GetComponent<Animation>().Play("LevelUpText_startAnimation");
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
		QuizController.OnLevelUp();
		if (m_Callback != null)
		{
			m_Callback();
			m_Callback = null;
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

	public void SetUp(Action callback)
	{
		m_Callback = callback;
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
				item.localPosition = ((count >= 5) ? new Vector3(-440f, 210f, -3f) : new Vector3(0f, 210f, -3f));
				break;
			case "LevelUpText":
				item.localPosition = ((count >= 5) ? new Vector3(0f, 200f, -5f) : new Vector3(0f, 90f, -6f));
				break;
			}
		}
		SetIconSize(count);
		SetUnlockItemPosition(count);
	}

	private void SetIconSize(int count)
	{
		for (int i = 0; i < m_UnlockItemList.Length; i++)
		{
			float num = 0f;
			float num2 = 0f;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			if (count < 2)
			{
				num = 220f;
				num2 = 220f;
				zero = new Vector3(0f, 140f, -3f);
				zero2 = new Vector3(0f, -110f, -5f);
				zero3 = new Vector3(0f, -2f, -2f);
			}
			else if (count < 5)
			{
				num = 170f;
				num2 = 220f;
				zero = new Vector3(0f, 140f, -3f);
				zero2 = new Vector3(0f, -110f, -5f);
				zero3 = new Vector3(0f, -2f, -2f);
			}
			else
			{
				num = 160f;
				num2 = 150f;
				zero = new Vector3(0f, 85f, -3f);
				zero2 = new Vector3(0f, -60f, -5f);
				zero3 = new Vector3(0f, 5f, -2f);
			}
			Transform transform = ((i == 0) ? m_UnlockItemList[i].parent.transform : m_UnlockItemList[i]);
			exSpriteBorder component = transform.GetComponent<exSpriteBorder>();
			component.width = num;
			component.height = num2;
			m_UnlockItemList[i].Find("New").transform.localPosition = zero;
			m_UnlockItemList[i].Find("Name").transform.localPosition = zero2;
			m_UnlockItemList[i].Find("Item").transform.localPosition = zero3;
		}
	}

	private void SetUnlockItemPosition(int count)
	{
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
			m_UnlockItemList[3].localPosition = new Vector3(-125f, -235f, -0.1f);
			m_UnlockItemList[4].localPosition = new Vector3(125f, -235f, -0.1f);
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

	private string GetRankUpText(int level)
	{
		for (int num = FishingController.sInstance.fishingLevelParam.Params.Length - 1; num >= 0; num--)
		{
			if (FishingController.sInstance.fishingLevelParam.Params[num].Level <= level)
			{
				return GameString.GetString(FishingController.sInstance.fishingLevelParam.Params[num].Rank);
			}
		}
		return string.Empty;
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
}
