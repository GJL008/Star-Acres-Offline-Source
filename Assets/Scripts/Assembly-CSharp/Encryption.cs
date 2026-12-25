using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class Encryption : MonoBehaviour
{
	private const string sKey = ""; // Offline audit copy: legacy service value omitted.

	private const string sIV = ""; // Offline audit copy: legacy service value omitted.

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static string EncryptRJ256(string prm_text_to_encrypt)
	{
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.BlockSize = 256;
		byte[] array = new byte[0];
		byte[] array2 = new byte[0];
		array = Encoding.UTF8.GetBytes(sKey);
		array2 = Encoding.UTF8.GetBytes(sIV);
		ICryptoTransform cryptoTransform = rijndaelManaged.CreateEncryptor(array, array2);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write);
		byte[] bytes = Encoding.UTF8.GetBytes(prm_text_to_encrypt);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		byte[] inArray = memoryStream.ToArray();
		return Convert.ToBase64String(inArray);
	}

	public static string DecryptRJ256(string prm_text_to_decrypt)
	{
		string text = prm_text_to_decrypt;
		if (text.IndexOf(" ") > 0)
		{
			Debug.Log("empty");
			Debug.Log("sEncryptedString_after:" + text);
			text = text.Replace(" ", "+");
			Debug.Log("sEncryptedString_before:" + text);
		}
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.Padding = PaddingMode.Zeros;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.BlockSize = 256;
		byte[] array = new byte[0];
		byte[] array2 = new byte[0];
		array = Encoding.UTF8.GetBytes(sKey);
		array2 = Encoding.UTF8.GetBytes(sIV);
		ICryptoTransform cryptoTransform = rijndaelManaged.CreateDecryptor(array, array2);
		byte[] array3 = Convert.FromBase64String(text);
		byte[] array4 = new byte[array3.Length];
		MemoryStream stream = new MemoryStream(array3);
		CryptoStream cryptoStream = new CryptoStream(stream, cryptoTransform, CryptoStreamMode.Read);
		cryptoStream.Read(array4, 0, array4.Length);
		return Encoding.UTF8.GetString(array4);
	}

	public static void EncryptionCheck(string check_text)
	{
		Debug.Log("before_text:" + check_text);
		string text = EncryptRJ256(check_text);
		Debug.Log("encrypt:" + text);
		string text2 = DecryptRJ256(text);
		Debug.Log("decrypt:" + text2);
	}
}
