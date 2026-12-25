using System.Collections.Generic;
using UnityEngine;

public class AccessoryCopyUI : MonoBehaviour
{
	private static AccessoryCopyUI _sInstance;

	[SerializeField]
	private Material[] m_UsedMaterial;

	private bool m_IsModeActive;

	private AccessoryDialogBase m_ParentDialog;

	public static AccessoryCopyUI sInstance
	{
		get
		{
			if (_sInstance == null)
			{
				_sInstance = GameObject.Find("UI").transform.Find("UIAccessoryCopy").GetComponent<AccessoryCopyUI>();
			}
			return _sInstance;
		}
	}

	public bool IsModeActive
	{
		get
		{
			return m_IsModeActive;
		}
	}

	public void OpenUI(AccessoryDialogBase accessoryDialog)
	{
		m_ParentDialog = accessoryDialog;
		LoadTexture();
		SetUpUI();
		m_IsModeActive = true;
		base.gameObject.SetActive(true);
	}

	public void CloseUI()
	{
		if (base.gameObject.activeSelf)
		{
			m_IsModeActive = false;
			UnloadTexture();
			base.gameObject.SetActive(false);
		}
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			m_ParentDialog.OnFinishCopy();
			break;
		case "AllCopyButton":
		{
			List<Accessory> accessoryList = GetAccessoryList();
			{
				foreach (CharacterAccessoryManager item in CatController.GetCharacterAccessory(true))
				{
					item.UnSetAccessoryAll();
					item.SetAccessories(accessoryList);
				}
				break;
			}
		}
		}
	}

	public void SetUpUI()
	{
	}

	public List<Accessory> GetAccessoryList()
	{
		return m_ParentDialog.GetAccessoriesList();
	}

	private void LoadTexture()
	{
		Material[] usedMaterial = m_UsedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Retain(material);
		}
	}

	private void UnloadTexture()
	{
		Material[] usedMaterial = m_UsedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Release(material);
		}
	}
}
