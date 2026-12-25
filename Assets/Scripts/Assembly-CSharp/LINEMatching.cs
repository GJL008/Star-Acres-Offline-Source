using UnityEngine;

public class LINEMatching : MonoBehaviour
{
	public const string AppOpenURL = "http://s.colo.pl/r/h/e/";

	private const string PLAYER_PREFS_KEY_FOR_LOBBY_TOKEN = "lt";

	public string m_UserId;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static string GetInvitationUrl(string userId)
	{
		string text = Encryption.EncryptRJ256(userId);
		return HTTPRequest2.GetURLScheme() + text;
	}

	public static string GetPartnerLineToken()
	{
		return PlayerPrefs.GetString("lt");
	}

	public static void ClearPartnerLineToken()
	{
		PlayerPrefs.DeleteKey("lt");
		PlayerPrefs.Save();
	}

	public static string GetUserIdInScheme(string scheme)
	{
		int num = scheme.LastIndexOf("k=lt&v=");
		return Encryption.DecryptRJ256(scheme.Substring(num + "k=lt&v=".Length));
	}

	public static bool CheckLineMatchingToken()
	{
		return !string.IsNullOrEmpty(GetPartnerLineToken());
	}

	public static void ActionLineMatching()
	{
	}
}
