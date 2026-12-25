using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlowerSeed : MonoBehaviour
{
	public static FlowerSeed sInstance;

	public FlowerSeedAnimationManager m_AnimeManager;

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

	public void StartToShutterAnimation(Pair<ItemList, int> seed)
	{
		StartCoroutine(_DelaySetUICrops(seed, () =>
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}));
	}

	private IEnumerator _DelaySetUICrops(Pair<ItemList, int> seed, Action onFinish)
	{
		yield return new WaitForSeconds(0.6f);
		PlayerController.AddItemCount(seed.Key, m_Count);
		m_AnimeManager.SetUICrops(seed.Key);
		yield return null;
		onFinish();
	}
}
