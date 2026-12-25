using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FisheryResultDialog : MonoBehaviour
{
	private static FisheryResultDialog _sInstance;

	[SerializeField]
	private Color32 m_BgColor = new Color(255f, 255f, 255f, 255f);

	[SerializeField]
	private Color32 m_InnerColor = new Color(255f, 255f, 255f, 255f);

	[SerializeField]
	private Color32 m_RareBgColor = new Color(255f, 255f, 255f, 255f);

	[SerializeField]
	private Color32 m_RareInnerColor = new Color(255f, 255f, 255f, 255f);

	[SerializeField]
	private List<FishRare> m_BgRareList;

	[SerializeField]
	private Color32 m_SuperRareBgColor = new Color(255f, 255f, 255f, 255f);

	[SerializeField]
	private Color32 m_SuperRareInnerColor = new Color(255f, 255f, 255f, 255f);

	[SerializeField]
	private List<FishRare> m_BgSuperRareList;

	[SerializeField]
	private GameObject getIcon;

	[SerializeField]
	private GameObject richGetIcon;

	[SerializeField]
	private GameObject m_RareLight;

	[SerializeField]
	private GameObject m_UIExpFishPrefab;

	public Material[] m_usedMaterial;

	private Dictionary<string, ItemList> m_ItemButtonList = new Dictionary<string, ItemList>();

	private int m_Page;

	private int m_AllSpriteCount;

	private bool m_HasExpAnimationStarted;

	private Vector3[] buttonPosition_6 = new Vector3[6]
	{
		new Vector3(-240f, 100f, 0f),
		new Vector3(0f, 100f, 0f),
		new Vector3(240f, 100f, 0f),
		new Vector3(-240f, -150f, 0f),
		new Vector3(0f, -150f, 0f),
		new Vector3(240f, -150f, 0f)
	};

	private Vector3[] buttonPosition_5 = new Vector3[5]
	{
		new Vector3(-240f, 100f, 0f),
		new Vector3(0f, 100f, 0f),
		new Vector3(240f, 100f, 0f),
		new Vector3(-120f, -150f, 0f),
		new Vector3(120f, -150f, 0f)
	};

	private Vector3[] buttonPosition_4 = new Vector3[4]
	{
		new Vector3(-120f, 100f, 0f),
		new Vector3(120f, 100f, 0f),
		new Vector3(-120f, -150f, 0f),
		new Vector3(120f, -150f, 0f)
	};

	private Vector3[] buttonPosition_3 = new Vector3[3]
	{
		new Vector3(-240f, 0f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(240f, 0f, 0f)
	};

	private Vector3[] buttonPosition_2 = new Vector3[2]
	{
		new Vector3(-150f, 0f, 0f),
		new Vector3(150f, 0f, 0f)
	};

	private Vector3[] buttonPosition_1 = new Vector3[1]
	{
		new Vector3(0f, 0f, 0f)
	};

	private Vector3 buttonSize_2 = new Vector3(1.3f, 1.3f, 1.3f);

	private Vector3 buttonSize_6 = new Vector3(1f, 1f, 1f);

	private Dictionary<ItemList, int> m_GetFishList = new Dictionary<ItemList, int>();

	private Dictionary<int, bool> m_IsRareFish = new Dictionary<int, bool>();

	private Dictionary<int, FishRare> m_RarerityFish = new Dictionary<int, FishRare>();

	private Dictionary<int, bool> m_IsNewFish = new Dictionary<int, bool>();

	private Dictionary<int, bool> m_IsAchieve = new Dictionary<int, bool>();

	private Dictionary<ItemList, FishingModel.FishRecord> m_FishAchieveList = new Dictionary<ItemList, FishingModel.FishRecord>();

	private int m_GetCount;

	public static FisheryResultDialog sInstance
	{
		get
		{
			if (_sInstance == null)
			{
				_sInstance = GameObject.Find("UI").transform.Find("FisheryResultDialog").GetComponent<FisheryResultDialog>();
			}
			return _sInstance;
		}
	}

	private void Awake()
	{
		m_AllSpriteCount = base.transform.Find("Menu/FrontPage").childCount;
	}

	public Color GetRareColor(FishRare rare)
	{
		if (m_BgRareList != null && m_BgRareList.Contains(rare))
		{
			return m_RareInnerColor;
		}
		if (m_BgSuperRareList != null && m_BgSuperRareList.Contains(rare))
		{
			return m_SuperRareInnerColor;
		}
		return m_InnerColor;
	}

	public Color GetRareBgColor(FishRare rare)
	{
		if (m_BgRareList != null && m_BgRareList.Contains(rare))
		{
			return m_RareBgColor;
		}
		if (m_BgSuperRareList != null && m_BgSuperRareList.Contains(rare))
		{
			return m_SuperRareBgColor;
		}
		return m_BgColor;
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			if (!m_HasExpAnimationStarted)
			{
				FisheryManager.sInstance.StartAddExpNonAnimation((int)Mathf.Floor((float)m_GetCount * FisherySettings.FISHERY_EXP_RATE), m_UIExpFishPrefab);
			}
			CloseUI();
			FisheryManager.sInstance.SetState(FisheryManager.FisheryState.END);
			FisheryManager.sInstance.m_DeliverableItems.Clear();
			FisheryManager.sInstance.SetDeliverables();
			UIController.sInstance.HideFisheryClackerParticle();
			break;
		case "AddPage":
			AddPage();
			break;
		case "DegPage":
			DegPage();
			break;
		}
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		if (m_ItemButtonList.ContainsKey(iButton.name))
		{
			ItemList itemList = m_ItemButtonList[iButton.name];
			if (FisheryManager.sInstance.m_DeliverableData.ContainsKey(itemList))
			{
				UIFisheryResult.sInstance.gameObject.SetActive(true);
				UIFisheryResult.sInstance.SetUp(itemList, FisheryManager.sInstance.m_DeliverableData[itemList]);
			}
		}
	}

	public void CloseUI()
	{
		if (base.gameObject.activeSelf)
		{
			_UnloadTexture();
		}
		foreach (KeyValuePair<ItemList, FishingModel.FishRecord> fishAchieve in m_FishAchieveList)
		{
			FishingController.SetFishRecord(fishAchieve.Value, fishAchieve.Key);
		}
		m_FishAchieveList.Clear();
		if (base.gameObject.activeSelf)
		{
			GameCamera.StopTracking();
			UIController.SetFishingUI(false);
			m_ItemButtonList.Clear();
			base.gameObject.SetActive(false);
			if (!TutorialController.IsTutorialEnd("LetsFishery"))
			{
				Tutorial_LetsFishery.OnCloseResult();
			}
		}
	}

	private void AddPage()
	{
		if (FishingController.sInstance.m_RodList.Count < m_AllSpriteCount * (m_Page + 1))
		{
			m_Page = 0;
		}
		else
		{
			m_Page++;
		}
		SetDialog();
	}

	private void DegPage()
	{
		if (m_Page - 1 < 0)
		{
			m_Page = FishingController.sInstance.m_RodList.Count % m_AllSpriteCount - 1;
		}
		else
		{
			m_Page--;
		}
		SetDialog();
	}

	public void SetDialog(bool resetUIStyle = true)
	{
		GameCamera.StartTrackingWithDetail(FisheryController.sInstance.m_Bollard.transform, new Vector2(3f, 8f), 5f, 10f);
		UIController.SetFishingUI(true);
		base.gameObject.SetActive(true);
		_LoadTexture();
		Transform transform = sInstance.transform.Find("Menu");
		int num = 0;
		int num2 = m_Page * m_AllSpriteCount;
		if (resetUIStyle)
		{
			m_ItemButtonList.Clear();
			m_GetFishList.Clear();
			m_IsRareFish.Clear();
			m_RarerityFish.Clear();
			m_IsNewFish.Clear();
			m_IsAchieve.Clear();
			m_GetCount = 0;
		}
		WebRequest.sInstance.sendFisheryActionLog(FishingController.GetLevel(), FisheryController.sInstance.m_UsingBoat, FisheryController.sInstance.m_UsingRoute, FisheryManager.sInstance.m_DeliverableItems);
		foreach (KeyValuePair<ItemList, int> deliverableItem in FisheryManager.sInstance.m_DeliverableItems)
		{
			if (num2 <= 0)
			{
				Transform transform2 = transform.Find("FrontPage/Result_" + num);
				FishListParam.InnerClass fishParam = FishingController.GetFishParam(deliverableItem.Key);
				ItemIconSprite component = transform2.Find("Inner/Item").GetComponent<ItemIconSprite>();
				component.SetSprite(deliverableItem.Key);
				component.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				ItemIconSprite component2 = transform2.Find("Inner/Mask").GetComponent<ItemIconSprite>();
				component2.SetSpriteSimpleColor(deliverableItem.Key);
				component2.SetColor(new Color(0.33f, 0.33f, 0.33f, 1f));
				TextMeshHelper component3 = transform2.Find("Name").GetComponent<TextMeshHelper>();
				component3.SetTextByKeyString(deliverableItem.Key.ToString(), true, string.Empty);
				TextMeshHelper component4 = transform2.Find("Count").GetComponent<TextMeshHelper>();
				component4.SetText(deliverableItem.Value.ToString());
				GameObject gameObject = transform2.Find("New").gameObject;
				gameObject.SetActive(false);
				m_IsNewFish[num] = false;
				if (fishParam != null)
				{
					FishingModel.FishRecord value = new FishingModel.FishRecord();
					if (FishingController.sInstance.m_FishRecordList.TryGetValue(deliverableItem.Key.ToString(), out value))
					{
						if (value.count == 1)
						{
							m_IsNewFish[num] = true;
						}
					}
					else
					{
						m_IsNewFish[num] = true;
					}
				}
				if (m_BgRareList != null && m_BgRareList.Contains(fishParam.Rare))
				{
					transform2.Find("BackLight").gameObject.SetActive(true);
					transform2.Find("RareLight").gameObject.SetActive(false);
					exSpriteBorder component5 = transform2.GetComponent<exSpriteBorder>();
					component5.color = m_RareBgColor;
					exSpriteBorder component6 = transform2.transform.Find("Inner").GetComponent<exSpriteBorder>();
					component6.color = m_RareInnerColor;
					m_IsRareFish.Add(num, true);
				}
				else if (m_BgSuperRareList != null && m_BgSuperRareList.Contains(fishParam.Rare))
				{
					transform2.Find("BackLight").gameObject.SetActive(true);
					transform2.Find("RareLight").gameObject.SetActive(true);
					exSpriteBorder component7 = transform2.GetComponent<exSpriteBorder>();
					component7.color = m_SuperRareBgColor;
					exSpriteBorder component8 = transform2.transform.Find("Inner").GetComponent<exSpriteBorder>();
					component8.color = m_SuperRareInnerColor;
					m_IsRareFish.Add(num, true);
				}
				else
				{
					transform2.Find("BackLight").gameObject.SetActive(false);
					transform2.Find("RareLight").gameObject.SetActive(false);
					exSpriteBorder component9 = transform2.GetComponent<exSpriteBorder>();
					component9.color = m_BgColor;
					exSpriteBorder component10 = transform2.transform.Find("Inner").GetComponent<exSpriteBorder>();
					component10.color = m_InnerColor;
					m_IsRareFish.Add(num, false);
				}
				m_RarerityFish.Add(num, fishParam.Rare);
				if (FisheryManager.sInstance.m_richLevel > 0)
				{
					if (m_RareLight != null)
					{
						m_RareLight.SetActive(true);
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BoatResultRich);
				}
				else
				{
					if (m_RareLight != null)
					{
						m_RareLight.SetActive(false);
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BoatResult);
				}
				FishingModel.FishRecord fishRecord = FishingController.GetFishRecord(deliverableItem.Key);
				exSprite component11 = transform2.Find("Achieve").GetComponent<exSprite>();
				component11.gameObject.SetActive(false);
				m_IsAchieve.Add(num, false);
				if (fishRecord != null)
				{
					FishingModel.FishRecord fishRecord2 = fishRecord.Copy();
					if (fishRecord2.achieve1_state == 1 || fishRecord2.achieve2_state == 1 || fishRecord2.achieve3_state == 1)
					{
						m_IsAchieve[num] = true;
						fishRecord2.achieve1_state = ((fishRecord2.achieve1_state != 1) ? fishRecord2.achieve1_state : 2);
						fishRecord2.achieve2_state = ((fishRecord2.achieve2_state != 1) ? fishRecord2.achieve2_state : 2);
						fishRecord2.achieve3_state = ((fishRecord2.achieve3_state != 1) ? fishRecord2.achieve3_state : 2);
						m_FishAchieveList.Add(deliverableItem.Key, fishRecord2);
					}
				}
				m_GetCount += deliverableItem.Value;
				FishingController.sInstance.AddExp(fishParam.Exp * deliverableItem.Value);
				m_ItemButtonList.Add(transform2.name, deliverableItem.Key);
				num++;
			}
			else
			{
				num2--;
			}
		}
		if (resetUIStyle)
		{
			for (int i = 0; i < m_AllSpriteCount; i++)
			{
				Transform transform3 = transform.Find("FrontPage/Result_" + i);
				if (!(transform3 != null))
				{
					continue;
				}
				Vector3 localPosition = Vector3.zero;
				if (i < num)
				{
					switch (num)
					{
					case 6:
						localPosition = buttonPosition_6[i];
						break;
					case 5:
						localPosition = buttonPosition_5[i];
						break;
					case 4:
						localPosition = buttonPosition_4[i];
						break;
					case 3:
						localPosition = buttonPosition_3[i];
						break;
					case 2:
						localPosition = buttonPosition_2[i];
						break;
					case 1:
						localPosition = buttonPosition_1[i];
						break;
					}
				}
				Vector3 zero = Vector3.zero;
				if (i < num)
				{
					switch (num)
					{
					case 3:
					case 4:
					case 5:
					case 6:
						zero = buttonSize_6;
						break;
					case 1:
					case 2:
						zero = buttonSize_2;
						break;
					}
				}
				transform3.localPosition = localPosition;
				transform3.localScale = zero;
				transform3.gameObject.SetActive(false);
			}
			getIcon.SetActive(false);
			richGetIcon.SetActive(false);
		}
		if (resetUIStyle && base.transform.localScale != new Vector3(1f, 1f, 1f))
		{
			base.transform.Find("Menu").GetComponent<Animation>()["OpenPopUp"].time = 0f;
			base.transform.Find("Menu").GetComponent<Animation>().Play("OpenPopUp");
		}
		if (resetUIStyle)
		{
			m_HasExpAnimationStarted = false;
			StartCoroutine(DisplayItems(num));
		}
	}

	private IEnumerator DisplayItems(int counter)
	{
		Transform menu = sInstance.transform.Find("Menu");
		float waitTime = 0.5f;
		yield return new WaitForSeconds(0.3f);
		List<Transform> results = new List<Transform>();
		for (int i = 0; i < m_AllSpriteCount; i++)
		{
			Transform item = menu.Find("FrontPage/Result_" + i);
			if (item != null)
			{
				if (i < counter)
				{
					results.Add(item);
				}
				item.gameObject.SetActive(false);
				yield return null;
			}
		}
		string animName = "FisheryResultPanel";
		switch (results.Count)
		{
		case 1:
		case 2:
			animName = "FisheryResultPanel_big";
			break;
		}
		foreach (Transform result in results)
		{
			result.localPosition = new Vector3(result.localPosition.x, result.localPosition.y, -2f);
			result.gameObject.SetActive(true);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BoatResultFish);
			result.GetComponent<Animation>().Play(animName);
			GameObject Item = result.transform.Find("Inner/Item").gameObject;
			GameObject Stars = result.transform.Find("Stars").gameObject;
			GameObject Name = result.transform.Find("Name").gameObject;
			GameObject Count = result.transform.Find("Count").gameObject;
			GameObject newIcon = result.Find("New").gameObject;
			Stars.transform.localScale = Vector3.zero;
			Name.transform.localScale = Vector3.zero;
			Count.transform.localScale = Vector3.zero;
			yield return new WaitForSeconds(0.2f);
			result.localPosition = new Vector3(result.localPosition.x, result.localPosition.y, -1f);
		}
		yield return new WaitForSeconds(0.2f);
		for (int j = 0; j < results.Count; j++)
		{
			results[j].localPosition = new Vector3(results[j].localPosition.x, results[j].localPosition.y, -2f);
			GameObject Item2 = results[j].transform.Find("Inner/Item").gameObject;
			GameObject Mask = results[j].transform.Find("Inner/Mask").gameObject;
			GameObject Stars2 = results[j].transform.Find("Stars").gameObject;
			GameObject Name2 = results[j].transform.Find("Name").gameObject;
			GameObject Count2 = results[j].transform.Find("Count").gameObject;
			GameObject newIcon2 = results[j].Find("New").gameObject;
			GameObject AchieveIcon = results[j].Find("Achieve").gameObject;
			animName = "FisheryRarePop";
			switch (results.Count)
			{
			case 1:
			case 2:
				animName = "FisheryRarePop_big";
				break;
			}
			if (m_IsRareFish[j])
			{
				results[j].GetComponent<Animation>().Play(animName);
			}
			yield return new WaitForSeconds(0.1f);
			SetRareStarStyle(Stars2.transform, m_RarerityFish[j]);
			StartCoroutine(_ShowFish(Mask.GetComponent<exSprite>()));
			Count2.GetComponent<Animation>().Play();
			yield return new WaitForSeconds(0.05f);
			if (m_IsNewFish[j])
			{
				newIcon2.SetActive(true);
			}
			if (m_IsAchieve[j])
			{
				AchieveIcon.gameObject.SetActive(true);
				AchieveIcon.GetComponent<Animation>().Play("AchieveIconGetAnim");
				yield return new WaitForSeconds(0.1f);
			}
			if (m_IsRareFish[j])
			{
				yield return new WaitForSeconds(0.3f);
			}
			else
			{
				yield return new WaitForSeconds(0.3f);
			}
			results[j].localPosition = new Vector3(results[j].localPosition.x, results[j].localPosition.y, -1f);
		}
		if (FisheryManager.sInstance.m_richLevel <= 0)
		{
			getIcon.SetActive(true);
			yield return new WaitForSeconds(0.2f);
		}
		else
		{
			richGetIcon.SetActive(true);
			UIController.sInstance.ShowFisheryClackerParticle();
			yield return new WaitForSeconds(0.35f);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.FishAchievementSuccess);
		}
		yield return null;
		m_HasExpAnimationStarted = true;
		FisheryManager.sInstance.StartAddExpAnimation((int)Mathf.Floor((float)m_GetCount * FisherySettings.FISHERY_EXP_RATE), m_UIExpFishPrefab);
	}

	private void SetRareStarStyle(Transform stars, FishRare rarerity)
	{
		int num = (int)(stars.childCount - rarerity);
		string text = "rare_star_1";
		foreach (Transform star in stars)
		{
			int num2 = int.Parse(star.name.Replace("star_", string.Empty));
			exSprite component = star.GetComponent<exSprite>();
			component.SetSprite(component.atlas, component.atlas.GetIndexByName(text));
			component.color = ((num2 >= num) ? new Color(0.35f, 0.22f, 0.05f, 1f) : Color.white);
		}
		text = ((num < 3) ? "rare_star_1" : ((num >= 5) ? "rare_star_3" : "rare_star_2"));
		stars.localScale = Vector3.one;
		stars.GetComponent<Animation>().Play();
		foreach (Transform star2 in stars)
		{
			int num3 = int.Parse(star2.name.Replace("star_", string.Empty));
			exSprite component2 = star2.GetComponent<exSprite>();
			component2.SetSprite(component2.atlas, component2.atlas.GetIndexByName(text));
			component2.color = ((num3 >= num) ? new Color(0.35f, 0.22f, 0.05f, 1f) : Color.white);
		}
	}

	private IEnumerator _ShowFish(exSprite sprite)
	{
		float timeCount = 0f;
		float time = 0.3f;
		while (timeCount <= time)
		{
			sprite.color = Color.Lerp(new Color(0.33f, 0.33f, 0.33f, 1f), new Color(1f, 1f, 1f, 0f), timeCount / time);
			timeCount += Time.deltaTime;
			yield return null;
		}
	}

	protected void _LoadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Retain(material);
		}
	}

	protected void _UnloadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Release(material);
		}
	}
}
