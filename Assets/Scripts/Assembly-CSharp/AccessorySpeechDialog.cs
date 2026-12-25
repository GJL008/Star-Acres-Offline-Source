using System;
using System.Collections.Generic;
using UnityEngine;

public class AccessorySpeechDialog : DialogBase
{
	[Serializable]
	public class Parts
	{
		public TextMeshHelper nameText;

		public exSprite coinSprite;

		public TextMeshHelper coinPrice;

		public exSprite rubySprite;

		public TextMeshHelper rubyPrice;
	}

	public Parts m_Total;

	public Transform m_EditorTotalTrans;

	public Parts m_UIParts;

	public List<Transform> m_EditorPartsListTrans;

	[SerializeField]
	private CharacterAccessoryManager m_CharacterAccessory;

	[SerializeField]
	private CharacterAnimeManager m_CharacterAnime;

	[SerializeField]
	private Vector3 m_PurchaseParticleUIPos;

	[SerializeField]
	private GameObject m_PurchaseParticleUIPrefab;

	[SerializeField]
	private GameObject m_SpecialMotion;

	[SerializeField]
	private TextMeshHelper m_CopyRightText;

	private List<WearAccessoryInfo> m_WearAccessoriesList;

	private int m_CurrentWearAccesoryIndex;

	private Action<WearAccessoryInfo> m_OnAccept;

	private Action m_OnCancel;

	private Action m_OnFinish;

	private bool m_IsButtonLock;

	public override void ButtonReleased(ButtonManager iButton)
	{
		if (!m_IsButtonLock)
		{
			switch (iButton.name)
			{
			case "CloseButton":
				m_OnCancel();
				UIController.CloseDialog(base.name);
				break;
			case "PurchaseButton":
				StartPurchase();
				break;
			case "CancelButton":
				m_OnCancel();
				UIController.CloseDialog(base.name);
				break;
			}
		}
	}

	private void StartPurchase()
	{
		WearAccessoryInfo wearAccessoryInfo = m_WearAccessoriesList[m_CurrentWearAccesoryIndex];
		ItemList itemList = wearAccessoryInfo.ToItemList();
		int coinPrice = GameController.GetCoinPrice(itemList);
		int rubyPrice = GameController.GetRubyPrice(itemList);
		if (coinPrice == -1)
		{
			PurchaseOfRuby(itemList, rubyPrice);
		}
		else
		{
			PurchaseOfCoin(itemList, coinPrice);
		}
	}

	private void PurchaseOfRuby(ItemList item, int price)
	{
		m_IsButtonLock = true;
		WebRequest.sInstance.CheckRuby(UseRubyType.buy_accessory.ToString(), price.ToString(), item);
	}

	public void OnFailedCheckRuby()
	{
		m_IsButtonLock = false;
	}

	public void OnSuccessCheckRuby()
	{
		m_IsButtonLock = false;
		FinishPurchase();
	}

	private void PurchaseOfCoin(ItemList itemList, int price)
	{
		if (PlayerController.AddMoney(-1 * price))
		{
			PlayerController.AddDummyMoney(-1 * price);
			WebRequest.sInstance.sendUseMoneyActionLog(price, itemList.ToString());
			FinishPurchase();
		}
		else
		{
			int value = PlayerController.GetMoney() - price;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			dictionary.Add("LostMoney", Mathf.Abs(value));
			UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary);
		}
	}

	private void FinishPurchase()
	{
		PlayerController.AddItemCount(m_WearAccessoriesList[m_CurrentWearAccesoryIndex].ToItemList(), 1);
		m_OnAccept(m_WearAccessoriesList[m_CurrentWearAccesoryIndex]);
		m_CurrentWearAccesoryIndex++;
		if (m_CurrentWearAccesoryIndex < m_WearAccessoriesList.Count)
		{
			PurchaseParticleUI();
			SetUpNextUI(m_WearAccessoriesList[m_CurrentWearAccesoryIndex]);
		}
		else
		{
			m_OnFinish();
			UIController.CloseDialog("DialogAccessoryShop");
			UIController.CloseDialog(base.name);
		}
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

	public override bool IsMoneyEnable()
	{
		return true;
	}

	public void SetUp(List<WearAccessoryInfo> wearAccessoryInfos, Action<WearAccessoryInfo> onAccept, Action onCancel, Action onFinish)
	{
		m_WearAccessoriesList = wearAccessoryInfos;
		m_CurrentWearAccesoryIndex = 0;
		m_OnAccept = onAccept;
		m_OnCancel = onCancel;
		m_OnFinish = onFinish;
		SetUpNextUI(wearAccessoryInfos[m_CurrentWearAccesoryIndex]);
	}

	private void SetUpNextUI(WearAccessoryInfo wearAccessoryInfo)
	{
		int num = 0;
		int num2 = 0;
		m_UIParts.nameText.SetTextByKeyString(wearAccessoryInfo.name, true, string.Empty);
		int coinPrice = GameController.GetCoinPrice(wearAccessoryInfo.ToItemList());
		int rubyPrice = GameController.GetRubyPrice(wearAccessoryInfo.ToItemList());
		if (coinPrice == -1)
		{
			num2 = -1;
			num = rubyPrice;
		}
		else
		{
			num2 = coinPrice;
			num = -1;
		}
		if (wearAccessoryInfo.SpecialMotion == CharaAnime.None)
		{
			m_SpecialMotion.SetActive(false);
		}
		else
		{
			m_SpecialMotion.SetActive(true);
		}
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		CopyRightType copyRightType = itemList.Param[(int)wearAccessoryInfo.ToItemList()].CopyRightType;
		if (copyRightType == CopyRightType.FUNASSYI)
		{
			m_CopyRightText.gameObject.SetActive(true);
			m_CopyRightText.SetTextByKeyString("COPYRIGHT_FUNASSYI", true, string.Empty);
		}
		else
		{
			m_CopyRightText.gameObject.SetActive(false);
		}
		m_CharacterAccessory.UnSetAccessoryAll();
		wearAccessoryInfo.AccessoryList.ForEach((Accessory gear) =>
		{
			m_CharacterAccessory.SetAccessory(gear, false);
			m_CharacterAnime.SyncAccessoryAnime(true);
		});
		SetUpTotalPrice(num2, num);
	}

	private void SetUpTotalPrice(int totalCoinPrice, int totalRubyPrice)
	{
		bool flag = totalCoinPrice == -1;
		m_Total.rubyPrice.text = totalRubyPrice.ToString();
		m_Total.rubyPrice.gameObject.SetActive(flag);
		m_Total.rubySprite.gameObject.SetActive(flag);
		m_Total.coinPrice.text = totalCoinPrice.ToString();
		m_Total.coinPrice.gameObject.SetActive(!flag);
		m_Total.coinSprite.gameObject.SetActive(!flag);
	}

	private void PurchaseParticleUI()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_PurchaseParticleUIPrefab);
		Transform transform = gameObject.transform;
		transform.parent = base.transform;
		transform.localScale = Vector3.one;
		transform.localPosition = m_PurchaseParticleUIPos;
	}
}
