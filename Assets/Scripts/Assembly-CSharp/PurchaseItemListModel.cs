using System;
using System.Collections.Generic;

[Serializable]
public class PurchaseItemListModel : BaseModel<PurchaseItemListModel>
{
	public List<PurchaseItemModel> goldItems;
}
