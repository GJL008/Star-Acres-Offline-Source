using System;
using System.Collections.Generic;
using UnityEngine;

public class FieldManager : MonoBehaviour
{
	public enum FieldState
	{
		NONE = -1,
		GROWING = 0,
		FINISH = 1
	}

	public FieldState m_State;

	public exSprite m_Texture;

	public GameObject m_Harvest;

	public int m_FieldId;

	private int m_Index;

	public float m_GrowTime;

	public bool m_GrowFlag;

	public float m_DeltaTime;

	public float m_FixedTime;

	private int m_GrowCount;

	private float m_CheckAnimationTime;

	private float m_StarAnimationTime;

	public ItemList m_GrowItem;

	public LegacyParticleEmitter m_StarEmitter;

	private float m_LuckyExpRate = 0.1f;

	public GameObject[] m_ExpStarList;

	private float m_ParticleRate = 0.2f;

	private bool m_FirstActiveFlag;

	private bool m_EmittionFlag;

	public long m_PlantTime;

	private static Dictionary<ItemList, HashSet<FieldManager>> item2growingFieldSet = new Dictionary<ItemList, HashSet<FieldManager>>();

	private static Mesh soilMesh;

    private void Start()
    {
        // The field has a 4 by 2 world-unit diamond, anchored at its bottom.
        var collider = GetComponent<MeshCollider>();
        if (collider != null)
        {
            if (soilMesh == null)
            {
                soilMesh = new Mesh { name = "Field diamond" };
                soilMesh.vertices = new Vector3[] { new Vector3(0,0,0), new Vector3(-2,1,0), new Vector3(0,2,0), new Vector3(2,1,0) };
                soilMesh.triangles = new int[] {0,1,2,0,2,3};
                soilMesh.RecalculateBounds();
            }
            collider.sharedMesh = soilMesh;
        }
		if (!m_FirstActiveFlag && m_PlantTime != 0L && m_GrowItem != ItemList.NONE)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			m_GrowTime = itemList.Param[(int)m_GrowItem].WaitTime;
			m_GrowFlag = true;
			m_Index = m_Texture.atlas.GetIndexByName("farm_" + m_GrowItem.ToString() + "00");
			m_Texture.gameObject.SetActive(true);
			m_Texture.SetSprite(m_Texture.atlas, m_Index);
			m_State = FieldState.GROWING;
		}
	}

	private void Update()
	{
		if (m_GrowFlag)
		{
			Growth();
		}
		if (m_State == FieldState.FINISH)
		{
			Animate();
		}
		if (m_EmittionFlag)
		{
			EmitterTimer();
		}
	}

	public void CheckType(string name)
	{
		switch (name)
		{
		case "HARVEST":
			if (m_State != FieldState.FINISH)
			{
				break;
			}
			if (PlayerController.AddItemCount(m_GrowItem, 2))
			{
				ItemListParam itemList2 = GameController.sInstance.m_ItemList;
				m_State = FieldState.NONE;
				m_Texture.transform.gameObject.SetActive(false);
				m_FixedTime = 0f;
				m_PlantTime = 0L;
				m_Index++;
				for (int i = 0; i < m_Harvest.transform.childCount; i++)
				{
					Transform transform = m_Harvest.transform.Find("Crop_" + i);
					if (transform != null)
					{
						transform.GetComponent<CropsAnimationManager>().SetUICrops(m_GrowItem);
					}
				}
				if (UnityEngine.Random.value < m_LuckyExpRate && PlayerController.GetLevel() >= 10)
				{
					GameObject gameObject = m_Harvest.transform.Find("fountain").gameObject;
					if (gameObject != null)
					{
						CropFountainManager component = gameObject.GetComponent<CropFountainManager>();
						component.m_StarList = m_ExpStarList;
						component.m_GrowItem = m_GrowItem;
						gameObject.SetActive(true);
						PlayerController.AddExperience(itemList2.Param[(int)m_GrowItem].ExperiencePoint * m_ExpStarList.Length);
					}
				}
				else
				{
					int num = UnityEngine.Random.Range(0, 4);
					m_ExpStarList[num].SetActive(true);
					m_ExpStarList[num].GetComponent<ExperienceStar>().m_GrowItem = m_GrowItem;
					PlayerController.AddExperience(itemList2.Param[(int)m_GrowItem].ExperiencePoint);
				}
				m_GrowItem = ItemList.NONE;
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchHarvesting);
			}
			TutorialController.OnHarvest(this);
			break;
		default:
			if (m_State == FieldState.NONE)
			{
				ItemListParam itemList = GameController.sInstance.m_ItemList;
				m_State = FieldState.GROWING;
				m_GrowItem = (ItemList)(int)Enum.Parse(typeof(ItemList), name);
				PlayerController.AddItemCount(m_GrowItem, -1);
				UIController.SetHarvestItemCount(m_GrowItem);
				m_Texture.transform.gameObject.SetActive(true);
				m_Index = m_Texture.atlas.GetIndexByName("farm_" + name + "00");
				m_Texture.SetSprite(m_Texture.atlas, m_Index);
				m_GrowTime = itemList.Param[(int)m_GrowItem].WaitTime;
				m_GrowFlag = true;
				m_PlantTime = GameController.GetNowTime();
				_OnSeed();
				TutorialController.OnSeed(this, m_GrowItem);
			}
			break;
		}
	}

	public void Growth()
	{
		m_DeltaTime = GameController.GetDiffTime(m_PlantTime);
		m_FixedTime = GameController.GetDiffTime(m_PlantTime);
		if (m_DeltaTime < 0f)
		{
			m_PlantTime = GameController.GetNowTime();
		}
		if (m_DeltaTime > m_GrowTime / 3f * (float)(m_GrowCount + 1))
		{
			m_Index++;
			m_Texture.SetSprite(m_Texture.atlas, m_Index);
			m_GrowCount++;
			if (m_GrowCount == 3)
			{
				m_GrowFlag = false;
				m_State = FieldState.FINISH;
				m_DeltaTime = 0f;
				m_GrowCount = 0;
				_OnFinishedGrowth();
			}
		}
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
		foreach (Transform item in GameController.sInstance.m_FieldBox.transform)
		{
			FieldManager component = item.GetComponent<FieldManager>();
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
			foreach (Transform item in GameController.sInstance.m_FieldBox.transform)
			{
				FieldManager component = item.GetComponent<FieldManager>();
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
		string facility = ItemList.FIELD.ToString();
		WebRequest.sInstance.sendSkiptimeActionLog(UseRubyType.skiptime_crops.ToString(), itemName, facility, num, useRuby);
	}

	public int GetRemainingTime()
	{
		if (m_State != FieldState.NONE)
		{
			return (int)(m_GrowTime - m_FixedTime);
		}
		return 0;
	}

	public void Animate()
	{
		m_CheckAnimationTime += Time.deltaTime;
		if (m_CheckAnimationTime > 1f)
		{
			m_CheckAnimationTime = 0f;
			float value = UnityEngine.Random.value;
			if (value < 0.2f)
			{
				base.transform.Find("Texture").GetComponent<Animation>().Play("MoveCrops_0");
			}
			if (value < m_ParticleRate && !PrefsAccessor.GetEasyDraw())
			{
				m_EmittionFlag = true;
				m_StarEmitter.emit = true;
				m_StarEmitter.gameObject.SetActive(true);
			}
		}
	}

	public void EmitterTimer()
	{
		if (!PrefsAccessor.GetEasyDraw())
		{
			m_StarAnimationTime += Time.deltaTime;
			if (m_StarAnimationTime >= 3f && m_StarEmitter.emit)
			{
				m_StarEmitter.emit = false;
			}
			else if (m_StarAnimationTime >= 5f)
			{
				m_EmittionFlag = false;
				m_StarAnimationTime = 0f;
				m_StarEmitter.gameObject.SetActive(false);
			}
		}
		else if (m_StarEmitter.gameObject.activeInHierarchy)
		{
			m_EmittionFlag = false;
			m_StarAnimationTime = 0f;
			m_StarEmitter.gameObject.SetActive(false);
		}
	}

	public void NotActiveHarvest()
	{
		base.transform.gameObject.SetActive(false);
	}

	public void StartSet()
	{
		m_State = FieldState.FINISH;
		m_GrowItem = ItemList.WHEAT;
		m_PlantTime = GameController.GetNowTime() - 600000000;
		m_Texture.transform.gameObject.SetActive(true);
		m_Index = m_Texture.atlas.GetIndexByName("farm_" + m_GrowItem.ToString() + "03");
		m_Texture.SetSprite(m_Texture.atlas, m_Index);
		m_FirstActiveFlag = true;
	}

	public static void ResetStaticValues()
	{
		item2growingFieldSet.Clear();
	}

	private void _OnSeed()
	{
		_OnSeed(this);
	}

	private static void _RegisterFieldManager(FieldManager field)
	{
		ItemList growItem = field.m_GrowItem;
		HashSet<FieldManager> value;
		if (!item2growingFieldSet.TryGetValue(growItem, out value))
		{
			value = new HashSet<FieldManager>();
			item2growingFieldSet.Add(growItem, value);
		}
		value.Add(field);
	}

	private static void _OnSeed(FieldManager field)
	{
		_RegisterFieldManager(field);
		CatController.Farm(field.transform.localPosition, field.m_GrowItem);
	}

	public static void ReloadFieldList()
	{
		HashSet<ItemList> hashSet = new HashSet<ItemList>();
		foreach (Transform item in GameController.sInstance.m_FieldBox.transform)
		{
			FieldManager component = item.GetComponent<FieldManager>();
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
			CatController.ResumeFarmCare(item2);
		}
	}

	private void _OnFinishedGrowth()
	{
		ItemList growItem = m_GrowItem;
		HashSet<FieldManager> value;
		if (item2growingFieldSet.TryGetValue(growItem, out value))
		{
			value.Remove(this);
		}
	}

	public static HashSet<FieldManager> GetGrowingField(ItemList type)
	{
		HashSet<FieldManager> value;
		if (!item2growingFieldSet.TryGetValue(type, out value))
		{
			return null;
		}
		return value;
	}
}
