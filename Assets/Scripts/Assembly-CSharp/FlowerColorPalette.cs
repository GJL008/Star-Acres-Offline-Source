using System.Collections.Generic;
using UnityEngine;

public class FlowerColorPalette : MonoBehaviour
{
	[SerializeField]
	private List<exSprite> m_ColorSprites;

	public void SetColor(ItemList item)
	{
		FlowerBedSettingsBase.VARIETY variety = FlowerBedSettings.FLOWER_MATERIAL[item].Variety;
		List<ItemList> targetVariety = FlowerBedSettingsUtil.I.GetTargetVariety(variety);
		List<Color> list = new List<Color>();
		foreach (ItemList item2 in targetVariety)
		{
		}
		int num = 0;
		foreach (exSprite colorSprite in m_ColorSprites)
		{
			if (num < list.Count)
			{
				m_ColorSprites[num].gameObject.SetActive(true);
				m_ColorSprites[num].color = list[num];
			}
			else
			{
				m_ColorSprites[num].gameObject.SetActive(false);
			}
			num++;
		}
	}
}
