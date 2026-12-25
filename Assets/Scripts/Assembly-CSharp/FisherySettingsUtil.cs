public class FisherySettingsUtil
{
	private static FisherySettingsUtil m_Instance;

	public static FisherySettingsUtil I
	{
		get
		{
			FisherySettingsUtil obj = m_Instance ?? new FisherySettingsUtil();
			m_Instance = obj;
			return obj;
		}
	}

	public void ClearCache()
	{
	}
}
