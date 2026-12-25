using System;
using System.Collections;
using System.Collections.Generic;
using DynamicAtlas;
using UnityEngine;

public class AmuseBuildingManager : MonoBehaviour
{
	private class ItemMenuComparer : Comparer<ItemList>
	{
		public override int Compare(ItemList x, ItemList y)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			if (itemList.Param[(int)x].UnLockLevel == itemList.Param[(int)y].UnLockLevel)
			{
				return itemList.Param[(int)x].ObjectId - itemList.Param[(int)y].ObjectId;
			}
			return itemList.Param[(int)x].UnLockLevel - itemList.Param[(int)y].UnLockLevel;
		}
	}

	private const int EXPERIENCE_INFLATE = 10;

	private const int EXP_STAR_COUNT = 9;

	[SerializeField]
	private exSprite m_ThisSprite;

	[SerializeField]
	public AMUSE_BUILDING_ID m_AmuseBuildingID;

	[SerializeField]
	public ItemList m_ItemListID;

	[SerializeField]
	private GameObject m_UIGetItem;

	[SerializeField]
	private exAtlas m_CompletionSpriteAtlas;

	[SerializeField]
	private string m_CompletionSpriteName;

	public GameObject[] m_ExpStarList = new GameObject[9];

	private bool m_IsBuilding;

	public bool m_HasBuildingCompletion;

	public float m_BuildingFixedTime;

	public float m_BuildingDeltaTime;

	public float m_BuildingTime;

	public long m_BuildingStartTime;

	public GameObject m_BuildingCover;

	public BuildingCoverAnimationManager m_BuildingCoverAnimationManager;

	public GameObject m_BuildingPresentSprites;

	public GameObject m_BuildingSprites;

	public exSprite m_BuildingIcon;

	public List<Animation> m_AnimationObjects = new List<Animation>();

	private Vector3[] m_AnimationObjectsDefoultPosition;

	public Transform m_EntryPoint;

	public Transform m_ThreshouldPoint;

	public Transform m_WorkPoint;

	private Vector3 m_FromPosition;

	private float m_Speed = 4f;

	private Vector3 m_MoveNormalized;

	private float m_Remain;

	private bool m_FrontFlag;

	private ObjectManager m_ObjManager;

	[SerializeField]
	private List<GameObject> m_CloseDoorObjects;

	[SerializeField]
	private List<GameObject> m_OpenDoorObjects;

	private int m_OpenDoorRequestCount;

	[SerializeField]
	private GameObject[] activateWhenOpen;

	public bool IsBuilding
	{
		get
		{
			return m_IsBuilding;
		}
	}

	public bool HasBuildingCompletion
	{
		get
		{
			return m_HasBuildingCompletion;
		}
	}

	private Vector3 _TurnPosition(Transform trans)
	{
		if (trans == null)
		{
			return Vector3.zero;
		}
		Vector3 vector = trans.localPosition;
		if (base.transform.localScale.x < 0f)
		{
			vector = Vector3.Scale(vector, new Vector3(-1f, 1f, 1f));
		}
		return vector;
	}

	private void Reset()
	{
		m_ThisSprite = GetComponent<exSprite>();
	}

	public void StartSet()
	{
		if (m_BuildingStartTime != 0L || m_HasBuildingCompletion)
		{
			PurchaseSet();
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			ItemList itemList2 = ItemList.NONE;
			for (int i = 0; i < itemList.Param.Length; i++)
			{
				if (itemList.Param[i].ObjectName.ToString() == base.name)
				{
					itemList2 = itemList.Param[i].ObjectName;
					break;
				}
			}
			m_BuildingTime = itemList.Param[(int)itemList2].WaitTime;
			m_IsBuilding = true;
			SetBuildingCover(true);
			if (!m_HasBuildingCompletion)
			{
				CatController.ResumeBuild(base.gameObject);
			}
			return;
		}
		foreach (Transform item in base.transform)
		{
			item.gameObject.SetActive(true);
		}
		m_ThisSprite.SetSprite(m_CompletionSpriteAtlas, m_CompletionSpriteName);
		SetBuildingCover(false);
	}

	private void Update()
	{
		if (m_BuildingCover != null && m_BuildingIcon != null && m_BuildingCover.activeInHierarchy && m_BuildingIcon.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_BuildingIcon);
			m_BuildingIcon.GetComponent<Renderer>().enabled = true;
		}
		if (!FriendIslandController.In() && m_IsBuilding)
		{
			BuildingCountDown();
		}
	}

	public void OnTap(Vector3 touchPosition)
	{
		if (m_HasBuildingCompletion)
		{
			OpeningBuilding();
			return;
		}
		if (m_ObjManager == null)
		{
			m_ObjManager = GetComponent<ObjectManager>();
		}
		if (!(base.name == ItemList.ACCESSORYSHOP.ToString()))
		{
			return;
		}
		Character[] nearFreeCat = CatController.GetNearFreeCat(base.transform.localPosition, int.MaxValue);
		Character character = null;
		Character[] array = nearFreeCat;
		foreach (Character character2 in array)
		{
			if (AccessoryUtil.IsAccessoryShopEnableState(character2.State))
			{
				character = character2;
				break;
			}
		}
		if (character == null)
		{
			UIController.OpenCatEmptyDialog();
			return;
		}
		Tutorial_BuyAccessoryShop.HasTappedAmuse = true;
		UIController.OpenDialogAccessoryShop(character);
		CatController.Amuse(base.gameObject, character);
		UIController.AllPopUpClose();
	}

	private void SetAmuseDialog()
	{
	}

	public void SetBuilding()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ItemList itemList2 = ItemList.NONE;
		for (int i = 0; i < itemList.Param.Length; i++)
		{
			if (itemList.Param[i].ObjectName.ToString() == base.name)
			{
				itemList2 = itemList.Param[i].ObjectName;
			}
		}
		m_BuildingStartTime = GameController.GetNowTime();
		m_BuildingTime = itemList.Param[(int)itemList2].WaitTime;
		m_IsBuilding = true;
	}

	private void BuildingCountDown()
	{
		m_BuildingDeltaTime = GameController.GetDiffTime(m_BuildingStartTime);
		m_BuildingFixedTime = GameController.GetDiffTime(m_BuildingStartTime);
		if (m_BuildingDeltaTime < 0f)
		{
			m_BuildingStartTime = GameController.GetNowTime();
		}
		if (m_BuildingTime <= m_BuildingDeltaTime)
		{
			BuildingCompletion();
		}
	}

	public int GetBuildingRemainingTime()
	{
		int result = 0;
		if (m_IsBuilding)
		{
			result = (int)(m_BuildingTime - m_BuildingFixedTime);
		}
		return result;
	}

	public void SkipTime()
	{
		if (m_IsBuilding)
		{
			m_BuildingStartTime = GameController.GetNowTime() - (long)m_BuildingTime * 10000000;
		}
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby, UseRubyType useRubyType)
	{
		if (m_IsBuilding)
		{
			WebRequest.sInstance.sendSkiptimeActionLog(useRubyType.ToString(), base.name, string.Empty, 1, useRuby);
		}
	}

	private void BuildingCompletion()
	{
		m_BuildingStartTime = 0L;
		m_BuildingDeltaTime = 0f;
		m_BuildingFixedTime = 0f;
		m_IsBuilding = false;
		m_HasBuildingCompletion = true;
		SetBuildingCover(true, true);
	}

	private void OpeningBuilding()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ItemList itemList2 = (ItemList)(int)Enum.Parse(typeof(ItemList), base.name);
		PlayerController.AddExperience(itemList.Param[(int)itemList2].ExperiencePoint * 10);
		m_HasBuildingCompletion = false;
		StartCoroutine(OpenFacility());
	}

	private IEnumerator OpenFacility()
	{
		TutorialController.OnStartEffect();
		TouchController.m_TouchableFlag = false;
		TutorialController.sInstance.SetMoveCamera(base.transform.position + new Vector3(0f, 3.5f, 0f), 8f);
		UIController.sInstance.ShowClackerParticle();
		base.transform.localPosition += new Vector3(0f, 0f, -300f);
		GameObject effect = UnityEngine.Object.Instantiate(GameController.sInstance.m_OpenEffectsPrefab);
		effect.transform.parent = base.transform;
		effect.transform.position = base.transform.position + new Vector3(0f, 3f, 3f);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.DRUMROLL);
		yield return new WaitForSeconds(5f);
		SetBuildingCover(false);
		m_ThisSprite.SetSprite(m_CompletionSpriteAtlas, m_CompletionSpriteAtlas.GetIndexByName(m_CompletionSpriteName));
		ChildObjectAllActive();
		base.transform.localPosition += new Vector3(0f, 0f, 300f);
		UIController.InstantiateParticle(UIController.sInstance.m_ColorfulStarParticle, base.transform, new Vector3(0f, 0f, 5f), 1.5f);
		foreach (Transform child in effect.transform)
		{
			if (child.name == "Bg")
			{
				child.gameObject.SetActive(false);
				break;
			}
		}
		yield return new WaitForSeconds(2f);
		UIController.sInstance.HideClackerParticle();
		TouchController.m_TouchableFlag = true;
		UnityEngine.Object.Destroy(effect);
		TutorialController.OnStopEffect();
	}

	private string _GetAnimePostfix()
	{
		return (!GetComponent<ObjectManager>().TurnFlag) ? "_animation" : "_animation___turn";
	}

	private void _PlayAndReset(Animation anime, string clipName)
	{
		AnimationClip clip = anime.GetClip(clipName);
		if (!(clip == null))
		{
			anime.clip = clip;
			ReStartAnimation component = anime.GetComponent<ReStartAnimation>();
			if (component == null)
			{
				anime[clipName].time = 0f;
			}
			else
			{
				component.PreStart(clipName);
			}
			anime.Play(clipName);
			anime.Sample();
		}
	}

	public void ObjectTurn()
	{
		string text = _GetAnimePostfix();
		if (!IsBuilding)
		{
			foreach (Animation animationObject in m_AnimationObjects)
			{
				if (animationObject.isPlaying)
				{
					_PlayAndReset(animationObject, animationObject.name + text);
				}
			}
		}
		bool turnFlag = GetComponent<ObjectManager>().TurnFlag;
		Animation[] componentsInChildren = GetComponentsInChildren<Animation>(true);
		foreach (Animation animation in componentsInChildren)
		{
			AnimationClip clip = animation.clip;
			if (clip == null)
			{
				continue;
			}
			string clipName = ((!turnFlag) ? clip.name.Replace("___turn", string.Empty) : (clip.name + "___turn"));
			if (animation.isPlaying)
			{
				_PlayAndReset(animation, clipName);
				continue;
			}
			clip = animation.GetClip(clipName);
			if (clip != null)
			{
				animation.clip = clip;
				animation.Sample();
			}
		}
	}

	public void SetAnimationObjectsDefoultPosition()
	{
		m_AnimationObjectsDefoultPosition = new Vector3[m_AnimationObjects.Count];
		for (int i = 0; i < m_AnimationObjects.Count; i++)
		{
			m_AnimationObjectsDefoultPosition[i] = m_AnimationObjects[i].transform.localPosition;
		}
	}

	private void ChildObjectAllActive()
	{
		ObjectManager component = GetComponent<ObjectManager>();
		if (component != null)
		{
			for (int i = 0; i < component.m_ObjectAllSprite.Count; i++)
			{
				if (component.m_ObjectAllSprite[i] != null)
				{
					component.m_ObjectAllSprite[i].gameObject.SetActive(true);
				}
			}
		}
		GameObject[] array = activateWhenOpen;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(true);
		}
	}

	public void SetBuildingFlag(bool flag)
	{
		m_IsBuilding = flag;
	}

	public void PurchaseSet()
	{
		SetBuildingCover(true);
		foreach (Transform item in base.transform)
		{
			if (item.name != "CompletionItems" && item.name != "BuildingCover")
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	private void LoopWalkAnimation()
	{
	}

	private void LoopBackWalkAnimation()
	{
	}

	private float _GetXScale()
	{
		ObjectManager component = GetComponent<ObjectManager>();
		return (!component.TurnFlag) ? 1f : (-1f);
	}

	public void SetBuildingCover(bool visibility, bool isPresent = false)
	{
		if (m_BuildingCover != null)
		{
			m_BuildingCover.SetActive(visibility);
			m_BuildingIcon.gameObject.GetComponent<Renderer>().enabled = visibility;
			m_BuildingPresentSprites.SetActive(isPresent);
			m_BuildingSprites.SetActive(!isPresent);
		}
		float num = _GetXScale();
		if (visibility)
		{
			m_ThisSprite.scale = new Vector2(0.18f * num, 0.18f);
			SpriteUtility.SetSpriteFromName(m_ThisSprite, "BuildingCoverCollider");
		}
		else
		{
			m_ThisSprite.scale = new Vector2(0.03f * num, 0.03f);
			m_ThisSprite.SetSprite(m_CompletionSpriteAtlas, m_CompletionSpriteName);
		}
	}

	public void OpenDoor()
	{
		m_CloseDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(false);
		});
		m_OpenDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(true);
		});
		m_OpenDoorRequestCount++;
	}

	public void CloseDoor()
	{
		m_OpenDoorRequestCount = Mathf.Clamp(m_OpenDoorRequestCount - 1, 0, int.MaxValue);
		if (m_OpenDoorRequestCount == 0)
		{
			m_CloseDoorObjects.ForEach((GameObject o) =>
			{
				o.SetActive(true);
			});
			m_OpenDoorObjects.ForEach((GameObject o) =>
			{
				o.SetActive(false);
			});
		}
	}

	public void ResetDoor()
	{
		m_OpenDoorRequestCount = 0;
		m_CloseDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(true);
		});
		m_OpenDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(false);
		});
	}
}
