using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishDictionaryDetailDialog : DialogBase
{
	public enum DialogState
	{
		NONE = -1,
		NORMAL_VIEW = 0,
		DICTIONARY_VIEW = 1,
		BAITSHOP_VIEW = 2
	}

	private TextMeshHelper m_NumberText;

	private TextMeshHelper m_NameText;

	private TextMeshHelper m_TipsText;

	private TextMeshHelper m_RecordSizeText;

	private TextMeshHelper m_RecordCountText;

	private TextMeshHelper m_Achieve1Text;

	private TextMeshHelper m_Achieve2Text;

	private TextMeshHelper m_Achieve3Text;

	private exSprite m_Achieve1Sprite;

	private exSprite m_Achieve2Sprite;

	private exSprite m_Achieve3Sprite;

	private GameObject m_AchieveStamp1;

	private GameObject m_AchieveStamp2;

	private GameObject m_AchieveStamp3;

	private Transform m_Stars;

	private exSpriteBorder m_DialogBg;

	private Transform m_FishObject;

	private Transform m_LureText;

	private Transform m_LureBox;

	private exSprite m_FishShadowSprite;

	private Transform m_BubbleParent;

	private SortedList<string, exSprite> m_LureList = new SortedList<string, exSprite>();

	private Color BG_COLOR_CLEAR = new Color(1f, 117f / 128f, 17f / 64f);

	[SerializeField]
	private Vector3[] m_LureTextPos;

	private Transform m_LuresObject;

	protected new void Awake()
	{
		base.Awake();
		m_FishObject = base.transform.Find("PhotoBg/FishSprite");
		m_FishShadowSprite = base.transform.Find("PhotoBg/FishShadow").GetComponent<exSprite>();
		m_NumberText = base.transform.Find("NumberText").GetComponent<TextMeshHelper>();
		m_NameText = base.transform.Find("PhotoBg/NameBg/NameText").GetComponent<TextMeshHelper>();
		m_TipsText = base.transform.Find("DetailBg/TipsText").GetComponent<TextMeshHelper>();
		m_RecordSizeText = base.transform.Find("RecordBg/RecordSizeTitleText/RecordSizeText").GetComponent<TextMeshHelper>();
		m_RecordCountText = base.transform.Find("RecordBg/RecordCountTitleText/RecordCountText").GetComponent<TextMeshHelper>();
		m_Achieve1Text = base.transform.Find("AchieveBg/Achieve_1/AchieveText").GetComponent<TextMeshHelper>();
		m_Achieve2Text = base.transform.Find("AchieveBg/Achieve_2/AchieveText").GetComponent<TextMeshHelper>();
		m_Achieve3Text = base.transform.Find("AchieveBg/Achieve_3/AchieveText").GetComponent<TextMeshHelper>();
		m_Achieve1Sprite = base.transform.Find("AchieveBg/Achieve_1").GetComponent<exSprite>();
		m_Achieve2Sprite = base.transform.Find("AchieveBg/Achieve_2").GetComponent<exSprite>();
		m_Achieve3Sprite = base.transform.Find("AchieveBg/Achieve_3").GetComponent<exSprite>();
		m_LureBox = base.transform.Find("DetailBg/Lures");
		m_AchieveStamp1 = base.transform.Find("AchieveBg/AchieveStamp_1_us").gameObject;
		m_AchieveStamp2 = base.transform.Find("AchieveBg/AchieveStamp_2_us").gameObject;
		m_AchieveStamp3 = base.transform.Find("AchieveBg/AchieveStamp_3_us").gameObject;
		base.transform.Find("AchieveBg/AchieveStamp_1").gameObject.SetActive(false);
		base.transform.Find("AchieveBg/AchieveStamp_2").gameObject.SetActive(false);
		base.transform.Find("AchieveBg/AchieveStamp_3").gameObject.SetActive(false);
		m_LureText = base.transform.Find("DetailBg/LureText");
		m_Stars = base.transform.Find("PhotoBg/Stars");
		m_DialogBg = GetComponent<exSpriteBorder>();
		foreach (Transform item in base.transform.Find("DetailBg/Lures"))
		{
			m_LureList.Add(item.name, item.GetComponent<exSprite>());
		}
		base.transform.Find("RecordBg/RecordSizeTitleText").GetComponent<TextMeshHelper>().SetTextByKeyString("BEST_RECORD", true, string.Empty);
		base.transform.Find("RecordBg/RecordCountTitleText").GetComponent<TextMeshHelper>().SetTextByKeyString("FISHING_COUNT", true, string.Empty);
		m_BubbleParent = base.transform.Find("PhotoBg/Bubbles");
	}

	public void ButtonTap(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "FishSprite":
			break;
		case "AchieveStamp_1":
		case "AchieveStamp_2":
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.FishRating4);
			if (!iButton.GetComponent<Animation>().isPlaying)
			{
				iButton.GetComponent<Animation>().Play("TapStamp");
			}
			break;
		case "AchieveStamp_3":
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.FishRating1);
			if (!iButton.GetComponent<Animation>().isPlaying)
			{
				iButton.GetComponent<Animation>().Play("TapStamp");
			}
			break;
		}
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialogNonAnimation(base.name);
			break;
		}
	}

	protected override void StartOpen()
	{
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (Transform item in m_BubbleParent)
		{
			list.Add(item.gameObject);
		}
		foreach (GameObject item2 in list)
		{
			GameObject gameObject = Object.Instantiate(item2);
			gameObject.SetParent(m_BubbleParent);
			gameObject.SetlocalPosition(item2.transform.localPosition);
			gameObject.SetlocalOneScale();
			gameObject.SetActive(true);
		}
	}

	protected override void Opened()
	{
		CheckTouch();
		UpdateReverb();
		OverLimitCheck();
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		foreach (Transform item in m_BubbleParent)
		{
			if (item.gameObject.activeSelf)
			{
				Object.Destroy(item.gameObject);
			}
		}
		base.gameObject.SetActive(false);
	}

	public void Setup(ItemList fish)
	{
		FishListParam.InnerClass fishParam = FishingController.GetFishParam(fish);
		FishingModel.FishRecord fishRecord = FishingController.GetFishRecord(fish);
		m_NumberText.SetText(string.Empty + GameString.GetString("FISHNUMBER") + " " + string.Format("{0:D3}", fishParam.Id));
		string text = GameString.GetString((fishRecord == null) ? "SECRETTEXT1" : fishParam.Name.ToString());
		m_NameText.GetComponent<TextMesh>().characterSize = ((text.Length <= 10) ? 10 : 8);
		m_NameText.SetText(text);
		SetStarView(fishParam);
		m_TipsText.SetText(GameString.GetString((fishRecord == null) ? "SECRETTEXT2" : (fishParam.Name.ToString() + "_TIPS")));
		m_TipsText.GetComponent<TextMesh>().characterSize = 7f;
		m_NumberText.GetComponent<TextMesh>().characterSize = 7f;
		m_RecordSizeText.SetText((fishRecord == null) ? "---" : string.Format(GameString.GetString("Centimeter"), "<color='#ed7d2a'>" + fishRecord.size + "</color>"));
		m_RecordCountText.SetText(string.Format(GameString.GetString("FISHCOUNT"), "<color='#ed7d2a'>" + ((fishRecord == null) ? "0" : fishRecord.count.ToString()) + "</color>"));
		SetLureView(fishParam);
		ItemListParam.InnerClass itemParam = GameController.GetItemParam(fish);
		if (itemParam != null)
		{
			m_FishObject.GetComponent<exSprite>().CancelLoad();
			SpriteUtility.SetItemSprite(m_FishObject.GetComponent<exSprite>(), fish);
			m_FishObject.GetComponent<exSprite>().LoadDynamicSprite();
			float num = 0f;
			float num2 = 0f;
			num = ((!(m_FishObject.GetComponent<exSprite>().width - m_FishObject.GetComponent<exSprite>().height < 0f)) ? m_FishObject.GetComponent<exSprite>().width : m_FishObject.GetComponent<exSprite>().height);
			if (num == 0f)
			{
				num = 1f;
			}
			num2 = 200f / num;
			m_FishObject.GetComponent<exSprite>().scale = new Vector2(num2, num2);
			m_FishObject.localPosition = new Vector3(0f, (0f - m_FishObject.GetComponent<exSprite>().height) / 4.5f, -10f);
			m_FishObject.localScale = Vector3.one * fishParam.DictionarySizeRate;
			m_FishShadowSprite.CancelLoad();
			SpriteUtility.SetItemSprite(m_FishShadowSprite, fish, ItemMaterialType.SimpleColor);
			m_FishShadowSprite.LoadDynamicSprite();
			m_FishShadowSprite.color = new Color(0.24f, 0.24f, 0.24f);
			m_FishShadowSprite.transform.localScale = Vector3.one * fishParam.DictionarySizeRate;
			m_FishObject.gameObject.SetActive(fishRecord != null);
			m_FishShadowSprite.gameObject.SetActive(fishRecord == null);
			iTween component = m_FishObject.GetComponent<iTween>();
			if (component != null)
			{
				Object.Destroy(component);
			}
		}
		m_Achieve1Text.SetText((fishRecord == null) ? GameString.GetString("SECRETTEXT3") : FishingAchievement.GetAchievementText(fish, 1));
		m_Achieve2Text.SetText((fishRecord == null) ? GameString.GetString("SECRETTEXT3") : FishingAchievement.GetAchievementText(fish, 2));
		m_Achieve3Text.SetText((fishRecord == null) ? GameString.GetString("SECRETTEXT3") : FishingAchievement.GetAchievementText(fish, 3));
		int num3 = 0;
		if (fishRecord != null)
		{
			if (fishRecord.achieve1_state > 0)
			{
				SetAchieve(m_Achieve1Sprite, true);
				num3++;
			}
			else
			{
				SetAchieve(m_Achieve1Sprite, false);
			}
			if (fishRecord.achieve2_state > 0)
			{
				SetAchieve(m_Achieve2Sprite, true);
				num3++;
			}
			else
			{
				SetAchieve(m_Achieve2Sprite, false);
			}
			if (fishRecord.achieve3_state > 0)
			{
				SetAchieve(m_Achieve3Sprite, true);
				num3++;
			}
			else
			{
				SetAchieve(m_Achieve3Sprite, false);
			}
		}
		else
		{
			SetAchieve(m_Achieve1Sprite, false);
			SetAchieve(m_Achieve2Sprite, false);
			SetAchieve(m_Achieve3Sprite, false);
		}
		SetStamp(0);
		m_DialogBg.color = ((num3 != 3) ? Color.white : BG_COLOR_CLEAR);
		StartCoroutine(AfterOpenDialog(fishParam.Name, fishRecord, num3));
	}

	private void SetAchieve(exSprite targetSprite, bool unlocked)
	{
		int indexByName = targetSprite.atlas.GetIndexByName((!unlocked) ? "achieve_off" : "achieve_on");
		targetSprite.SetSprite(targetSprite.atlas, indexByName);
		targetSprite.transform.Find("Light").gameObject.SetActive(unlocked);
	}

	private void SetStamp(int count, bool isAnimate = false)
	{
		m_AchieveStamp1.GetComponent<exSprite>().scale = new Vector2(1.5f, 1.5f);
		m_AchieveStamp1.transform.localEulerAngles = Vector3.zero;
		m_AchieveStamp1.SetActive(count == 1);
		m_AchieveStamp2.GetComponent<exSprite>().scale = new Vector2(1.5f, 1.5f);
		m_AchieveStamp2.transform.localEulerAngles = Vector3.zero;
		m_AchieveStamp2.SetActive(count == 2);
		m_AchieveStamp3.GetComponent<exSprite>().scale = new Vector2(1.5f, 1.5f);
		m_AchieveStamp3.transform.localEulerAngles = Vector3.zero;
		m_AchieveStamp3.SetActive(count == 3);
		if (isAnimate)
		{
			switch (count)
			{
			case 1:
				m_AchieveStamp1.GetComponent<Animation>().Play("FishAchieveStamp");
				break;
			case 2:
				m_AchieveStamp2.GetComponent<Animation>().Play("FishAchieveStamp");
				break;
			case 3:
				m_AchieveStamp3.GetComponent<Animation>().Play("FishAchieveStampSpecial");
				break;
			}
		}
	}

	private void SetStarView(FishListParam.InnerClass fishInfo)
	{
		int num = (int)(m_Stars.childCount - fishInfo.Rare);
		string text = "rare_star_1";
		text = ((num < 3) ? "rare_star_1" : ((num >= 5) ? "rare_star_3" : "rare_star_2"));
		foreach (Transform star in m_Stars)
		{
			int num2 = int.Parse(star.name.Replace("star_", string.Empty));
			exSprite component = star.GetComponent<exSprite>();
			component.SetSprite(component.atlas, component.atlas.GetIndexByName(text));
			component.color = ((num2 >= num) ? new Color(0.26f, 0.26f, 0.26f, 1f) : Color.white);
		}
	}

	private void SetLureView(FishListParam.InnerClass fishInfo)
	{
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<string, exSprite> lure in m_LureList)
		{
			if (num < fishInfo.Bait.Length && fishInfo.Bait[num] != BaitName.NONE)
			{
				lure.Value.CancelLoad();
				SpriteUtility.SetItemSprite(lure.Value, GameController.GetItemNameByName(fishInfo.Bait[num].ToString()));
				lure.Value.LoadDynamicSprite();
				lure.Value.gameObject.SetActive(true);
				num2++;
			}
			else
			{
				lure.Value.gameObject.SetActive(false);
			}
			num++;
		}
		m_LureText.localPosition = new Vector3(-180f, -90f, -9f);
		if (m_LuresObject == null)
		{
			m_LuresObject = base.transform.Find("DetailBg/Lures");
			m_LuresObject.localPosition = new Vector3(0f, -85f, 0f);
		}
		if (num2 > 3)
		{
			m_LuresObject.localScale = new Vector3(0.7f, 0.7f, 1f);
		}
		else
		{
			m_LuresObject.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	private IEnumerator AfterOpenDialog(ItemList fish, FishingModel.FishRecord record, int stampCount)
	{
		if (!IsNew(record))
		{
			SetStamp(stampCount, stampCount >= 3);
		}
		while (GetComponent<Animation>().isPlaying)
		{
			yield return null;
		}
		AchieveRequest(fish, record, stampCount);
		if (record != null)
		{
			iTween.MoveBy(m_FishObject.gameObject, iTween.Hash("y", 15f, "time", 3f, "easetype", "easeInOutQuad", "looptype", "pingpong"));
		}
	}

	private void AchieveRequest(ItemList fish, FishingModel.FishRecord record, int stampCount)
	{
		List<int> list = new List<int>();
		if (!IsNew(record))
		{
			return;
		}
		ItemListParam.InnerClass itemParam = GameController.GetItemParam(fish);
		WebRequest.sInstance.setFishingAchievement(itemParam.ObjectId, record, (FishingAchievementModel result) =>
		{
			if (result.acceptCount > 0)
			{
				UIController.OpenFishingAchieveAcceptDialog(FishingAchieveAcceptDialog.AcceptType.Accept, () =>
				{
					SetStamp(stampCount, true);
				});
			}
			else
			{
				UIController.OpenFishingAchieveAcceptDialog(FishingAchieveAcceptDialog.AcceptType.Exist);
				SetStamp(stampCount);
			}
			record.achieve1_state = result.achieve1;
			record.achieve2_state = result.achieve2;
			record.achieve3_state = result.achieve3;
			FishingController.SetFishRecord(record, fish);
		}, () =>
		{
			UIController.OpenFishingAchieveAcceptDialog(FishingAchieveAcceptDialog.AcceptType.NetworkError);
			SetStamp(stampCount);
		});
	}

	private bool IsNew(FishingModel.FishRecord record)
	{
		if (record == null)
		{
			return false;
		}
		return record.achieve1_state == 1 || record.achieve1_state == 2 || record.achieve2_state == 1 || record.achieve2_state == 2 || record.achieve3_state == 1 || record.achieve3_state == 2;
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
