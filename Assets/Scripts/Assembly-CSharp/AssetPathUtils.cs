using System.Linq;

public static class AssetPathUtils
{
	public static string CombinePaths(params string[] paths)
	{
		return paths.Aggregate((string a, string b) => a.TrimEnd('/') + "/" + b.TrimStart('/'));
	}
}
