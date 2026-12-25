using UnityEngine;

public class BrokenSlopeCautionCollider : MonoBehaviour
{
	[SerializeField]
	private int m_UnlockLevel = 40;

	public string GetCautionText()
	{
		if (m_UnlockLevel <= PlayerController.sInstance.m_Level)
		{
			return GameString.GetString("FIELDCAUTION2");
		}
		return string.Format(GameString.GetString("FIELDCAUTION0"), m_UnlockLevel);
	}

	public int GetCautionIconCount()
	{
		if (m_UnlockLevel <= PlayerController.sInstance.m_Level)
		{
			return -1;
		}
		return 1;
	}
}
