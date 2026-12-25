using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PearFunassyi : MonoBehaviour
{
	public static PearFunassyi sInstance;

	[SerializeField]
	private UIFlowerEventAnimation m_UIPearFunassyi;

	[SerializeField]
	private List<exSprite> m_Sprites;

	private bool isTouched;

	private ItemList m_Item = ItemList.NONE;

	private int m_Count;

	private void Awake()
	{
		sInstance = this;
	}

	public void SetItem(ItemList item, int count)
	{
		m_Item = item;
		m_Count = count;
		foreach (exSprite sprite in m_Sprites)
		{
			int objectId = GameController.GetItemParam(item).ObjectId;
			string text = string.Format("{0:D4}", objectId);
			string[] array = new string[2]
			{
				"Item" + text,
				"item" + text
			};
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				SpriteUtility.SetSpriteFromName(sprite, text2 + "_single");
			}
		}
	}

	public void StartToShutterAnimation(Pair<ItemList, int> pear)
	{
		StartCoroutine(_DelaySetUICrops(pear, () =>
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}));
	}

	private IEnumerator _DelaySetUICrops(Pair<ItemList, int> pear, Action onFinish)
	{
		yield return new WaitForSeconds(0.6f);
		UIFlowerEventAnimation uiIcon = UnityEngine.Object.Instantiate(m_UIPearFunassyi);
		uiIcon.transform.parent = UIController.sInstance.m_EventCurrency.transform;
		Vector3 screenPos = GameController.sInstance.m_MainCamera.WorldToScreenPoint(base.transform.position);
		uiIcon.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
		uiIcon.transform.localPosition = new Vector3(uiIcon.transform.localPosition.x, uiIcon.transform.localPosition.y, 1f);
		uiIcon.RegisterCallback(pear.Key, (ItemList item) =>
		{
			EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PEARFUNASSYI).ToString());
		});
		yield return null;
		onFinish();
	}
}
