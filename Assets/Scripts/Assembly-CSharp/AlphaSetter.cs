using System;
using UnityEngine;

public class AlphaSetter
{
	private exSprite[] sprites;

	private exSpriteBorder[] border;

	private float[] spritesBeginAlpha;

	private float[] borderBeginAlphas;

	public void Initialize(GameObject rootObject)
	{
		sprites = rootObject.GetComponentsInChildren<exSprite>();
		border = rootObject.GetComponentsInChildren<exSpriteBorder>();
		spritesBeginAlpha = Array.ConvertAll(sprites, (exSprite s) => s.color.a);
		borderBeginAlphas = Array.ConvertAll(border, (exSpriteBorder b) => b.color.a);
	}

	public void SetAlpha(float a)
	{
		for (int i = 0; i < sprites.Length; i++)
		{
			if (!(sprites[i] == null))
			{
				Color color = sprites[i].color;
				color.a = spritesBeginAlpha[i] * a;
				sprites[i].color = color;
			}
		}
		for (int j = 0; j < border.Length; j++)
		{
			if (!(border[j] == null))
			{
				Color color2 = border[j].color;
				color2.a = borderBeginAlphas[j] * a;
				border[j].color = color2;
			}
		}
	}
}
