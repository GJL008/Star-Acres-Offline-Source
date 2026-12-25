using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreviewIslandDeco : DialogBase
{
	private const string NAME_TAG = "DialogPreviewIslandDeco";

	[SerializeField]
	private Transform m_DecoLocater;

	[SerializeField]
	private TextMeshHelper m_NameText;

	[SerializeField]
	private TextMeshHelper m_PriceText;

	[SerializeField]
	private TextMeshHelper m_TimeText;

	[SerializeField]
	private TextMeshHelper m_NotesText;

	[SerializeField]
	private TextMeshHelper m_EffectText;

	[SerializeField]
	private Transform m_CoinObject;

	private Vector3[] m_CoinIconPosition = new Vector3[7]
	{
		new Vector3(-210f, 196f, -10f),
		new Vector3(-223f, 196f, -10f),
		new Vector3(-236f, 196f, -10f),
		new Vector3(-249f, 196f, -10f),
		new Vector3(-262f, 196f, -10f),
		new Vector3(-275f, 196f, -10f),
		new Vector3(-288f, 196f, -10f)
	};

	private static int m_Index;

	private static int m_Price;

	private static int m_TimeMin;

	private static string m_DecoNameKey;

	private int m_DecoTimeSec;

	private Action actionYes;

	private Action actionNo;

	private bool isPressedYes;

	private GameObject m_DecoObject;

	private bool m_IsFocusing;

	public void SetIndex(int index)
	{
		m_Index = index;
	}

	public void SetUp(IslandDecoShopList.InnerClass param)
	{
		m_Price = param.Price;
		m_DecoTimeSec = param.TimeMin * 60;
		m_DecoNameKey = param.NameKey;
		SetDecoration(param.DecoPrefabName);
		SetName(GameString.GetString(param.NameKey));
		SetPrice(param.Price);
		SetCoinIcon(param.Price);
		SetTime(param.TimeMin);
	}

	public void SetAction(Action actYes, Action actNo)
	{
		actionYes = actYes;
		actionNo = actNo;
	}

	private void SetDecoration(string name)
	{
		GameObject[] fireworkPrefabs = FriendIslandController.GetFireworkPrefabs();
		GameObject[] array = fireworkPrefabs;
		foreach (GameObject gameObject in array)
		{
			if (gameObject.name == name)
			{
				m_DecoObject = UnityEngine.Object.Instantiate(gameObject);
				m_DecoObject.layer = LayerMask.NameToLayer("Nyanko UI");
				m_DecoObject.transform.parent = m_DecoLocater;
				m_DecoObject.transform.localPosition = new Vector3(0f, 0f, -1f);
				m_DecoObject.transform.localScale = new Vector3(1f, 1f, 1f);
				Fireworks component = m_DecoObject.GetComponent<Fireworks>();
				if (component != null)
				{
					component.SetReviewMode();
				}
				break;
			}
		}
	}

	private void SetName(string text)
	{
		m_NameText.text = text;
	}

	private void SetPrice(int price)
	{
		m_PriceText.text = "<color='#ffa500ff'>" + price + "</color> " + GameString.GetString("FRIEND_ISLAND_DECOSHOP_PURCHASE");
	}

	private void SetCoinIcon(int price)
	{
		int length = price.ToString().Length;
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			Vector3 localPosition = m_CoinIconPosition[length - 1];
			localPosition.x -= 46f;
			m_CoinObject.localPosition = localPosition;
		}
		else
		{
			m_CoinObject.localPosition = m_CoinIconPosition[length - 1];
		}
	}

	private void SetTime(int min)
	{
		m_TimeMin = min;
		m_TimeText.text = string.Empty + min + string.Empty + GameString.GetString("MINUTES2");
	}

	private void SetNotes()
	{
		m_NotesText.text = GameString.GetString("FRIEND_ISLAND_DECOSHOP_CAUTION0");
	}

	protected override void StartOpen()
	{
		isPressedYes = false;
		if (FriendIslandController.In())
		{
			UIController.sInstance.RubyCount.SetText("---");
			WebRequest.sInstance.GetUserData(null, null);
		}
		SetNotes();
		if (m_EffectText != null)
		{
			m_EffectText.text = GameString.GetString("EFFECT_TIME");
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
		UnityEngine.Object.Destroy(m_DecoObject);
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		base.gameObject.SetActive(false);
		if (!isPressedYes && actionNo != null)
		{
			actionNo();
		}
		else if (isPressedYes && actionYes != null)
		{
			actionYes();
		}
	}

	protected override void Update()
	{
		base.Update();
		if (!m_IsFocusing && Singleton<DialogManager>.I.ForefrontPanel.name == "DialogPreviewIslandDeco")
		{
			m_IsFocusing = true;
			OnResume();
		}
		if (Singleton<DialogManager>.I.ForefrontPanel == null || Singleton<DialogManager>.I.ForefrontPanel.name == null || Singleton<DialogManager>.I.ForefrontPanel.name != "DialogPreviewIslandDeco")
		{
			m_IsFocusing = false;
		}
	}

	private void OnResume()
	{
	}

	public void ButtonPressed(ButtonManager iButton)
	{
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "ButtonOK":
		{
			isPressedYes = true;
			if (m_Price <= PlayerController.GetMoney())
			{
				WebRequest.sInstance.SetIslandDeco(m_Index, m_DecoTimeSec.ToString(), 0);
				break;
			}
			int value = PlayerController.GetMoney() - m_Price;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			dictionary.Add("LostMoney", Mathf.Abs(value));
			UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary);
			break;
		}
		case "ButtonByeBye":
			isPressedYes = false;
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public static IEnumerator OnSuccessSetIslandDeco()
	{
		yield return new WaitForSeconds(0.01f);
		PlayerController.AddMoney(m_Price * -1);
		PlayerController.AddDummyMoney(m_Price * -1);
		WebRequest.sInstance.sendUseMoneyActionLog(m_Price, "Deco_" + m_DecoNameKey);
		FireworksInfoModel fireworksModel = FriendIslandController.GetMyIslandFireworks();
		if (fireworksModel != null)
		{
			fireworksModel.on = true;
			fireworksModel.typeId = m_Index;
			fireworksModel.limit = m_TimeMin * 60;
			FriendIslandIcon icon = MoveFriendIslandDialog.GetMyIsland();
			if (icon != null)
			{
				icon.SetFireworks(fireworksModel);
			}
		}
		UIController.CloseDialog("DialogPreviewIslandDeco");
	}

	public static IEnumerator OnFailedSetIslandDeco()
	{
		yield return new WaitForSeconds(0.01f);
		UIController.CloseDialog("DialogPreviewIslandDeco");
	}

	public override bool IsMoneyEnable()
	{
		return true;
	}
}
