using UnityEngine;

public class ShopReceiver : Singleton<ShopReceiver>
{
	public ItemPriceSetList ItemPrices;

	protected override void Initialize()
	{
	}

	private void Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public void ReceiveItemPriceData(string json)
	{
		ItemPrices.ItemList.Clear();
		ItemPrices = JSONSerializer.Deserialize<ItemPriceSetList>(json);
	}

	public ItemPriceSet GetItemMarketPriceByProductId(string productId)
	{
		ItemPriceSet itemPriceSet = ItemPrices.ItemList.Find((ItemPriceSet c) => c.sku == productId);
		if (itemPriceSet != null)
		{
			return itemPriceSet;
		}
		return null;
	}

	public void buyItem(string itemId)
	{
		AddRubyDialog dialog = UIController.GetDialog<AddRubyDialog>("DialogAddRuby");
		if (dialog != null)
		{
			dialog.SetProtectActive(false);
		}
		if (!string.IsNullOrEmpty(itemId))
		{
			Debug.Log("BUYITEM:" + itemId);
			WebRequest.sInstance.GetUserData(null, null);
			UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("PURCHASE_SUCCESS"), null);
			Native.TrackPageView("/PurchaseCompletion");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/PurchaseCompletion", null) + "]");
		}
	}
}
