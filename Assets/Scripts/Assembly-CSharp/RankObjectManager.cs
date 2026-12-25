using UnityEngine;

public class RankObjectManager : MonoBehaviour
{
	public GameObject[] RankObjects = new GameObject[6];

	public TextMeshHelper RankText1;

	public TextMeshHelper RankText2;

	public TextMeshHelper RankText3;

	public TextMeshHelper RankText4;

	public TextMeshHelper RankText5;

	public TextMeshHelper RankText6;

	private string m_RankStringKey = "RANKTITLE";

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void RankObjectUISet()
	{
		int shopLevel = ShopLevelController.GetShopLevel();
		if (shopLevel >= 0)
		{
			for (int i = 0; i < RankObjects.Length; i++)
			{
				RankObjects[i].gameObject.SetActive(false);
			}
			RankObjects[shopLevel].gameObject.SetActive(true);
			RankText1.SetTextByKeyString(m_RankStringKey + 1, true, string.Empty);
			RankText2.SetTextByKeyString(m_RankStringKey + 2, true, string.Empty);
			RankText3.SetTextByKeyString(m_RankStringKey + 3, true, string.Empty);
			RankText4.SetTextByKeyString(m_RankStringKey + 4, true, string.Empty);
			RankText5.SetTextByKeyString(m_RankStringKey + 5, true, string.Empty);
			RankText6.SetTextByKeyString(m_RankStringKey + 6, true, string.Empty);
		}
	}
}
