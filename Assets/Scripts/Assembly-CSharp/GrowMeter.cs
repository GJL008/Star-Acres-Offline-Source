using DynamicAtlas;
using UnityEngine;

public class GrowMeter : MonoBehaviour
{
	public static GrowMeter sInstans;

	public bool CountFlag;

	public exSpriteBorder m_Meter;

	public TextMeshHelper m_Timer;

	public exSprite m_CropImages;

	public ItemList m_TargetItem;

	private int m_TimeLimit;

	public FieldManager Farm;

	public FlowerBedManager m_FlowerBed;

	public ExplorerManager m_Explorer;

	public FisheryManager m_Fishery;

	public AnimalManager Animal;

	public TreeManager Tree;

	public ProcessingFacilityManager Facility;

	public AmuseBuildingManager m_Amuse;

	public ExtendFieldManager Extend;

	public ExtendBuildingObject ExtendBuilding;

	private void Awake()
	{
		sInstans = this;
	}

	private void Start()
	{
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		int rubyCount = 0;
		if (m_TimeLimit > 0)
		{
			rubyCount = GameController.getShortageRubyCount(m_TimeLimit);
		}
		switch (iButton.name)
		{
		case "ShortageButton":
			if (Farm != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, Farm.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			else if (m_FlowerBed != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, m_FlowerBed.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			else if (m_Explorer != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, m_Explorer.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			else if (m_Fishery != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, m_Fishery.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			else if (Animal != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, Animal.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			else if (Tree != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, Tree.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			else if (Facility != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, Facility.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			else if (m_Amuse != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, m_Amuse.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			else if (Extend != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, Extend.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			else if (ExtendBuilding != null)
			{
				UIController.OpenUseRubyDialog(rubyCount, ExtendBuilding.gameObject, "skiptime");
				sInstans.gameObject.SetActive(false);
			}
			break;
		}
	}

	private void Update()
	{
		if (m_CropImages != null && m_CropImages.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_CropImages);
			m_CropImages.GetComponent<Renderer>().enabled = true;
		}
		if (!CountFlag)
		{
			return;
		}
		if (Farm != null)
		{
			if (Farm.m_State == FieldManager.FieldState.FINISH)
			{
				CountFlag = false;
				sInstans.gameObject.SetActive(false);
			}
			else
			{
				SetTimer();
			}
		}
		else if (m_FlowerBed != null)
		{
			if (m_FlowerBed.m_GrowState == FlowerBedManager.GrowState.FINISH)
			{
				CountFlag = false;
				sInstans.gameObject.SetActive(false);
			}
			else
			{
				SetTimer();
			}
		}
		else if (m_Explorer != null)
		{
			if (m_Explorer.m_ExplorerState == ExplorerManager.ExplorerState.FINISH)
			{
				CountFlag = false;
				sInstans.gameObject.SetActive(false);
			}
			else
			{
				SetTimer();
			}
		}
		else if (m_Fishery != null)
		{
			if (!FisheryManager.IsUsingBoatRepairing())
			{
				if (m_Fishery.m_FisheryState == FisheryManager.FisheryState.FINISH || m_Fishery.m_FisheryState == FisheryManager.FisheryState.LANDING)
				{
					CountFlag = false;
					sInstans.gameObject.SetActive(false);
				}
				else
				{
					SetTimer();
				}
			}
			else if (FisheryManager.sInstance.m_RepairStartTime <= 0)
			{
				CountFlag = false;
				sInstans.gameObject.SetActive(false);
			}
			else
			{
				SetTimer();
			}
		}
		else if (Animal != null)
		{
			if (Animal.m_State == AnimalManager.AnimalState.FINISH)
			{
				CountFlag = false;
				sInstans.gameObject.SetActive(false);
			}
			else if (Animal.m_State == AnimalManager.AnimalState.GROWING)
			{
				SetTimer();
			}
		}
		else if (Tree != null)
		{
			if (Tree.m_State == TreeManager.TreeState.FINISH)
			{
				CountFlag = false;
				sInstans.gameObject.SetActive(false);
			}
			else if (Tree.m_State != TreeManager.TreeState.NONE && Tree.m_State != TreeManager.TreeState.FINISH)
			{
				SetTimer();
			}
		}
		else if (Facility != null)
		{
			if (!Facility.IsBuilding)
			{
				CountFlag = false;
				sInstans.gameObject.SetActive(false);
			}
			else
			{
				SetTimer();
			}
		}
		else if (m_Amuse != null)
		{
			if (m_Amuse.IsBuilding)
			{
				SetTimer();
				return;
			}
			CountFlag = false;
			sInstans.gameObject.SetActive(false);
		}
		else if (Extend != null)
		{
			if (!Extend.m_IsExtending)
			{
				CountFlag = false;
				sInstans.gameObject.SetActive(false);
			}
			else
			{
				SetTimer();
			}
		}
		else if (ExtendBuilding != null)
		{
			if (!ExtendBuilding.IsExtending())
			{
				CountFlag = false;
				sInstans.gameObject.SetActive(false);
			}
			else
			{
				SetTimer();
			}
		}
	}

	private void SetTimer()
	{
		float num = float.MaxValue;
		if (Farm != null)
		{
			m_TimeLimit = (int)(Farm.m_GrowTime - Farm.m_FixedTime);
			num = Farm.m_FixedTime / Farm.m_GrowTime;
		}
		else if (m_FlowerBed != null)
		{
			m_TimeLimit = (int)(m_FlowerBed.m_GrowTime - m_FlowerBed.m_ElapsedTime);
			num = m_FlowerBed.m_ElapsedTime / m_FlowerBed.m_GrowTime;
		}
		else if (m_Explorer != null)
		{
			m_TimeLimit = (int)(m_Explorer.m_ExplorerTime - m_Explorer.m_ElapsedTime);
			num = m_Explorer.m_ElapsedTime / m_Explorer.m_ExplorerTime;
		}
		else if (m_Fishery != null)
		{
			if (!FisheryManager.IsUsingBoatRepairing())
			{
				m_TimeLimit = (int)(m_Fishery.m_FisheryTime - m_Fishery.m_ElapsedTime);
				num = m_Fishery.m_ElapsedTime / m_Fishery.m_FisheryTime;
			}
			else
			{
				m_TimeLimit = (int)(m_Fishery.m_RepairTime - m_Fishery.m_ElapsedRepairTime);
				num = m_Fishery.m_ElapsedRepairTime / m_Fishery.m_RepairTime;
			}
		}
		else if (Animal != null)
		{
			m_TimeLimit = (int)(Animal.GrowTime - Animal.m_FixedTime);
			num = Animal.m_FixedTime / Animal.GrowTime;
		}
		else if (Tree != null)
		{
			m_TimeLimit = (int)(Tree.m_GrowTime - Tree.m_FixedTime);
			num = Tree.m_FixedTime / Tree.m_GrowTime;
		}
		else if (Facility != null)
		{
			m_TimeLimit = (int)(Facility.m_BuildingTime - Facility.m_BuildingFixedTime);
			num = Facility.m_BuildingFixedTime / Facility.m_BuildingTime;
		}
		else if (m_Amuse != null)
		{
			m_TimeLimit = (int)(m_Amuse.m_BuildingTime - m_Amuse.m_BuildingFixedTime);
			num = m_Amuse.m_BuildingFixedTime / m_Amuse.m_BuildingTime;
		}
		else if (Extend != null)
		{
			m_TimeLimit = Extend.GetExtendLimit();
			num = (float)(Extend.GetExtendTime() - m_TimeLimit) / (float)Extend.GetExtendTime();
		}
		else if (ExtendBuilding != null)
		{
			m_TimeLimit = ExtendBuilding.GetExtendLimit();
			num = (float)(ExtendBuilding.GetExtendTime() - m_TimeLimit) / (float)ExtendBuilding.GetExtendTime();
		}
		if (num != float.MaxValue)
		{
			m_Meter.scale = new Vector2(Mathf.Clamp01(num), 1f);
			m_Timer.SetText(GameController.sInstance.ConvertTimer(m_TimeLimit));
		}
	}

	public void ResetManager()
	{
		Farm = null;
		m_FlowerBed = null;
		m_Explorer = null;
		m_Fishery = null;
		Animal = null;
		Tree = null;
		Facility = null;
		m_Amuse = null;
		Extend = null;
		ExtendBuilding = null;
	}

	public void Apply(ItemList item, float scale)
	{
		UIController.SetItemSpriteAutoScale(m_CropImages, item, scale);
		m_CropImages.GetComponent<Renderer>().enabled = false;
	}

	public void Apply(string item, float scale)
	{
		UIController.SetItemSpriteAutoScaleFromName(m_CropImages, item, scale);
		m_CropImages.GetComponent<Renderer>().enabled = false;
	}
}
