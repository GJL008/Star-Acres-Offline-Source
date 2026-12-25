public class BaseWebSocketModel<T> : BaseModel<BaseWebSocketModel<T>>
{
	public string token;

	public long timeStamp;

	public int status;

	public bool isCtrl;

	public int msgType;
}
