using System;

[Serializable]
public class ServerDateModel
{
	private int serverUnixTime = int.MaxValue;

	private DateTime lastUpdatedDeviceDateTime = DateTime.MinValue;

	public ServerDateModel(int serverUnixTime)
	{
		this.serverUnixTime = serverUnixTime;
	}

	public void Updated()
	{
		lastUpdatedDeviceDateTime = GetCurrentDeviceTime();
	}

	public int CurrentUnixTime()
	{
		if (lastUpdatedDeviceDateTime.Equals(DateTime.MinValue))
		{
			Debug.LogError("[ServerDateModel] please call Updated() before.");
			return int.MinValue;
		}
		int num = (int)(GetCurrentDeviceTime() - lastUpdatedDeviceDateTime).TotalSeconds;
		return serverUnixTime + num;
	}

	public int ElapsedSeconds(int basisUnixTime)
	{
		return basisUnixTime - CurrentUnixTime();
	}

	private DateTime GetCurrentDeviceTime()
	{
		return DateTime.Now.ToUniversalTime();
	}
}
