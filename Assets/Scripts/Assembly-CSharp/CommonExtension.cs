using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class CommonExtension
{
	public static T Clone<T>(this object item)
	{
		if (item != null)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, item);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			T result = (T)binaryFormatter.Deserialize(memoryStream);
			memoryStream.Close();
			return result;
		}
		return default(T);
	}
}
