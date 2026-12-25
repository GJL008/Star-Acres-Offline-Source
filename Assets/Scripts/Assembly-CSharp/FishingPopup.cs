using System;
using UnityEngine;

public class FishingPopup : Popup
{
	[Serializable]
	private class BaitObject
	{
		public GameObject icon;

		public TextMeshHelper count;
	}

	[Serializable]
	public class IconStyle
	{
		public Vector3 position;

		public Vector3 scale;
	}

	[Serializable]
	public class IconList
	{
		public IconStyle[] m_Styles;

		public Vector2 m_BgScale;
	}

	public delegate bool OnTapBaitDelegate(string baitName);

	[SerializeField]
	private BaitObject[] m_BaitObjects;

	[SerializeField]
	private PopUpPositionSetter positionSetter;

	[SerializeField]
	private IconList[] m_Icons;

	public static bool m_IsActive;

	private OnTapBaitDelegate onTapBait;

	private Action onClose;

	public static bool IsActive
	{
		get
		{
			return m_IsActive;
		}
	}

	private void TapStart(ButtonManager button)
	{
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PopUpTap);
		Tutorial_LetsFishing.OnTapBait();
	}

	private void TapEnd(ButtonManager button)
	{
		if (onTapBait != null)
		{
			OnTapBaitDelegate onTapBaitDelegate = onTapBait;
			if (onTapBaitDelegate(button.name))
			{
				Close();
			}
		}
	}

	public void Open(Vector3 worldPosition, OnTapBaitDelegate onTapBait, Action onClose, bool isMoveEnable = true)
	{
		_SetItem();
		OpenByWorldPosition(worldPosition, isMoveEnable);
		this.onClose = onClose;
		this.onTapBait = onTapBait;
		m_IsActive = true;
	}

	public override void Close()
	{
		Action action = onClose;
		onClose = null;
		m_IsActive = false;
		if (action != null)
		{
			action();
		}
		onTapBait = null;
		base.Close();
	}

	private void _SetItem()
	{
		int num = 0;
		BaitObject[] baitObjects = m_BaitObjects;
		foreach (BaitObject baitObject in baitObjects)
		{
			ItemList itemNameByName = GameController.GetItemNameByName(baitObject.icon.name);
			baitObject.icon.SetActive(false);
			if (IsUnlocked(itemNameByName))
			{
				baitObject.icon.SetActive(true);
				int itemCount = PlayerController.GetItemCount(itemNameByName);
				baitObject.count.SetText(UIController.GetItemCountText(itemCount));
				int num2 = Mathf.Clamp(30 + Mathf.CeilToInt(Mathf.Log10(itemCount)) * 20, 70, 100);
				baitObject.count.transform.parent.GetComponent<exSpriteBorder>().width = num2;
				num++;
			}
		}
		_SetItemPosition(num);
		_SetBgSize(num);
	}

	private void _SetItemPosition(int unlockedCount)
	{
		for (int i = 0; i < unlockedCount; i++)
		{
			Transform transform = m_BaitObjects[i].icon.transform;
			transform.localPosition = m_Icons[unlockedCount - 1].m_Styles[i].position;
			transform.localScale = m_Icons[unlockedCount - 1].m_Styles[i].scale;
		}
	}

	private void _SetBgSize(int unlockedCount)
	{
		base.transform.Find("SizeLocater/Bg").GetComponent<exSprite>().scale = m_Icons[unlockedCount - 1].m_BgScale;
	}

	private bool IsUnlocked(ItemList bait)
	{
		Debug.LogError("bait = " + bait);
		Debug.LogError("unlocklevel = " + FishingController.GetBaitParam(bait.ToString()).UnlockLevel);
		return FishingController.GetBaitParam(bait.ToString()).UnlockLevel <= FishingController.GetLevel();
	}
}
