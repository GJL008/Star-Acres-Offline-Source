using System;

[Serializable]
public class MyModel
{
	public int id;

	public string name;

	public int lv;

	public int gold;

	public int money;

	private static readonly DateTime m_UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public static DateTime UnixEpoch
	{
		get
		{
			return m_UnixEpoch;
		}
	}
}
