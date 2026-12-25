public static class MAP_ID
{
	public const int NONE = -1;

	public const int UNDEVELOPED = -1000;

	public const int CATHOUSE = -1001;

	public const int CATWALK = -1002;

	public const int BRIDGE = -1003;

	public const int RESERVE_REMOVED = -1004;

	public const int NOT_GRID = -1005;

	public const int NONE_TILE = -1;

	public const int NOT_TILE_GRID = -1100;

	public static bool IsKeepOut(int objectType)
	{
		return objectType == -1000 || objectType == -1001 || objectType == -1002 || objectType == -1003 || objectType == -1004 || objectType == -1005;
	}

	public static bool IsSystemGrid(int objectType)
	{
		return objectType == -1000 || objectType == -1001 || objectType == -1002 || objectType == -1003 || objectType == -1004 || objectType == -1005 || objectType == 411;
	}
}
