using System;

[Serializable]
public class EventCurrencyStatusModel : BaseModel<EventCurrencyStatusModel>
{
	public int eventId;

	public int itemId;

	public int count;

	public int totalCount;
}
