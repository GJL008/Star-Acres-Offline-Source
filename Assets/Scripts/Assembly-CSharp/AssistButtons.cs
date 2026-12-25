using System;
using UnityEngine;

public class AssistButtons : MonoBehaviour
{
	public static AssistButtons sInstance;

	public GameObject m_CancelButton;

	public GameObject m_DecideButton;

	public GameObject m_InBoxButton;

	public GameObject m_TurnButton;

	private Vector3 m_4PatternLeftPosition = new Vector3(-150f, 0f, 0f);

	private Vector3 m_4PatternCenterLeftPosition = new Vector3(-50f, 0f, 0f);

	private Vector3 m_4PatternCenterRightPosition = new Vector3(50f, 0f, 0f);

	private Vector3 m_4PatternRightPosition = new Vector3(150f, 0f, 0f);

	private Vector3 m_3PatternLeftPosition = new Vector3(-100f, 0f, 0f);

	private Vector3 m_3PatternCenterPosition = new Vector3(0f, 0f, 0f);

	private Vector3 m_3PatternRightPosition = new Vector3(100f, 0f, 0f);

	private Vector3 m_2PatternLeftPosition = new Vector3(-50f, 0f, 0f);

	private Vector3 m_2PatternRightPosition = new Vector3(50f, 0f, 0f);

	private ObjectManager m_TargetObject;

	public ObjectManager TargetObject
	{
		get
		{
			return m_TargetObject;
		}
	}

	private void Awake()
	{
		sInstance = this;
	}

	public void SetTargetObject(GameObject targetObject)
	{
		ObjectManager component = targetObject.GetComponent<ObjectManager>();
		if (component != null)
		{
			m_TargetObject = component;
		}
	}

	public void PurchasePattern()
	{
		if (MapController.IsFenceObject(TargetObject.m_ObjectType))
		{
			m_DecideButton.SetActive(true);
			m_InBoxButton.SetActive(false);
			m_CancelButton.SetActive(true);
			m_TurnButton.SetActive(false);
			m_DecideButton.transform.localPosition = m_2PatternLeftPosition;
			m_CancelButton.transform.localPosition = m_2PatternRightPosition;
		}
		else if (TargetObject.m_Item == ItemList.FLOWERBED)
		{
			m_DecideButton.SetActive(true);
			m_InBoxButton.SetActive(false);
			m_CancelButton.SetActive(true);
			m_TurnButton.SetActive(false);
			m_DecideButton.transform.localPosition = m_2PatternLeftPosition;
			m_CancelButton.transform.localPosition = m_2PatternRightPosition;
		}
		else
		{
			m_DecideButton.SetActive(true);
			m_InBoxButton.SetActive(false);
			m_CancelButton.SetActive(true);
			m_TurnButton.SetActive(true);
			m_DecideButton.transform.localPosition = m_3PatternLeftPosition;
			m_CancelButton.transform.localPosition = m_3PatternCenterPosition;
			m_TurnButton.transform.localPosition = m_3PatternRightPosition;
		}
	}

	public void MoveDecoPattern()
	{
		if (MapController.IsFenceObject(TargetObject.m_ObjectType))
		{
			m_CancelButton.SetActive(true);
			m_DecideButton.SetActive(true);
			m_InBoxButton.SetActive(true);
			m_TurnButton.SetActive(false);
			m_DecideButton.transform.localPosition = m_3PatternLeftPosition;
			m_CancelButton.transform.localPosition = m_3PatternCenterPosition;
			m_InBoxButton.transform.localPosition = m_3PatternRightPosition;
		}
		else if (TargetObject.m_Item == ItemList.FLOWERBED)
		{
			m_DecideButton.SetActive(true);
			m_InBoxButton.SetActive(false);
			m_CancelButton.SetActive(true);
			m_TurnButton.SetActive(false);
			m_DecideButton.transform.localPosition = m_2PatternLeftPosition;
			m_CancelButton.transform.localPosition = m_2PatternRightPosition;
		}
		else
		{
			m_CancelButton.SetActive(true);
			m_DecideButton.SetActive(true);
			m_InBoxButton.SetActive(true);
			m_TurnButton.SetActive(true);
			m_DecideButton.transform.localPosition = m_4PatternLeftPosition;
			m_CancelButton.transform.localPosition = m_4PatternCenterLeftPosition;
			m_InBoxButton.transform.localPosition = m_4PatternCenterRightPosition;
			m_TurnButton.transform.localPosition = m_4PatternRightPosition;
		}
	}

	public void MoveNonDecoPattern()
	{
		m_CancelButton.SetActive(true);
		m_DecideButton.SetActive(true);
		m_InBoxButton.SetActive(false);
		m_TurnButton.SetActive(true);
		if (TargetObject.m_Item == ItemList.FIELD)
		{
			FieldManager component = TargetObject.GetComponent<FieldManager>();
			if (component != null && component.m_State == FieldManager.FieldState.NONE)
			{
				m_InBoxButton.SetActive(true);
				m_DecideButton.transform.localPosition = m_4PatternLeftPosition;
				m_CancelButton.transform.localPosition = m_4PatternCenterLeftPosition;
				m_InBoxButton.transform.localPosition = m_4PatternCenterRightPosition;
				m_TurnButton.transform.localPosition = m_4PatternRightPosition;
			}
			else
			{
				m_DecideButton.transform.localPosition = m_3PatternLeftPosition;
				m_CancelButton.transform.localPosition = m_3PatternCenterPosition;
				m_TurnButton.transform.localPosition = m_3PatternRightPosition;
			}
		}
		else if (TargetObject.m_Item == ItemList.FLOWERBED)
		{
			m_DecideButton.SetActive(true);
			m_InBoxButton.SetActive(false);
			m_CancelButton.SetActive(true);
			m_TurnButton.SetActive(false);
			m_DecideButton.transform.localPosition = m_2PatternLeftPosition;
			m_CancelButton.transform.localPosition = m_2PatternRightPosition;
		}
		else
		{
			m_DecideButton.transform.localPosition = m_3PatternLeftPosition;
			m_CancelButton.transform.localPosition = m_3PatternCenterPosition;
			m_TurnButton.transform.localPosition = m_3PatternRightPosition;
		}
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CancelButton":
			if (TouchController.sInstance.GetPurchaseFlag() || TouchController.sInstance.GetRepositFlag())
			{
				TouchController.SetMovingModeFlag(false);
				TutorialController.OnAssistButtonCancel(m_TargetObject);
				TouchController.sInstance.CloseObjectMoveAssist();
				TouchController.SetRubyRubyPurchaseFlag(false);
				TouchController.sInstance.SetPurchaseFlag(false);
				TouchController.sInstance.SetRepositFlag(false);
				if (m_TargetObject != null)
				{
					m_TargetObject.transform.parent = null;
				}
				UnityEngine.Object.Destroy(m_TargetObject.gameObject);
				m_TargetObject = null;
				if (ShopDialog.sInstance == null || ShopDialog.sInstance.SuccessionInfo.Count == 0)
				{
					UIController.OpenDialog("DialogSHOP");
				}
			}
			else
			{
				TouchController.SetMovingModeFlag(false);
				TutorialController.OnAssistButtonCancel(m_TargetObject);
				TouchController.sInstance.CloseObjectMoveAssist();
				TouchController.sInstance.ReturnOldPosithin(m_TargetObject);
				m_TargetObject = null;
			}
			GameController.sInstance.m_ConnectDecoPart.AllDecoPartCheck();
			break;
		case "DecideButton":
			TouchController.sInstance.OnPushDecideButton();
			break;
		case "InBoxButton":
		{
			TouchController.SetMovingModeFlag(false);
			m_TargetObject.ObjectPutAway();
			ItemList item = (ItemList)(int)Enum.Parse(typeof(ItemList), m_TargetObject.transform.name);
			if (!TouchController.sInstance.GetPurchaseFlag())
			{
				PlayerController.AddBoxItemList(item);
			}
			m_TargetObject.Destroy();
			TouchController.sInstance.CloseObjectMoveAssist();
			m_TargetObject = null;
			GameController.sInstance.m_ConnectDecoPart.AllDecoPartCheck();
			break;
		}
		case "TurnButton":
			m_TargetObject.ObjectTurn();
			break;
		}
	}

	public void ClearTargetObject()
	{
		m_TargetObject = null;
	}
}
