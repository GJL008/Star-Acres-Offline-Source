using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LoginBonusDialog : DialogBase
{
	public enum PageType
	{
		TOP = 0,
		POPUP = 1,
		NONE = 2
	}

	public enum ItemType
	{
		RUBYID = 1,
		EXPID = 2,
		COINID = 3,
		AXID = 4,
		PICKELID = 5,
		CATID = 6
	}

	public const string HATENAIMG = "dialog_hatena";

	public const string RUBYIMG = "Item0400";

	public const string EXPIMG = "ExpStar";

	public const string COINIMG = "Item0401";

	public const string AXIMG = "Item0403";

	public const string PICKELIMG = "Item0404";

	public const string CATIMG = "";

	public const string DECOIMG = "";

	public const string CAT_WAIT = "waitflont";

	public const string CAT_RUN = "runFlont";

	public const string CAT_GLAD = "glad";

	private const float SCROLLLIMIT = -7500f;

	private const float SHEET1POSITION = 4550f;

	private const float SHEET2POSITION = 3500f;

	private const float SHEET3POSITION = 2550f;

	private const int POINTCOUNT = 30;

	private const float ITEM_SINGLE_X_POS = -310f;

	private const float ITEM_DOUBLE_X_POS = -340f;

	public PageType m_PageType;

	public LoginBonusModel m_LoginBonusModel;

	public GameObject m_CatObject;

	public exAtlas m_MainAtlas;

	public exAtlas m_UIAtlas;

	public GameObject m_SheetObject;

	public GameObject m_Scroller;

	public GameObject m_CloseButton;

	public GameObject m_Cat;

	public GameObject m_Star;

	public Transform m_StarParticle;

	public GameObject m_ItemDetailPopup;

	public TextMeshHelper m_StartText;

	public TextMeshHelper m_StarComment;

	public exSprite m_TitleSprite;

	private List<GameObject> m_InstantiateObjects = new List<GameObject>();

	private bool m_TouchFlag;

	private GameObject m_TodayTarget;

	private string m_CatAnimName = string.Empty;

	private bool HasCurrentNewsRead
	{
		get
		{
			return false;
		}
	}

	protected override void StartOpen()
	{
		m_StartText.SetTextByKeyString("LOGINBONUS_START", true, string.Empty);
		m_StarComment.SetTextByKeyString("LOGINBONUS_COMMENT", true, string.Empty);
		m_CloseButton.SetActive(false);
		m_Scroller.SetActive(false);
		SetLimit(-7500f);
		SetDialog();
		EL_Singleton<SoundManager>.GetInstance().PlayJingle(SoundManager.JINGLE.DailyBonus);
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			m_TitleSprite.SetSprite(m_UIAtlas, m_UIAtlas.GetIndexByName("bonus_logo_en"), true);
		}
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
		StartLoginAnimation();
	}

	protected override void Opened()
	{
		if (m_TouchFlag)
		{
			CheckTouch();
			UpdateReverb();
			OverLimitCheck();
		}
		SetCatAnim(string.Empty);
		m_StarParticle.transform.localPosition = new Vector3(450f - m_SheetObject.transform.localPosition.x / 16f, 0f, -1.5f);
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		ItemType id = (ItemType)m_LoginBonusModel.itemList[m_LoginBonusModel.mark - 1].id;
		int count = m_LoginBonusModel.itemList[m_LoginBonusModel.mark - 1].count;
		if (m_LoginBonusModel.latestNewsId > PlayerController.GetLatestNewsId() && PlayerController.GetLevel() > 1)
		{
			Invoke("OpenNewsDialog", 0.1f);
		}
		else
		{
			TutorialLine.StopTutorialByNews = false;
		}
		m_TouchFlag = false;
		m_CatAnimName = string.Empty;
		m_SheetObject.transform.localPosition = Vector3.zero;
		m_ItemDetailPopup.transform.localScale = new Vector3(0f, 0f, 1f);
		foreach (GameObject instantiateObject in m_InstantiateObjects)
		{
			Object.Destroy(instantiateObject);
		}
		TutorialLine.StopTutorial = false;
		WebRequest.sInstance.SendSeedCounts();
		base.gameObject.SetActive(false);
	}

	private void OpenNewsDialog()
	{
		WebRequest.sInstance.OpenNewsDialogCoroutine(m_LoginBonusModel.latestNewsId);
	}

	public void ButtonPressed(ButtonManager iButton)
	{
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "BackButton":
			BackButtonLogic();
			break;
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "Stamp":
		{
			LoginBonusPopupDialog dialog = UIController.GetDialog<LoginBonusPopupDialog>(string.Empty);
			if (dialog != null)
			{
				dialog.m_LoginBonusModel = m_LoginBonusModel;
				int num = int.Parse(iButton.transform.Find("StampNumberText").GetComponent<TextMesh>().text);
				ItemType id = (ItemType)m_LoginBonusModel.itemList[num - 1].id;
				dialog.m_IconSpriteIndex = GetSpriteIndex(id);
				UIController.OpenDialog("DialogLoginBonusPopup");
			}
			break;
		}
		case "Star":
			ClosePresentDetail();
			break;
		}
	}

	private void SetDialog()
	{
		GameObject gameObject = m_SheetObject.transform.Find("Base1").gameObject;
		GameObject gameObject2 = m_SheetObject.transform.Find("Base2").gameObject;
		for (int i = 3; i <= 30; i++)
		{
			bool flag = i % 2 != 0;
			GameObject gameObject3 = Object.Instantiate((!flag) ? gameObject2 : gameObject);
			gameObject3.SetActive(true);
			gameObject3.name = "Bonus_" + i;
			gameObject3.transform.parent = m_SheetObject.transform;
			gameObject3.transform.localPosition = new Vector3((float)i * 280f, (!flag) ? (-50f) : (-120f), -1f);
			gameObject3.transform.localScale = Vector3.one;
			gameObject3.transform.Find("Number").GetComponent<TextMeshHelper>().SetText(i.ToString());
			if (i == 30)
			{
				gameObject3.transform.Find("border").gameObject.SetActive(false);
			}
			m_InstantiateObjects.Add(gameObject3);
		}
		m_TodayTarget = m_SheetObject.transform.Find("Bonus_" + m_LoginBonusModel.mark).gameObject;
		Vector3 localPosition = m_SheetObject.transform.Find("Bonus_" + (m_LoginBonusModel.mark - 1)).localPosition;
		m_Cat.transform.localPosition = localPosition + new Vector3(0f, -70f, -4f);
		SetPresentView();
	}

	private void SetPresentView()
	{
		IEnumerable<Transform> enumerable = from c in m_SheetObject.GetComponentsInChildren<Transform>()
			where c.name.Contains("Bonus_")
			select c;
		for (int num = 1; num <= 30; num++)
		{
			Transform transform = m_SheetObject.transform.Find("Bonus_" + num);
			if (num < m_LoginBonusModel.mark)
			{
				foreach (Transform item in transform)
				{
					switch (item.name)
					{
					case "GetItem":
						item.gameObject.SetActive(false);
						break;
					case "Present":
					{
						item.localPosition = new Vector3(20f, -30f, -1f);
						Transform transform3 = item.Find("Futa");
						transform3.localPosition = new Vector3(-50f, -50f, -0.1f);
						transform3.localEulerAngles = new Vector3(0f, 0f, 20f);
						break;
					}
					}
				}
				continue;
			}
			if (num == m_LoginBonusModel.mark)
			{
				ItemType id = (ItemType)m_LoginBonusModel.itemList[num - 1].id;
				foreach (Transform item2 in transform)
				{
					switch (item2.name)
					{
					case "GetItem":
					{
						SetPresentSprite(item2.GetComponent<ItemIconSprite>(), id);
						item2.localScale = Vector3.zero;
						item2.gameObject.SetActive(true);
						int count = m_LoginBonusModel.itemList[num - 1].count;
						SetItemCountText(id, count, item2.Find("ItemCount").GetComponent<TextMeshHelper>());
						item2.Find("BackLight").gameObject.SetActive(true);
						break;
					}
					case "Present":
					{
						item2.localPosition = new Vector3(0f, -30f, -1f);
						Transform transform5 = item2.Find("Futa");
						transform5.localPosition = new Vector3(0f, 0f, -0.1f);
						transform5.localEulerAngles = Vector3.zero;
						break;
					}
					}
				}
				foreach (Transform item3 in m_ItemDetailPopup.transform)
				{
					switch (item3.name)
					{
					case "Item":
					{
						item3.GetComponent<exSprite>().color = Color.white;
						item3.GetComponent<exSprite>().CancelLoad();
						item3.GetComponent<ItemIconSprite>().SetSprite2(GetItemName(id));
						int count2 = m_LoginBonusModel.itemList[num - 1].count;
						float x = ((count2 <= 1) ? (-310f) : (-340f));
						item3.localPosition = new Vector3(x, 170f, -1f);
						SetItemCountText(id, count2, item3.Find("ItemCount").GetComponent<TextMeshHelper>());
						item3.Find("ItemName").GetComponent<TextMeshHelper>().SetTextByKeyString(GetItemName(id).ToString(), true, string.Empty);
						break;
					}
					}
				}
				continue;
			}
			foreach (Transform item4 in transform)
			{
				switch (item4.name)
				{
				case "GetItem":
				{
					ItemType id2 = (ItemType)m_LoginBonusModel.itemList[num - 1].id;
					ItemIconSprite component = item4.GetComponent<ItemIconSprite>();
					if (component != null)
					{
						component.InitColor();
					}
					SetPresentSprite(component, id2);
					int count3 = m_LoginBonusModel.itemList[num - 1].count;
					SetItemCountText(id2, count3, item4.Find("ItemCount").GetComponent<TextMeshHelper>());
					item4.Find("BackLight").gameObject.SetActive(false);
					item4.gameObject.SetActive(true);
					float value = Random.value;
					iTween.MoveBy(item4.gameObject, iTween.Hash("y", 10f, "time", 2f, "delay", value, "easetype", "easeInOutQuad", "looptype", "pingpong"));
					break;
				}
				case "Present":
				{
					item4.localPosition = new Vector3(0f, -30f, -1f);
					Transform transform8 = item4.Find("Futa");
					transform8.localPosition = new Vector3(0f, 0f, -0.1f);
					transform8.localEulerAngles = Vector3.zero;
					break;
				}
				}
			}
		}
	}

	private void SetItemCountText(ItemType item, int count, TextMeshHelper text)
	{
		if (item == ItemType.COINID || item == ItemType.RUBYID)
		{
			text.SetText(count.ToString());
		}
		else if (count > 1)
		{
			text.SetText("x" + count);
		}
		else
		{
			text.SetText(string.Empty);
		}
	}

	private void BackButtonLogic()
	{
		if (m_PageType != PageType.TOP && m_PageType != PageType.POPUP)
		{
		}
	}

	private void SetPresentSprite(ItemIconSprite sprite, ItemType itemType)
	{
		switch (itemType)
		{
		case ItemType.RUBYID:
			sprite.SetSprite2(ItemList.RUBY, new Vector2(90f, 90f));
			return;
		case ItemType.COINID:
			sprite.SetSprite2(ItemList.COIN, new Vector2(100f, 100f));
			return;
		case ItemType.AXID:
			sprite.SetSprite2(ItemList.AX, new Vector2(150f, 150f));
			return;
		case ItemType.PICKELID:
			sprite.SetSprite2(ItemList.PICKAX, new Vector2(150f, 150f));
			return;
		}
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (itemType < (ItemType)1000)
		{
			return;
		}
		int itemId = (int)(itemType - 1000);
		foreach (ItemListParam.InnerClass item in itemList.Param.Where((ItemListParam.InnerClass c) => c.ObjectId == itemId))
		{
			sprite.SetSprite2(item.ObjectName, new Vector2(180f, 180f));
		}
	}

	private int GetSpriteIndex(ItemType itemType)
	{
		if (itemType == ItemType.RUBYID)
		{
			return m_MainAtlas.GetIndexByName("Item0400");
		}
		if (itemType == ItemType.COINID)
		{
			return m_MainAtlas.GetIndexByName("Item0401");
		}
		if (itemType == ItemType.AXID)
		{
			return m_MainAtlas.GetIndexByName("Item0403");
		}
		if (itemType == ItemType.PICKELID)
		{
			return m_MainAtlas.GetIndexByName("Item0404");
		}
		if (itemType >= (ItemType)1000)
		{
			int num = (int)(itemType - 1000);
			return m_MainAtlas.GetIndexByName("Item" + num);
		}
		return -1;
	}

	private ItemList GetItemName(ItemType itemType)
	{
		if (itemType == ItemType.RUBYID)
		{
			return ItemList.RUBY;
		}
		if (itemType == ItemType.COINID)
		{
			return ItemList.COIN;
		}
		if (itemType == ItemType.AXID)
		{
			return ItemList.AX;
		}
		if (itemType == ItemType.PICKELID)
		{
			return ItemList.PICKAX;
		}
		if (itemType >= (ItemType)1000)
		{
			int itemId = (int)(itemType - 1000);
			IEnumerable<ItemList> enumerable = from c in GameController.sInstance.m_ItemList.Param
				where c.ObjectId == itemId
				select c.ObjectName;
			using (IEnumerator<ItemList> enumerator = enumerable.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
		}
		return ItemList.NONE;
	}

	private void CreateCat(Vector3 pos, Transform parent)
	{
		GameObject gameObject = Object.Instantiate(m_CatObject);
		gameObject.transform.parent = parent;
		gameObject.transform.localPosition = pos;
	}

	private void StartLoginAnimation()
	{
		float num = 0f - m_TodayTarget.transform.localPosition.x + 280f;
		iTween.MoveBy(m_SheetObject, iTween.Hash("x", num, "time", 1f, "easetype", "easeInOutQuart", "oncomplete", "MoveCat", "oncompletetarget", base.gameObject));
	}

	private void MoveCat()
	{
		SetCatAnim("runFlont");
		Vector3 vector = m_TodayTarget.transform.position + new Vector3(-80f, -70f, -5f);
		iTween.MoveTo(m_Cat, iTween.Hash("position", vector, "time", 1f, "easetype", "linear", "oncomplete", "OpenPresent", "oncompletetarget", base.gameObject));
	}

	private void OpenPresent()
	{
		SetCatAnim("waitflont");
		float num = 0f;
		float num2 = 0f;
		num2 = 0.5f;
		iTween.ShakePosition(m_TodayTarget.transform.Find("Present").gameObject, iTween.Hash("amount", new Vector3(10f, 10f, 0f), "time", num2, "delay", num));
		num += num2;
		num2 = 0.3f;
		iTween.ScaleTo(m_TodayTarget.transform.Find("Present").gameObject, iTween.Hash("x", 1.5f, "y", 0.5f, "time", num2, "delay", num));
		num += num2;
		num2 = 0.2f;
		iTween.ScaleTo(m_TodayTarget.transform.Find("Present").gameObject, iTween.Hash("x", 1f, "y", 1f, "time", num2, "delay", num));
		num += num2;
		Vector3 position = m_TodayTarget.transform.Find("Present/Futa").position;
		Vector3[] array = new Vector3[2]
		{
			new Vector3(position.x - 20f, position.y + 80f, position.z),
			new Vector3(position.x - 40f, position.y - 50f, position.z)
		};
		num2 = 0.3f;
		iTween.MoveTo(m_TodayTarget.transform.Find("Present/Futa").gameObject, iTween.Hash("path", array, "time", num2, "delay", num - 0.1f, "easetype", "linear"));
		iTween.RotateTo(m_TodayTarget.transform.Find("Present/Futa").gameObject, iTween.Hash("z", 15f, "time", num2, "delay", num - 0.1f, "easetype", "linear"));
		GameObject gameObject = m_TodayTarget.transform.Find("GetItem").gameObject;
		Vector3[] array2 = new Vector3[2]
		{
			gameObject.transform.position + new Vector3(0f, -100f, 0f),
			gameObject.transform.position
		};
		iTween.MoveTo(gameObject, iTween.Hash("path", array2, "time", num2, "delay", num, "easetype", "linear"));
		iTween.ScaleTo(gameObject, iTween.Hash("scale", Vector3.one, "time", num2, "delay", num, "easetype", "linear", "oncomplete", "ShowPresentDetail", "oncompletetarget", base.gameObject));
		num += num2;
	}

	private void ShowPresentDetail()
	{
		SetCatAnim("glad");
		m_TouchFlag = true;
		m_Star.GetComponent<exSpriteAnimation>().Play("StarAnime");
		m_Star.GetComponent<Star>().EnabledTap = true;
		m_ItemDetailPopup.GetComponent<Animation>().Play("OpenDialog");
		m_CloseButton.SetActive(true);
		iTween.MoveBy(m_ItemDetailPopup, iTween.Hash("y", 10f, "time", 2f, "easetype", "easeInOutQuad", "looptype", "pingpong"));
	}

	private void ClosePresentDetail()
	{
		if (Vector3.Distance(m_ItemDetailPopup.transform.localScale, Vector3.one) == 0f)
		{
			m_ItemDetailPopup.GetComponent<Animation>().Play("CloseDialog");
		}
	}

	private void SetCatAnim(string animName = "")
	{
		exSpriteAnimation component = m_Cat.GetComponent<exSpriteAnimation>();
		if (animName != string.Empty)
		{
			m_CatAnimName = animName;
		}
		else
		{
			if (component.IsPlaying(m_CatAnimName))
			{
				return;
			}
			if (m_CatAnimName == string.Empty)
			{
				m_CatAnimName = "waitflont";
			}
		}
		component.Play(m_CatAnimName);
	}

	public void SetLoginBonusItem()
	{
		ItemType id = (ItemType)m_LoginBonusModel.itemList[m_LoginBonusModel.mark - 1].id;
		int count = m_LoginBonusModel.itemList[m_LoginBonusModel.mark - 1].count;
		if (id == ItemType.RUBYID)
		{
			return;
		}
		if (id == ItemType.COINID)
		{
			PlayerController.AddMoney(count);
		}
		else if (id == ItemType.AXID)
		{
			PlayerController.AddItemCount(ItemList.AX, count);
		}
		else if (id == ItemType.PICKELID)
		{
			PlayerController.AddItemCount(ItemList.PICKAX, count);
		}
		else
		{
			if (id < (ItemType)1000)
			{
				return;
			}
			int itemId = (int)(id - 1000);
			IEnumerable<ItemList> enumerable = from c in GameController.sInstance.m_ItemList.Param
				where c.ObjectId == itemId
				select c.ObjectName;
			using (IEnumerator<ItemList> enumerator = enumerable.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					ItemList current = enumerator.Current;
					for (int num = 0; num < count; num++)
					{
						PlayerController.AddBoxItemList(current);
						ShopLevelController.AddYetCountItem(current);
					}
				}
			}
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
