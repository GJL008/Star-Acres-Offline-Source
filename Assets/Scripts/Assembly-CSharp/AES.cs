using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Ionic.Zlib;

public class AES
{
	private static string m_SharedKey = ""; // Offline audit copy: legacy service value omitted.

	private static string m_SharedIV = ""; // Offline audit copy: legacy service value omitted.

	public static string Encrypt(string baseString, string ckey = "")
	{
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.BlockSize = 256;
		byte[] array = new byte[0];
		byte[] array2 = new byte[0];
		if (string.IsNullOrEmpty(ckey))
		{
			ckey = m_SharedKey;
		}
		array = Encoding.UTF8.GetBytes(ckey);
		array2 = Encoding.UTF8.GetBytes(m_SharedIV);
		ICryptoTransform transform = rijndaelManaged.CreateEncryptor(array, array2);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		byte[] bytes = Encoding.UTF8.GetBytes(baseString);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		byte[] inArray = memoryStream.ToArray();
		return Convert.ToBase64String(inArray);
	}

	private static string DecryptInner(string baseString, string keyHash, bool withGzDecompress = false)
	{
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.BlockSize = 256;
		byte[] array = new byte[0];
		byte[] array2 = new byte[0];
		array = Encoding.UTF8.GetBytes(keyHash);
		array2 = Encoding.UTF8.GetBytes(m_SharedIV);
		ICryptoTransform transform = rijndaelManaged.CreateDecryptor(array, array2);
		byte[] array3 = Convert.FromBase64String(baseString);
		byte[] array4 = new byte[array3.Length];
		MemoryStream stream = new MemoryStream(array3);
		CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read);
		cryptoStream.Read(array4, 0, array4.Length);
		if (withGzDecompress)
		{
			array4 = GzDecompress(array4);
		}
		return Encoding.UTF8.GetString(array4);
	}

	public static string Decrypt(string baseString, string keyHash, bool withGzDecompress = false)
	{
		return DecryptInner(baseString, keyHash, withGzDecompress);
	}

	public static string DecryptSharedKey(string baseString, bool withGzDecompress = false)
	{
		return DecryptInner(baseString, m_SharedKey, withGzDecompress);
	}

	public static byte[] GzDecompress(byte[] gzEncrypted)
	{
		return ZlibStream.UncompressBuffer(gzEncrypted);
	}

	public static byte[] Encrypt(byte[] baseBytes, string ckey)
	{
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.BlockSize = 256;
		byte[] bytes = Encoding.UTF8.GetBytes(ckey);
		byte[] bytes2 = Encoding.UTF8.GetBytes(m_SharedIV);
		ICryptoTransform transform = rijndaelManaged.CreateEncryptor(bytes, bytes2);
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
			{
				cryptoStream.Write(baseBytes, 0, baseBytes.Length);
				cryptoStream.FlushFinalBlock();
				return memoryStream.ToArray();
			}
		}
	}

	public static byte[] Decrypt(byte[] encryptedBytes, string cKey)
	{
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.BlockSize = 256;
		byte[] bytes = Encoding.UTF8.GetBytes(cKey);
		byte[] bytes2 = Encoding.UTF8.GetBytes(m_SharedIV);
		ICryptoTransform transform = rijndaelManaged.CreateDecryptor(bytes, bytes2);
		byte[] array = new byte[encryptedBytes.Length];
		using (MemoryStream stream = new MemoryStream(encryptedBytes))
		{
			using (CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read))
			{
				cryptoStream.Read(array, 0, array.Length);
				return array;
			}
		}
	}
}
