using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FishDictionaryDialog : DialogBase
{
	public enum DialogState
	{
		NONE = -1,
		NORMAL_VIEW = 0,
		DICTIONARY_VIEW = 1,
		BAITSHOP_VIEW = 2
	}

	public GameObject m_PhotoObject;

	private List<GameObject> m_ChachedPhotoList = new List<GameObject>();

	private Color PHOTO_BG_NORMAL = Color.white;

	private Color PHOTO_BG_COMPLEATE = new Color(1f, 117f / 128f, 17f / 64f);

	private static string p00 = ItemList.FISHFISHMADAKO.ToString();

	private static string p01 = ItemList.FISHFISHROBSTER.ToString();

	private static string p02 = ItemList.FISHFISHISEEBI.ToString();

	private static string p03 = ItemList.FISHFISHMANBO.ToString();

	private static string p04 = ItemList.FISHFISHMADAI.ToString();

	private static string p05 = ItemList.FISHFISHKIHADAMAGURO.ToString();

	private static string p06 = ItemList.FISHFISHISHIDAI.ToString();

	private static string p07 = ItemList.FISHFISHYOSHIKIRIZAME.ToString();

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "Photo":
		{
			ItemListParam.InnerClass item;
			if (GameController.TryGetItemByName(iButton.transform.parent.name, out item))
			{
				UIController.OpenDialogFishDictionaryDetail(item.ObjectName);
				FishingModel.FishRecord fishRecord = FishingController.GetFishRecord(item.ObjectName);
				if (fishRecord != null)
				{
					fishRecord.isNew = false;
					FishingController.SetFishRecord(fishRecord, item.ObjectName);
				}
				iButton.transform.Find("New").gameObject.SetActive(false);
			}
			break;
		}
		case "CloseButton":
			UIController.CloseDialogNonAnimation(base.name);
			break;
		}
	}

	public void BeforeAction()
	{
	}

	protected override void StartOpen()
	{
		StartCoroutine(CreateDictionary());
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(1f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().StopAllSE();
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_FishDictionary_DL);
		});
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
		GameController.CameraFarOff();
	}

	protected override void Opened()
	{
		CheckTouch();
		UpdateReverb();
		OverLimitCheck();
	}

	protected override void StartClose()
	{
		GameController.CameraFarOn();
		FishDictionaryObject.Check();
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(1f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().StopAllSE();
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_Game_DL);
		});
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		base.gameObject.SetActive(false);
	}

	public static Vector2 GetFishSize(string fishName)
	{
		Vector2 result = new Vector2(1.5f, 1.5f);
		if (fishName.Equals(p00))
		{
			result = new Vector2(1f, 1f);
		}
		if (fishName.Equals(p01))
		{
			result = new Vector2(1f, 1f);
		}
		if (fishName.Equals(p02))
		{
			result = new Vector2(1f, 1f);
		}
		if (fishName.Equals(p03))
		{
			result = new Vector2(1f, 1f);
		}
		if (fishName.Equals(p04))
		{
			result = new Vector2(1f, 1f);
		}
		if (fishName.Equals(p05))
		{
			result = new Vector2(1f, 1f);
		}
		if (fishName.Equals(p06))
		{
			result = new Vector2(1f, 1f);
		}
		if (fishName.Equals(p07))
		{
			result = new Vector2(1f, 1f);
		}
		return result;
	}

	private IEnumerator CreateDictionary()
	{
		FishListParam.InnerClass[] list = GameController.sInstance.m_FishList.Param;
		float[] rowPosList = new float[5] { -500f, -250f, 0f, 250f, 500f };
		int colCount = -1;
		float colHeight = -320f;
		Vector3 firstPos = new Vector3(0f, -30f, 0f);
		int allFishCount = 0;
		int getFishCount = 0;
		int allAchieveCount = 0;
		int getAchieveCount = 0;
		Transform lines = base.transform.Find("BgBase/Scroller/Lines");
		GameObject line = lines.Find("Line").gameObject;
		Vector3 startPos = line.transform.localPosition;
		bool isFirst = m_ChachedPhotoList.Count == 0;
		foreach (FishListParam.InnerClass fish in from c in list
			where c.Id > 0
			orderby c.Id
			select c)
		{
			if (allFishCount % 5 == 0)
			{
				if (isFirst)
				{
					for (int i = 1; i <= 6; i++)
					{
						GameObject lineClone = Object.Instantiate(line);
						lineClone.SetParent(lines);
						lineClone.SetlocalPosition(startPos + new Vector3(0f, -80f * (float)(colCount * 6 + i), 0f));
						lineClone.SetlocalOneScale();
					}
				}
				colCount++;
				yield return 1;
			}
			GameObject photo = m_ChachedPhotoList.FirstOrDefault((GameObject c) => c.name == fish.Name.ToString());
			exSprite sprite = null;
			if (photo == null)
			{
				photo = Object.Instantiate(m_PhotoObject);
				photo.name = fish.Name.ToString();
				photo.transform.parent = m_ScrollObj.transform;
				photo.transform.localPosition = new Vector3(rowPosList[(fish.Id - 1) % 5], (float)colCount * colHeight, -1f) + firstPos;
				photo.transform.localScale = Vector3.one;
				ButtonManager btn = photo.transform.Find("Photo").GetComponent<ButtonManager>();
				btn.CallBackClass = base.gameObject;
				sprite = btn.transform.Find("Fish").GetComponent<exSprite>();
				if (sprite != null)
				{
					sprite.scale = GetFishSize(photo.name);
				}
				m_ChachedPhotoList.Add(photo);
			}
			photo.transform.Find("NumberBase/Number").GetComponent<TextMeshHelper>().SetText(string.Format("{0:D3}", fish.Id));
			exSprite fishSprite = photo.transform.Find("Photo/Fish").GetComponent<exSprite>();
			if (FishingController.GetFishRecord(fish.Name) != null)
			{
				fishSprite.color = Color.white;
				getFishCount++;
				SpriteUtility.SetItemSprite(fishSprite, fish.Name);
			}
			else
			{
				fishSprite.color = new Color(0.24f, 0.24f, 0.24f, 1f);
				SpriteUtility.SetItemSprite(fishSprite, fish.Name, ItemMaterialType.SimpleColor);
			}
			photo.SetActive(true);
			FishingModel.FishRecord record = FishingController.GetFishRecord(fish.Name);
			int thisAchieveCount = 0;
			if (record != null)
			{
				SetAchieveView(photo.transform.Find("Photo/Achieve_1"), record.achieve1_state > 0);
				thisAchieveCount += ((record.achieve1_state > 0) ? 1 : 0);
				SetAchieveView(photo.transform.Find("Photo/Achieve_2"), record.achieve2_state > 0);
				thisAchieveCount += ((record.achieve2_state > 0) ? 1 : 0);
				SetAchieveView(photo.transform.Find("Photo/Achieve_3"), record.achieve3_state > 0);
				thisAchieveCount += ((record.achieve3_state > 0) ? 1 : 0);
			}
			else
			{
				SetAchieveView(photo.transform.Find("Photo/Achieve_1"), false);
				SetAchieveView(photo.transform.Find("Photo/Achieve_2"), false);
				SetAchieveView(photo.transform.Find("Photo/Achieve_3"), false);
			}
			getAchieveCount += thisAchieveCount;
			allAchieveCount += 3;
			photo.transform.Find("Photo/New").gameObject.SetActive(IsNew(record));
			photo.transform.Find("Photo").GetComponent<exSpriteBorder>().color = ((thisAchieveCount < 3) ? PHOTO_BG_NORMAL : PHOTO_BG_COMPLEATE);
			photo.transform.Find("MainLight").gameObject.SetActive(thisAchieveCount >= 3);
			allFishCount++;
		}
		SetLimit(0f - (float)colCount * colHeight + firstPos.y);
		m_ScrollObj.transform.Find("AllCount/Fish/CountText").GetComponent<TextMeshHelper>().SetText("<color='#50ffff'>" + getFishCount + "</color>/" + allFishCount);
		m_ScrollObj.transform.Find("AllCount/Achieve/CountText").GetComponent<TextMeshHelper>().SetText("<color='#ffff00'>" + getAchieveCount + "</color>/" + allAchieveCount);
	}

	private void SetAchieveView(Transform target, bool view)
	{
		exSprite component = target.GetComponent<exSprite>();
		int indexByName = component.atlas.GetIndexByName((!view) ? "achieve_off" : "achieve_on");
		component.SetSprite(component.atlas, indexByName);
		target.Find("Light").gameObject.SetActive(view);
	}

	private bool IsNew(FishingModel.FishRecord record)
	{
		if (record == null)
		{
			return false;
		}
		return record.achieve1_state == 1 || record.achieve1_state == 2 || record.achieve2_state == 1 || record.achieve2_state == 2 || record.achieve3_state == 1 || record.achieve3_state == 2 || record.isNew;
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
