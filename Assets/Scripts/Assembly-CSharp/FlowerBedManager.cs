using System;
using System.Collections.Generic;
using DynamicAtlas;
using UnityEngine;

public class FlowerBedManager : MonoBehaviour
{
	private enum GrowGrade
	{
		SPROUT = 0,
		LEAVES = 1,
		FLOWER = 2
	}

	public enum GrowState
	{
		NONE = -1,
		GROWING = 0,
		FINISH = 1
	}

	private const float DRAW_LOT_TIME = 1f;

	private const float ANIMATE_MOVE_LATE = 0.2f;

	private const float ANIMATE_PARTICLE_LATE = 0.2f;

	private static readonly string SEED_SPROUT_NAME = "florist_FLORISTSEED";

	private static readonly int GETTABLE_FLOWER_COUT = 1;

	private static readonly int INFLUENCE_MAX_100_NANO_TIME = 600000000;

	public int m_FieldId;

	public ItemList m_ReserveItem = ItemList.NONE;

	public GrowState m_GrowState;

	public ItemList m_GrowItem;

	public float m_GrowTime;

	public long m_PlantTime;

	public float m_ElapsedTime;

	public long m_BloomTime;

	[SerializeField]
	private exSprite m_Texture;

	[SerializeField]
	private GameObject m_Harvest;

	[SerializeField]
	private GameObject[] m_ExpStarList;

	[SerializeField]
	private Vector2[] m_TextureOffsets;

	[SerializeField]
	private LegacyParticleEmitter m_NormalEmitter;

	[SerializeField]
	private LegacyParticleEmitter m_HiNormalEmitter;

	[SerializeField]
	private LegacyParticleEmitter m_RareEmitter;

	[SerializeField]
	private UIFlowerEventAnimation m_UIFlowerEvent;

	private bool m_GrowFlag;

	private float m_DeltaTime;

	private int m_GrowCount;

	private float m_DrawLotTime;

	private float m_ParticleEmitterTime;

	private float m_LuckyExpRate = 0.1f;

	private bool m_FirstActiveFlag;

	private bool m_IsEmitterEnable;

	private static Dictionary<ItemList, HashSet<FlowerBedManager>> m_Item2growingFieldSet = new Dictionary<ItemList, HashSet<FlowerBedManager>>();

	private void Start()
	{
		if (!m_FirstActiveFlag && m_PlantTime != 0L && m_GrowItem != ItemList.NONE)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			m_GrowTime = itemList.Param[(int)m_GrowItem].WaitTime;
			m_GrowFlag = true;
			m_Texture.gameObject.SetActive(true);
			m_Texture.CancelLoad();
			SpriteUtility.SetSpriteFromName(m_Texture, SEED_SPROUT_NAME + "00");
			m_Texture.LoadDynamicSprite();
			m_Texture.transform.localPosition = new Vector3(m_TextureOffsets[0].x, m_TextureOffsets[0].y, m_Texture.transform.localPosition.z);
			m_GrowState = GrowState.GROWING;
		}
	}

	private void Update()
	{
		if (m_GrowFlag)
		{
			Growing();
		}
		if (m_GrowState == GrowState.FINISH)
		{
			DrawLotAnimations();
		}
		if (m_IsEmitterEnable)
		{
			UpdateParticleEmitter();
		}
		if (m_Texture != null && m_Texture.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_Texture);
			m_Texture.GetComponent<Renderer>().enabled = true;
		}
	}

	public void HarvestFlower()
	{
		if (m_GrowState != GrowState.FINISH || !PlayerController.AddItemCount(m_GrowItem, GETTABLE_FLOWER_COUT))
		{
			return;
		}
		if (FlowerBedController.I.IsFirstGet(m_GrowItem))
		{
			UIController.sInstance.OpenNewFlowerDialogRequest(m_GrowItem);
		}
		FlowerBedController.I.AddTotalCount(m_GrowItem);
		if (EventController.IsFlowerPointEventEnable())
		{
			if (FlowerPointEventController.I.IsNewEvent(EventController.FLOWER_POINT_EVENT.key))
			{
				FlowerPointEventController.I.Initialize(EventController.FLOWER_POINT_EVENT.key);
			}
			UIFlowerEventAnimation uIFlowerEventAnimation = UnityEngine.Object.Instantiate(m_UIFlowerEvent);
			uIFlowerEventAnimation.transform.parent = UIController.sInstance.m_EventCurrency.transform;
			Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(base.transform.position);
			uIFlowerEventAnimation.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
			uIFlowerEventAnimation.transform.localPosition = new Vector3(uIFlowerEventAnimation.transform.localPosition.x, uIFlowerEventAnimation.transform.localPosition.y, 1f);
			uIFlowerEventAnimation.RegisterCallback(m_GrowItem, (ItemList item) =>
			{
				FlowerPointEventController.I.AddFlowerPoint(EventController.FLOWER_POINT_EVENT.key, item);
				EventCurrencyCounterManager.sInstance.SetEventCurrencyText(FlowerPointEventController.I.m_SaveData.point.ToString());
				if (FlowerPointEventController.I.IsReachToAchievement(item))
				{
					UIController.sInstance.OpenFlowerPointEventDialogRequest();
					EventObjectsController.I.EnableBoardAction();
					EventObjectsController.I.ShowBalloon();
				}
			});
		}
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_GrowState = GrowState.NONE;
		m_Texture.transform.gameObject.SetActive(false);
		m_ElapsedTime = 0f;
		m_PlantTime = 0L;
		m_GrowTime = 0f;
		m_ReserveItem = ItemList.NONE;
		for (int num = 0; num < m_Harvest.transform.childCount; num++)
		{
			Transform transform = m_Harvest.transform.Find("Crop_" + num);
			if (transform != null)
			{
				transform.GetComponent<FlowerAnimationManager>().SetUIFlower(m_GrowItem);
			}
		}
		if (UnityEngine.Random.value < m_LuckyExpRate && PlayerController.GetLevel() >= 10)
		{
			GameObject gameObject = m_Harvest.transform.Find("fountain").gameObject;
			if (gameObject != null)
			{
				FlowerSeedFountainManager component = gameObject.GetComponent<FlowerSeedFountainManager>();
				component.m_StarList = m_ExpStarList;
				component.m_GrowItem = m_GrowItem;
				gameObject.SetActive(true);
				PlayerController.AddExperience(itemList.Param[(int)m_GrowItem].ExperiencePoint * m_ExpStarList.Length);
			}
		}
		else
		{
			int num2 = UnityEngine.Random.Range(0, 4);
			m_ExpStarList[num2].SetActive(true);
			m_ExpStarList[num2].GetComponent<ExperienceStar>().m_GrowItem = m_GrowItem;
			PlayerController.AddExperience(itemList.Param[(int)m_GrowItem].ExperiencePoint);
		}
		m_GrowItem = ItemList.NONE;
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchHarvesting);
	}

	public void PlantFlowerSeed(string seedName)
	{
		if (m_GrowState == GrowState.NONE)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			m_GrowState = GrowState.GROWING;
			m_GrowItem = (ItemList)(int)Enum.Parse(typeof(ItemList), seedName);
			PlayerController.AddItemCount(m_GrowItem, -1);
			UIController.SetFlowerBedItemCount(m_GrowItem);
			m_Texture.transform.gameObject.SetActive(true);
			m_Texture.CancelLoad();
			SpriteUtility.SetSpriteFromName(m_Texture, SEED_SPROUT_NAME + "00");
			m_Texture.LoadDynamicSprite();
			m_Texture.transform.localPosition = new Vector3(m_TextureOffsets[0].x, m_TextureOffsets[0].y, m_Texture.transform.localPosition.z);
			m_GrowTime = itemList.Param[(int)m_GrowItem].WaitTime;
			m_GrowFlag = true;
			m_PlantTime = GameController.GetNowTime();
			m_BloomTime = 0L;
			_OnSeed();
		}
	}

	private void Growing()
	{
		m_DeltaTime = GameController.GetDiffTime(m_PlantTime);
		m_ElapsedTime = GameController.GetDiffTime(m_PlantTime);
		if (m_DeltaTime < 0f)
		{
			m_PlantTime = GameController.GetNowTime();
		}
		if (m_DeltaTime > m_GrowTime / 2f * (float)(m_GrowCount + 1))
		{
			m_GrowCount++;
			if (IsFlowering(m_GrowCount))
			{
				OnFinishedGrowth();
				return;
			}
			m_Texture.CancelLoad();
			SpriteUtility.SetSpriteFromName(m_Texture, SEED_SPROUT_NAME + string.Format("{0:D2}", m_GrowCount));
			m_Texture.LoadDynamicSprite();
			m_Texture.transform.localPosition = new Vector3(m_TextureOffsets[m_GrowCount].x, m_TextureOffsets[m_GrowCount].y, m_Texture.transform.localPosition.z);
		}
	}

	private void OnFinishedGrowth()
	{
		m_GrowFlag = false;
		m_GrowState = GrowState.FINISH;
		m_DeltaTime = 0f;
		m_GrowCount = 0;
		m_BloomTime = GameController.GetNowTime();
		_OnFinishedGrowth();
		if (FlowerBedSettingsUtil.I.FlowerSeedList.Contains(m_GrowItem))
		{
			if (m_ReserveItem == ItemList.NONE)
			{
				m_GrowItem = FlowerBedSettingsUtil.I.LotFlower(m_GrowItem);
			}
			else
			{
				m_GrowItem = m_ReserveItem;
			}
		}
		m_Texture.CancelLoad();
		SpriteUtility.SetItemSprite(m_Texture, m_GrowItem);
		m_Texture.LoadDynamicSprite();
		m_Texture.GetComponent<Renderer>().enabled = false;
		m_Texture.transform.localPosition = new Vector3(m_TextureOffsets[2].x, m_TextureOffsets[2].y, m_Texture.transform.localPosition.z);
	}

	private void _OnFinishedGrowth()
	{
		ItemList growItem = m_GrowItem;
		HashSet<FlowerBedManager> value;
		if (m_Item2growingFieldSet.TryGetValue(growItem, out value))
		{
			value.Remove(this);
		}
	}

	private ItemList GetInfluenceSeed(ItemList seed)
	{
		foreach (Transform item in GameController.sInstance.m_FlowerBedBox.transform)
		{
			FlowerBedManager component = item.GetComponent<FlowerBedManager>();
			if (component != null && component.m_GrowState == GrowState.FINISH && GameController.GetNowTime() - component.m_BloomTime < INFLUENCE_MAX_100_NANO_TIME && FlowerBedSettingsUtil.I.FlowerList.Contains(component.m_GrowItem))
			{
				return component.m_GrowItem;
			}
		}
		return ItemList.NONE;
	}

	public void SkipTime()
	{
		if (m_GrowFlag)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			m_PlantTime = GameController.GetNowTime() - (long)itemList.Param[(int)m_GrowItem].WaitTime * 10000000;
		}
	}

	public void SkipTimeAll()
	{
		foreach (Transform item in GameController.sInstance.m_FlowerBedBox.transform)
		{
			FlowerBedManager component = item.GetComponent<FlowerBedManager>();
			if (component != null && component.m_GrowItem.ToString() == m_GrowItem.ToString())
			{
				component.SkipTime();
			}
		}
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby)
	{
		int num = 0;
		if (isSkipAll)
		{
			foreach (Transform item in GameController.sInstance.m_FlowerBedBox.transform)
			{
				FlowerBedManager component = item.GetComponent<FlowerBedManager>();
				if (component != null && m_GrowItem.ToString() == component.m_GrowItem.ToString())
				{
					int remainingTime = component.GetRemainingTime();
					if (remainingTime > 0)
					{
						num++;
					}
				}
			}
		}
		else
		{
			num = 1;
		}
		string itemName = m_GrowItem.ToString();
		string facility = ItemList.FLOWERBED.ToString();
		WebRequest.sInstance.sendSkiptimeActionLog(UseRubyType.skiptime_flowers.ToString(), itemName, facility, num, useRuby);
	}

	public int GetRemainingTime()
	{
		if (m_GrowState == GrowState.NONE)
		{
			return 0;
		}
		return (int)(m_GrowTime - m_ElapsedTime);
	}

	private void DrawLotAnimations()
	{
		m_DrawLotTime += Time.deltaTime;
		if (!(1f < m_DrawLotTime))
		{
			return;
		}
		m_DrawLotTime = 0f;
		float value = UnityEngine.Random.value;
		if (value < 0.2f)
		{
			base.transform.Find("Texture").GetComponent<Animation>().Play("MoveCrops_0");
		}
		if (value < 0.2f)
		{
			m_IsEmitterEnable = true;
			m_ParticleEmitterTime = 0f;
			switch (FlowerBedSettings.FLOWER_MATERIAL[m_GrowItem].Rank)
			{
			case FlowerBedSettingsBase.RANK.NORMAL:
				m_NormalEmitter.emit = true;
				break;
			case FlowerBedSettingsBase.RANK.HIGH_NORMAL:
				m_HiNormalEmitter.emit = true;
				break;
			case FlowerBedSettingsBase.RANK.RARE:
				m_RareEmitter.emit = true;
				break;
			}
		}
	}

	private void UpdateParticleEmitter()
	{
		m_ParticleEmitterTime += Time.deltaTime;
		if (3f <= m_ParticleEmitterTime)
		{
			m_NormalEmitter.emit = false;
		}
		if (5f <= m_ParticleEmitterTime)
		{
			m_HiNormalEmitter.emit = false;
		}
		if (10f <= m_ParticleEmitterTime)
		{
			m_RareEmitter.emit = false;
			m_IsEmitterEnable = false;
		}
	}

	public void NotActiveHarvest()
	{
		base.transform.gameObject.SetActive(false);
	}

	public static void ResetStaticValues()
	{
		m_Item2growingFieldSet.Clear();
	}

	private void _OnSeed()
	{
		_OnSeed(this);
	}

	private static void _RegisterFieldManager(FlowerBedManager field)
	{
		ItemList growItem = field.m_GrowItem;
		HashSet<FlowerBedManager> value;
		if (!m_Item2growingFieldSet.TryGetValue(growItem, out value))
		{
			value = new HashSet<FlowerBedManager>();
			m_Item2growingFieldSet.Add(growItem, value);
		}
		value.Add(field);
	}

	private static void _OnSeed(FlowerBedManager field)
	{
		_RegisterFieldManager(field);
		CatController.FlowerBedGrow(field.transform.localPosition, field.m_GrowItem);
	}

	public static void ReloadFieldList()
	{
		HashSet<ItemList> hashSet = new HashSet<ItemList>();
		foreach (Transform item in GameController.sInstance.m_FlowerBedBox.transform)
		{
			FlowerBedManager component = item.GetComponent<FlowerBedManager>();
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			int growItem = (int)component.m_GrowItem;
			if (growItem >= 0 && itemList.Param.Length > growItem && (float)GameController.GetDiffTime(component.m_PlantTime) < itemList.Param[growItem].WaitTime)
			{
				_RegisterFieldManager(component);
				hashSet.Add(component.m_GrowItem);
			}
		}
		foreach (ItemList item2 in hashSet)
		{
			CatController.ResumeFlowerBedGrow(item2);
		}
	}

	public static HashSet<FlowerBedManager> GetGrowingField(ItemList type)
	{
		HashSet<FlowerBedManager> value;
		if (!m_Item2growingFieldSet.TryGetValue(type, out value))
		{
			return null;
		}
		return value;
	}

	private bool IsFlowering(int growCount)
	{
		return growCount == 2;
	}
}
