using System.Collections;
using UnityEngine;

public class IslandDecoShopDialog : DialogBase
{
	private const int MAX_BUTTON_COUNT = 6;

	private Color32 BLANK_COLOR = new Color32(76, 76, 76, byte.MaxValue);

	public TextMeshHelper m_TitleText;

	public TextMeshHelper m_PageText;

	public GameObject m_PageNextButton;

	public GameObject m_PagePrevButton;

	public GameObject[] m_ButtonObjects = new GameObject[6];

	private BoxCollider[] m_ButtonCollider = new BoxCollider[6];

	private TextMeshHelper[] m_NameTexts = new TextMeshHelper[6];

	private GameObject[] m_PriceLabel = new GameObject[6];

	private exSpriteBorder[] m_PriceLabelSprite = new exSpriteBorder[6];

	private TextMeshHelper[] m_PriceTexts = new TextMeshHelper[6];

	private GameObject[] m_SoldOutLabel = new GameObject[6];

	private TextMeshHelper[] m_SoldOutTexts = new TextMeshHelper[6];

	private TextMeshHelper[] m_SoldOutRemainTimeTexts = new TextMeshHelper[6];

	private GameObject[] m_CoinIcon = new GameObject[6];

	private exSprite[] m_Icon = new exSprite[6];

	private bool m_HasLoadedObjects;

	private IslandDecoShopList m_IslandDecoShopListMaster;

	private IslandDecoShopList m_IslandDecoShopList;

	private int m_PageIndex;

	private int m_MaxPageIndex;

	private bool m_IsButtonEnable = true;

	private Vector3[] m_CoinIconPosition = new Vector3[7]
	{
		new Vector3(-16.5f, 0f, -1f),
		new Vector3(-26.5f, 0f, -1f),
		new Vector3(-46.5f, 0f, -1f),
		new Vector3(-55f, 0f, -1f),
		new Vector3(-65f, 0f, -1f),
		new Vector3(-75f, 0f, -1f),
		new Vector3(-85f, 0f, -1f)
	};

	private int[] m_PriceLabelWidth = new int[7] { 110, 110, 110, 110, 125, 140, 155 };

	protected override void StartOpen()
	{
		if (m_IslandDecoShopListMaster == null)
		{
			m_IslandDecoShopListMaster = (IslandDecoShopList)Resources.Load("IslandDecoShopList.param");
			m_MaxPageIndex = m_IslandDecoShopListMaster.Param.Length / 6;
			if (m_IslandDecoShopListMaster.Param.Length % 6 > 0)
			{
				m_MaxPageIndex++;
			}
			m_MaxPageIndex--;
			m_IslandDecoShopList = m_IslandDecoShopListMaster;
		}
		if (!m_HasLoadedObjects)
		{
			LoadItemObjects();
			m_HasLoadedObjects = true;
		}
		m_IsButtonEnable = true;
		AllButtonDisable();
		FetchLatestIslandInfo();
		SetUpPageButton(0);
		m_TitleText.SetTextByKeyString("FRIEND_ISLAND_DECOSHOP", true, string.Empty);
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
		base.gameObject.SetActive(false);
	}

	protected override void Update()
	{
		base.Update();
		UpdateFireworksTimeText();
	}

	private void UpdateFireworksTimeText()
	{
		int num = GetMyDecoratingId() - m_PageIndex * 6;
		if (0 <= num && num < m_SoldOutRemainTimeTexts.Length)
		{
			m_SoldOutRemainTimeTexts[num].SetText(GameController.sInstance.ConvertTimer(GetMyDecoratingRemainTime()));
		}
	}

	public void ButtonPressed(ButtonManager iButton)
	{
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		if (!m_IsButtonEnable)
		{
			return;
		}
		if (iButton.name == "CloseButton")
		{
			UIController.CloseDialog(base.name);
		}
		else if (iButton.name == "PagePrev")
		{
			if (m_PageIndex != 0)
			{
				m_PageIndex--;
				m_PageText.text = GameString.GetString("PAGE") + " " + (m_PageIndex + 1);
				SetUpItems(m_PageIndex);
				SetUpPageButton(m_PageIndex);
			}
		}
		else if (iButton.name == "PageNext")
		{
			if (m_PageIndex != m_MaxPageIndex)
			{
				m_PageIndex++;
				m_PageText.text = GameString.GetString("PAGE") + " " + (m_PageIndex + 1);
				SetUpItems(m_PageIndex);
				SetUpPageButton(m_PageIndex);
			}
		}
		else
		{
			int num = int.Parse(iButton.name.Replace("Button", string.Empty));
			if (GetMyDecoratingId() != num)
			{
				UIController.OpenPreviewIslandDecoDialog(num, m_IslandDecoShopList.Param[num], OnSuccessPurchaseDeco, OnFailedPurchaseDeco);
			}
		}
	}

	private IEnumerator _CloseDialog()
	{
		yield return new WaitForSeconds(0.01f);
		UIController.CloseDialog(base.name);
	}

	private void OnSuccessPurchaseDeco()
	{
		m_IsButtonEnable = false;
		StartCoroutine(_CloseDialog());
	}

	private void OnFailedPurchaseDeco()
	{
	}

	private void LoadItemObjects()
	{
		for (int i = 0; i < 6; i++)
		{
			m_ButtonCollider[i] = m_ButtonObjects[i].transform.GetComponent<BoxCollider>();
			Transform transform = m_ButtonObjects[i].transform.Find("Name");
			m_NameTexts[i] = transform.GetComponent<TextMeshHelper>();
			Transform transform2 = m_ButtonObjects[i].transform.Find("MoneySpace");
			m_PriceLabel[i] = transform2.gameObject;
			m_PriceLabelSprite[i] = transform2.gameObject.GetComponent<exSpriteBorder>();
			Transform transform3 = m_ButtonObjects[i].transform.Find("MoneySpace/Price");
			m_PriceTexts[i] = transform3.GetComponent<TextMeshHelper>();
			Transform transform4 = m_ButtonObjects[i].transform.Find("SoldOutSpace");
			m_SoldOutLabel[i] = transform4.gameObject;
			Transform transform5 = m_ButtonObjects[i].transform.Find("SoldOutSpace/SoldOut");
			m_SoldOutTexts[i] = transform5.GetComponent<TextMeshHelper>();
			Transform transform6 = m_ButtonObjects[i].transform.Find("SoldOutSpace/Remain");
			m_SoldOutRemainTimeTexts[i] = transform6.GetComponent<TextMeshHelper>();
			Transform transform7 = m_ButtonObjects[i].transform.Find("Decoparts/Icon");
			m_Icon[i] = transform7.GetComponent<exSprite>();
			Transform transform8 = m_ButtonObjects[i].transform.Find("MoneySpace/CoinIcon");
			m_CoinIcon[i] = transform8.gameObject;
		}
	}

	private void AllButtonDisable()
	{
		GameObject[] buttonObjects = m_ButtonObjects;
		foreach (GameObject gameObject in buttonObjects)
		{
			gameObject.SetActive(false);
		}
	}

	private void SetUpItems(int pageIndex)
	{
		GameObject[] buttonObjects = m_ButtonObjects;
		foreach (GameObject gameObject in buttonObjects)
		{
			gameObject.SetActive(false);
		}
		int num = pageIndex * 6;
		int num2 = Mathf.Clamp(m_IslandDecoShopList.Param.Length - num, 1, 6);
		for (int j = 0; j < num2; j++)
		{
			if (Property.LanguageIndex != Property.LANGUAGES.JP)
			{
				m_NameTexts[j].gameObject.SetActive(false);
			}
			else
			{
				m_NameTexts[j].SetText(GameString.GetString(m_IslandDecoShopList.Param[j + num].NameKey));
			}
			m_Icon[j].SetSprite(m_Icon[j].atlas, m_Icon[j].atlas.GetIndexByName(m_IslandDecoShopList.Param[j + num].DecoSpriteName));
			m_PriceTexts[j].SetText(m_IslandDecoShopList.Param[j + num].Price.ToString());
			AdjustPriceLabelSize(j);
			if (GetMyDecoratingId() == j)
			{
				m_PriceLabel[j].SetActive(false);
				m_SoldOutLabel[j].SetActive(true);
				m_SoldOutTexts[j].SetText(GameString.GetString("USING"));
				m_SoldOutRemainTimeTexts[j].SetText(GameController.sInstance.ConvertTimer(GetMyDecoratingRemainTime()));
				m_Icon[j].color = BLANK_COLOR;
				m_ButtonCollider[j].enabled = false;
			}
			else
			{
				m_PriceLabel[j].SetActive(true);
				m_SoldOutLabel[j].SetActive(false);
				m_SoldOutTexts[j].SetText(string.Empty);
				m_Icon[j].color = Color.white;
				m_ButtonCollider[j].enabled = true;
			}
			m_ButtonObjects[j].SetActive(true);
		}
	}

	private void AdjustPriceLabelSize(int index)
	{
		int length = m_PriceTexts[index].text.Length;
		m_PriceLabelSprite[index].width = m_PriceLabelWidth[length - 1];
		m_CoinIcon[index].transform.localPosition = m_CoinIconPosition[length - 1];
	}

	private void SetUpPageButton(int pageIndex)
	{
		m_PagePrevButton.SetActive(true);
		m_PageNextButton.SetActive(true);
		if (pageIndex == 0)
		{
			m_PagePrevButton.SetActive(false);
		}
		if (pageIndex == m_MaxPageIndex)
		{
			m_PageNextButton.SetActive(false);
		}
	}

	private void FetchLatestIslandInfo()
	{
		WebRequest.sInstance.GetMyIsland((FriendMyIslandModel friendMyIslandModel) =>
		{
			PlayerController.sInstance.m_MyIslandInfo.fireworks = friendMyIslandModel.myIsland.fireworks;
			PlayerController.sInstance.m_MyIslandInfo.friendDetail = friendMyIslandModel.myIsland.friendDetail;
			SetUpItems(0);
		}, () =>
		{
			StartCoroutine(_CloseDialog());
		});
	}

	private int GetMyDecoratingId()
	{
		int result = -1;
		if (PlayerController.sInstance.m_MyIslandInfo.fireworks.on)
		{
			result = PlayerController.sInstance.m_MyIslandInfo.fireworks.typeId;
		}
		return result;
	}

	private int GetMyDecoratingRemainTime()
	{
		if (PlayerController.sInstance == null)
		{
			return 0;
		}
		FriendListInfoModel myIslandInfo = PlayerController.sInstance.m_MyIslandInfo;
		if (myIslandInfo == null || myIslandInfo.fireworks == null)
		{
			return 0;
		}
		return myIslandInfo.fireworks.limit;
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
